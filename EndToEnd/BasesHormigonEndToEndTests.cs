using CalculoBasesAIE.Models;
using CalculoBasesAIE.Services.BaseHormigonService;
using Moq;
using CalculoBasesAIE.Repositories.BaseHormigonRepository;

namespace CalculoBasesAIE.Tests.EndToEnd
{
    public class BasesHormigonEndToEndTests
    {
        private readonly BaseHormigonService _service;

        public BasesHormigonEndToEndTests()
        {
            // Creamos un mock del repositorio para no depender de la DB real
            var mockRepo = new Mock<IBaseHormigonRepository>();
            _service = new BaseHormigonService(mockRepo.Object);
        }

        [Fact]
        public void FullCalculationPipeline_CompletesSuccessfully()
        {
            // =======================================================
            // 1. Arrange: Inicializamos un objeto BaseHormigon completo
            // =======================================================
            var baseHormigon = new BaseHormigon
            {
                EsfuerzoAxil = new ValueUnitPair { Valor = 1000, Unidad = "N" },
                CargaAdmisible = new ValueUnitPair { Valor = 2, Unidad = "MPa" },
                PorcentajeCargaD = new ValueUnitPair { Valor = 0.6, Unidad = "-" },
                PorcentajeCargaL = new ValueUnitPair { Valor = 0.4, Unidad = "-" },
                AnchoColumnaX = new ValueUnitPair { Valor = 40, Unidad = "cm" },
                AnchoColumnaY = new ValueUnitPair { Valor = 30, Unidad = "cm" },
                DiametroBarrasX = new ValueUnitPair { Valor = 12, Unidad = "mm" },
                DiametroBarrasY = new ValueUnitPair { Valor = 12, Unidad = "mm" },
                PesoEspecificoSuelo = new ValueUnitPair { Valor = 18000, Unidad = "N/m3" },
                NivelFundacion = new ValueUnitPair { Valor = 150, Unidad = "cm" },
                PesoEspecificoHormigon = new ValueUnitPair { Valor = 24000, Unidad = "N/m3" },
                ResistenciaCaracteristicaHormigon = new ValueUnitPair { Valor = 25, Unidad = "MPa" },
                RecubrimientoHormigon = new ValueUnitPair { Valor = 4, Unidad = "cm" },
                TensionFluenciaAcero = new ValueUnitPair { Valor = 420, Unidad = "MPa" },

                // Nuevas propiedades
                CorteX = new ValueUnitPair { Valor = 100, Unidad = "kN" },
                CorteY = new ValueUnitPair { Valor = 80, Unidad = "kN" },
                MomentoX = new ValueUnitPair { Valor = 500, Unidad = "kNm" },
                MomentoY = new ValueUnitPair { Valor = 400, Unidad = "kNm" },
                ModuloBalasto = new ValueUnitPair { Valor = 20000, Unidad = "kPa" },
                CostoM3Hormigon = new ValueUnitPair { Valor = 150, Unidad = "$" },
                CostoKgAcero = new ValueUnitPair { Valor = 2, Unidad = "$" },
                CostoM3Excavacion = new ValueUnitPair { Valor = 50, Unidad = "$" },
                CoeficienteEsponjamiento = new ValueUnitPair { Valor = 1.2, Unidad = "-" }
            };

            // =======================================================
            // 2. Act: Ejecutamos todos los cálculos paso a paso
            // =======================================================

            // a) Convertimos las unidades a un sistema consistente
            _service.ConvertirUnidades(baseHormigon);

            // b) Estimamos las dimensiones de la base según los datos ingresados
            var dimensiones = _service.EstimarDimensiones(baseHormigon);

            // c) Calculamos la cuantía mínima requerida
            var cuantia = _service.CalcularCuantia(baseHormigon, dimensiones);

            // d) Calculamos la armadura de refuerzo
            var armadura = _service.CalcularArmadura(baseHormigon, dimensiones, cuantia);

            // e) Verificamos punzonado
            var punzonado = _service.VerificarPunzonado(baseHormigon, dimensiones);

            // f) Verificamos corte
            var corte = _service.VerificarCorte(baseHormigon, dimensiones);

            // g) Calculamos los esfuerzos de la base necesarios para la verificación general
            var esfuerzos = _service.ObtenerEsfuerzos(baseHormigon, dimensiones);

            // h) Verificamos la base completa (vuelco, tensiones, asentamientos, distorsión)
            var verificaciones = _service.VerificarBase(baseHormigon, dimensiones, esfuerzos);

            // i) Verificamos tensiones máximas y mínimas
            var tensionOk = _service.VerificarTension(baseHormigon, dimensiones);

            // =======================================================
            // 3. Assert: Comprobamos que todas las verificaciones sean correctas
            // =======================================================
            Assert.True(punzonado.CumpleVerificacion, "La verificación de punzonado no se cumple.");
            Assert.True(corte.CumpleVerificacion, "La verificación de corte no se cumple.");
            Assert.True(cuantia.VerificaCuantiaMaxima, "La cuantía máxima no se cumple.");
            Assert.True(armadura.CantidadBarrasX > 0, "La cantidad de barras en X es cero.");
            Assert.True(armadura.CantidadBarrasY > 0, "La cantidad de barras en Y es cero.");
            Assert.True(verificaciones.VerificaTensionAdmisible, "Las tensiones admisibles se exceden.");
            Assert.True(verificaciones.VerificaAsentamientoMedio, "El asentamiento medio supera el límite permitido.");
        }

