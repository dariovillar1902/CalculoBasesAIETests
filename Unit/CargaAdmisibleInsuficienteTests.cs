using System.Text.Json;
using CalculoBasesAIE.Exceptions;
using CalculoBasesAIE.Infrastructure;
using CalculoBasesAIE.Models;
using CalculoBasesAIE.Repositories.BaseHormigonRepository;
using CalculoBasesAIE.Services.BaseHormigonService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace CalculoBasesAIE.Tests.Unit
{
    // Caso real de producción: base 1 con 25 kPa de carga admisible y 2 m de fundación
    // en suelo de 17 kN/m³. El peso del suelo (34 kPa) supera la carga admisible,
    // el área sale negativa y antes la API devolvía 500 por un NaN en el JSON.
    public class CargaAdmisibleInsuficienteTests
    {
        private readonly BaseHormigonService _service = new(new Mock<IBaseHormigonRepository>().Object);

        private static BaseHormigon CrearBase(double cargaAdmisible) => new()
        {
            EsfuerzoAxil = new ValueUnitPair { Valor = 1000, Unidad = "kN" },
            CargaAdmisible = new ValueUnitPair { Valor = cargaAdmisible, Unidad = "kPa" },
            PesoEspecificoSuelo = new ValueUnitPair { Valor = 17, Unidad = "kN/m³" },
            NivelFundacion = new ValueUnitPair { Valor = 2, Unidad = "m" },
            AnchoColumnaX = new ValueUnitPair { Valor = 0.3, Unidad = "m" },
            AnchoColumnaY = new ValueUnitPair { Valor = 0.3, Unidad = "m" }
        };

        [Theory]
        [InlineData(25)]  // menor que γ·Df = 34 kPa
        [InlineData(34)]  // igual: presión neta nula, área infinita
        public void EstimarDimensiones_Throws_WhenCargaAdmisibleDoesNotExceedSoilWeight(double cargaAdmisible)
        {
            var ex = Assert.Throws<BaseNoCalculableException>(() => _service.EstimarDimensiones(CrearBase(cargaAdmisible)));

            Assert.Contains("carga admisible", ex.Message);
            Assert.Contains("34", ex.Message);
        }

        [Fact]
        public void EstimarDimensiones_ReturnsFiniteDimensions_WhenCargaAdmisibleExceedsSoilWeight()
        {
            var dim = _service.EstimarDimensiones(CrearBase(250));

            Assert.True(double.IsFinite(dim.Area) && dim.Area > 0);
            Assert.True(double.IsFinite(dim.AnchoX) && double.IsFinite(dim.AnchoY));
        }

        [Fact]
        public async Task Handler_Returns422ProblemDetails_ForBaseNoCalculableException()
        {
            var services = new ServiceCollection().AddLogging().AddProblemDetails().BuildServiceProvider();
            var context = new DefaultHttpContext { RequestServices = services };
            context.Response.Body = new MemoryStream();
            var handler = new BaseNoCalculableExceptionHandler(NullLogger<BaseNoCalculableExceptionHandler>.Instance);

            var handled = await handler.TryHandleAsync(context, new BaseNoCalculableException("mensaje de prueba"), CancellationToken.None);

            Assert.True(handled);
            Assert.Equal(StatusCodes.Status422UnprocessableEntity, context.Response.StatusCode);
            context.Response.Body.Position = 0;
            var problem = await JsonSerializer.DeserializeAsync<ProblemDetails>(context.Response.Body,
                new JsonSerializerOptions(JsonSerializerDefaults.Web));
            Assert.Equal("mensaje de prueba", problem!.Detail);
        }

        [Fact]
        public async Task Handler_IgnoresOtherExceptions()
        {
            var context = new DefaultHttpContext();
            var handler = new BaseNoCalculableExceptionHandler(NullLogger<BaseNoCalculableExceptionHandler>.Instance);

            var handled = await handler.TryHandleAsync(context, new InvalidOperationException(), CancellationToken.None);

            Assert.False(handled);
        }
    }
}
