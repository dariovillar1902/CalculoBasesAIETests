using Moq;
using Microsoft.AspNetCore.Mvc;
using CalculoBasesAIE.Services.BaseHormigonService;
using CalculoBasesAIE.Controllers;
using CalculoBasesAIE.Models;

namespace CalculoBasesAIE.Tests.Controllers
{
    // Clase de tests unitarios para el controlador BasesHormigonController
    public class BasesHormigonControllerTests
    {
        // Mock del servicio de base de hormigón
        private readonly Mock<IBaseHormigonService> _mockService;

        // Instancia del controlador a testear
        private readonly BasesHormigonController _controller;

        public BasesHormigonControllerTests()
        {
            _mockService = new Mock<IBaseHormigonService>(); // Creamos el mock
            _controller = new BasesHormigonController(_mockService.Object); // Inyectamos el mock en el controlador
        }

        // -------------------- TESTS GET --------------------

        [Fact]
        public async Task GetBasesHormigon_ReturnsOk_WithListOfBases()
        {
            // Preparamos datos simulados
            var bases = new List<BaseHormigon>
            {
                new() { Id = 1, Nombre = "Base A" },
                new() { Id = 2, Nombre = "Base B" }
            };

            _mockService.Setup(s => s.GetAllBasesAsync()).ReturnsAsync(bases);

            // Llamamos al método del controlador
            var result = await _controller.GetBasesHormigon();

            // Verificamos que devuelva OkObjectResult y la lista correcta
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedBases = Assert.IsType<IEnumerable<BaseHormigon>>(okResult.Value, exactMatch: false);
            Assert.Equal(2, returnedBases.Count());
        }