        // =============================================================
        // Test de cálculo de esfuerzos internos en la base
        // =============================================================
        [Fact]
        public void EsfuerzosBase_Calculation_ReturnsExpected()
        {
            var baseHormigon = CreateSampleBaseHormigon();
            _service.ConvertirUnidades(baseHormigon);
            var dimensiones = _service.EstimarDimensiones(baseHormigon);

            // Ejecuta cálculo de esfuerzos (cortes y momentos)
            var esfuerzos = _service.ObtenerEsfuerzos(baseHormigon, dimensiones);

            // Validación básica: no puede haber valores negativos
            Assert.NotNull(esfuerzos);
            Assert.True(esfuerzos.MomentoX >= 0);
            Assert.True(esfuerzos.MomentoY >= 0);
        }

        // =============================================================
        // Método auxiliar: devuelve un BaseHormigon de ejemplo
        // =============================================================
        private BaseHormigon CreateSampleBaseHormigon() => new()
        {
            Id = 1,
            EsfuerzoAxil = new ValueUnitPair { Valor = 500, Unidad = "kN" },
            CargaAdmisible = new ValueUnitPair { Valor = 2, Unidad = "MPa" },
            PorcentajeCargaD = new ValueUnitPair { Valor = 0.6, Unidad = "-" },
            PorcentajeCargaL = new ValueUnitPair { Valor = 0.4, Unidad = "-" },
            AnchoColumnaX = new ValueUnitPair { Valor = 60, Unidad = "cm" },
            AnchoColumnaY = new ValueUnitPair { Valor = 50, Unidad = "cm" },
            DiametroBarrasX = new ValueUnitPair { Valor = 16, Unidad = "mm" },
            DiametroBarrasY = new ValueUnitPair { Valor = 16, Unidad = "mm" },
            PesoEspecificoSuelo = new ValueUnitPair { Valor = 20000, Unidad = "N/m3" },
            NivelFundacion = new ValueUnitPair { Valor = 200, Unidad = "cm" },
            PesoEspecificoHormigon = new ValueUnitPair { Valor = 24000, Unidad = "N/m3" },
            ResistenciaCaracteristicaHormigon = new ValueUnitPair { Valor = 25, Unidad = "MPa" },
            RecubrimientoHormigon = new ValueUnitPair { Valor = 4, Unidad = "cm" },
            TensionFluenciaAcero = new ValueUnitPair { Valor = 420, Unidad = "MPa" },
            CorteX = new ValueUnitPair { Valor = 150, Unidad = "kN" },
            CorteY = new ValueUnitPair { Valor = 120, Unidad = "kN" },
            MomentoX = new ValueUnitPair { Valor = 700, Unidad = "kNm" },
            MomentoY = new ValueUnitPair { Valor = 600, Unidad = "kNm" },
            ModuloBalasto = new ValueUnitPair { Valor = 20000, Unidad = "kPa" },
            CostoM3Hormigon = new ValueUnitPair { Valor = 150, Unidad = "$" },
            CostoKgAcero = new ValueUnitPair { Valor = 2, Unidad = "$" },
            CostoM3Excavacion = new ValueUnitPair { Valor = 50, Unidad = "$" },
            CoeficienteEsponjamiento = new ValueUnitPair { Valor = 1.2, Unidad = "-" }
        };
    }
}