        [Fact]
        public async Task GetBaseHormigon_ReturnsOk_WhenBaseExists()
        {
            var baseHormigon = new BaseHormigon { Id = 1 };
            _mockService.Setup(s => s.GetBaseByIdAsync(1)).ReturnsAsync(baseHormigon);

            var result = await _controller.GetBaseHormigon(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(baseHormigon, okResult.Value);
        }

        [Fact]
        public async Task GetBaseHormigon_ReturnsNotFound_WhenBaseDoesNotExist()
        {
            _mockService.Setup(s => s.GetBaseByIdAsync(It.IsAny<long>())).ReturnsAsync((BaseHormigon?)null);

            var result = await _controller.GetBaseHormigon(999);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        // -------------------- TESTS POST --------------------

        [Fact]
        public async Task PostBaseHormigon_ReturnsCreated_WhenNewBaseIsCreated()
        {
            var newBase = new BaseHormigon { Id = 3, Nombre = "Base C" };

            _mockService.Setup(s => s.CreateAsync(newBase)).ReturnsAsync(newBase);

            var result = await _controller.PostBaseHormigon(newBase);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var returnedBase = Assert.IsType<BaseHormigon>(createdResult.Value);
            Assert.Equal("Base C", returnedBase.Nombre);
        }

        // -------------------- TESTS PUT --------------------

        [Fact]
        public async Task PutBaseHormigon_ReturnsNoContent_WhenUpdateSucceeds()
        {
            var baseToUpdate = new BaseHormigon { Id = 1 };
            _mockService.Setup(s => s.UpdateAsync(1, baseToUpdate)).ReturnsAsync(true);

            var result = await _controller.PutBaseHormigon(1, baseToUpdate);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task PutBaseHormigon_ReturnsBadRequest_WhenUpdateFails()
        {
            var baseToUpdate = new BaseHormigon { Id = 1 };
            _mockService.Setup(s => s.UpdateAsync(1, baseToUpdate)).ReturnsAsync(false);

            var result = await _controller.PutBaseHormigon(1, baseToUpdate);

            Assert.IsType<BadRequestResult>(result);
        }

        // -------------------- TESTS DELETE --------------------

        [Fact]
        public async Task DeleteBaseHormigon_ReturnsNoContent_WhenDeleted()
        {
            _mockService.Setup(s => s.DeleteAsync(1)).ReturnsAsync(true);

            var result = await _controller.DeleteBaseHormigon(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteBaseHormigon_ReturnsNotFound_WhenBaseDoesNotExist()
        {
            _mockService.Setup(s => s.DeleteAsync(It.IsAny<long>())).ReturnsAsync(false);

            var result = await _controller.DeleteBaseHormigon(999);

            Assert.IsType<NotFoundResult>(result);
        }

        // -------------------- TESTS DIMENSIONES --------------------

        [Fact]
        public async Task GetDimensionesBase_ReturnsOk_WhenExists()
        {
            var dimensiones = new BaseHormigonDimensiones();
            _mockService.Setup(s => s.GetDimensionesAsync(1)).ReturnsAsync(dimensiones);

            var result = await _controller.GetDimensionesBase(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(dimensiones, okResult.Value);
        }

        [Fact]
        public async Task GetDimensionesBase_ReturnsNotFound_WhenNull()
        {
            _mockService.Setup(s => s.GetDimensionesAsync(1)).ReturnsAsync((BaseHormigonDimensiones?)null);

            var result = await _controller.GetDimensionesBase(1);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        // -------------------- TESTS CUANTIA --------------------

        [Fact]
        public async Task GetCalculoCuantia_ReturnsOk_WhenExists()
        {
            var cuantia = new BaseHormigonCuantia();
            _mockService.Setup(s => s.CalcularCuantiaAsync(1)).ReturnsAsync(cuantia);

            var result = await _controller.GetCalculoCuantia(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(cuantia, okResult.Value);
        }

        [Fact]
        public async Task GetCalculoCuantia_ReturnsNotFound_WhenNull()
        {
            _mockService.Setup(s => s.CalcularCuantiaAsync(1)).ReturnsAsync((BaseHormigonCuantia?)null);

            var result = await _controller.GetCalculoCuantia(1);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        // -------------------- TESTS ARMADURA --------------------

        [Fact]
        public async Task GetCalculoArmadura_ReturnsOk_WhenExists()
        {
            var armadura = new BaseHormigonArmadura();
            _mockService.Setup(s => s.CalcularArmaduraAsync(1)).ReturnsAsync(armadura);

            var result = await _controller.GetCalculoArmadura(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(armadura, okResult.Value);
        }

        [Fact]
        public async Task GetCalculoArmadura_ReturnsNotFound_WhenNull()
        {
            _mockService.Setup(s => s.CalcularArmaduraAsync(1)).ReturnsAsync((BaseHormigonArmadura?)null);

            var result = await _controller.GetCalculoArmadura(1);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        // -------------------- TESTS PUNZONADO --------------------

        [Fact]
        public async Task GetVerificaPunzonado_ReturnsOk_WhenExists()
        {
            var resultObj = new BaseHormigonVerificacionPunzonado();
            _mockService.Setup(s => s.VerificarPunzonadoAsync(1)).ReturnsAsync(resultObj);

            var result = await _controller.GetVerificaPunzonado(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(resultObj, okResult.Value);
        }

        [Fact]
        public async Task GetVerificaPunzonado_ReturnsNotFound_WhenNull()
        {
            _mockService.Setup(s => s.VerificarPunzonadoAsync(1)).ReturnsAsync((BaseHormigonVerificacionPunzonado?)null);

            var result = await _controller.GetVerificaPunzonado(1);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        // -------------------- TESTS CORTE --------------------

        [Fact]
        public async Task GetVerificaCorte_ReturnsOk_WhenExists()
        {
            var resultObj = new BaseHormigonVerificacionCorte();
            _mockService.Setup(s => s.VerificarCorteAsync(1)).ReturnsAsync(resultObj);

            var result = await _controller.GetVerificaCorte(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(resultObj, okResult.Value);
        }

        [Fact]
        public async Task GetVerificaCorte_ReturnsNotFound_WhenNull()
        {
            _mockService.Setup(s => s.VerificarCorteAsync(1)).ReturnsAsync((BaseHormigonVerificacionCorte?)null);

            var result = await _controller.GetVerificaCorte(1);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        // -------------------- TESTS ARMADURA CUSTOM --------------------

        [Fact]
        public async Task CalcularArmaduraCustom_ReturnsOk_WhenResultExists()
        {
            var diametros = new BaseHormigonDiametrosBarras();
            var armadura = new BaseHormigonArmadura();

            _mockService.Setup(s => s.CalcularArmaduraConDiametrosAsync(1, diametros)).ReturnsAsync(armadura);

            var result = await _controller.CalcularArmaduraCustom(1, diametros);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(armadura, okResult.Value);
        }

        [Fact]
        public async Task CalcularArmaduraCustom_ReturnsNotFound_WhenResultIsNull()
        {
            var diametros = new BaseHormigonDiametrosBarras();

            _mockService.Setup(s => s.CalcularArmaduraConDiametrosAsync(1, diametros)).ReturnsAsync((BaseHormigonArmadura?)null);

            var result = await _controller.CalcularArmaduraCustom(1, diametros);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        // -------------------- TESTS ESFUERZOS --------------------
        [Fact]
        public async Task GetEsfuerzosBase_ReturnsOk_WhenExists()
        {
            var esfuerzos = new BaseHormigonEsfuerzos(); // Creamos un objeto simulado
            _mockService.Setup(s => s.GetEsfuerzosAsync(1)).ReturnsAsync(esfuerzos);

            var result = await _controller.GetEsfuerzosBase(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(esfuerzos, okResult.Value);
        }

        [Fact]
        public async Task GetEsfuerzosBase_ReturnsNotFound_WhenNull()
        {
            _mockService.Setup(s => s.GetEsfuerzosAsync(1)).ReturnsAsync((BaseHormigonEsfuerzos?)null);

            var result = await _controller.GetEsfuerzosBase(1);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        // -------------------- TESTS VERIFICACIONES --------------------
        [Fact]
        public async Task GetVerificacionesBase_ReturnsOk_WhenExists()
        {
            var verificaciones = new BaseHormigonVerificaciones(); // Creamos un objeto simulado
            _mockService.Setup(s => s.VerificarBaseAsync(1)).ReturnsAsync(verificaciones);

            var result = await _controller.GetVerificacionesBase(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(verificaciones, okResult.Value);
        }

        [Fact]
        public async Task GetVerificacionesBase_ReturnsNotFound_WhenNull()
        {
            _mockService.Setup(s => s.VerificarBaseAsync(1)).ReturnsAsync((BaseHormigonVerificaciones?)null);

            var result = await _controller.GetVerificacionesBase(1);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        // -------------------- TESTS COMPUTO --------------------
        [Fact]
        public async Task GetComputo_ReturnsOk_WhenExists()
        {
            var computo = new BaseHormigonComputo(); // Creamos un objeto simulado
            _mockService.Setup(s => s.ComputoAsync(1)).ReturnsAsync(computo);

            var result = await _controller.GetComputo(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(computo, okResult.Value);
        }

        [Fact]
        public async Task GetComputo_ReturnsNotFound_WhenNull()
        {
            _mockService.Setup(s => s.ComputoAsync(1)).ReturnsAsync((BaseHormigonComputo?)null);

            var result = await _controller.GetComputo(1);

            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}
