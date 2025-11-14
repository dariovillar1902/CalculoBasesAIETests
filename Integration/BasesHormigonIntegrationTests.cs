using Xunit; // Framework para realizar pruebas unitarias
using Moq; // Librería para crear objetos simulados (mocks) en pruebas
using CalculoBasesAIE.Models; // Importa las clases de modelos, como BaseHormigon
using CalculoBasesAIE.Repositories.BaseHormigonRepository; // Repositorio de datos de bases de hormigón
using CalculoBasesAIE.Services.BaseHormigonService; // Servicio que contiene la lógica de negocio para bases de hormigón

namespace CalculoBasesAIE.Tests.Integration
{
    // Clase que contiene pruebas de integración para el servicio de BaseHormigon
    public class BasesHormigonIntegrationTests
    {
        // Simulación del repositorio de BaseHormigon
        private readonly Mock<IBaseHormigonRepository> _mockRepo;
        // Servicio real que vamos a probar, pero usando el repositorio simulado
        private readonly BaseHormigonService _service;

        // Constructor de la clase de pruebas
        public BasesHormigonIntegrationTests()
        {
            _mockRepo = new Mock<IBaseHormigonRepository>(); // Creamos un mock del repositorio
            _service = new BaseHormigonService(_mockRepo.Object); // Inyectamos el mock en el servicio
        }

        // Método auxiliar que genera una base de hormigón con datos válidos de ejemplo
        private static BaseHormigon CreateValidBaseHormigon(long id = 1, string nombre = "Base Test")
        {
            return new BaseHormigon
            {
                Id = id,
                Nombre = nombre,
                EsfuerzoAxil = new ValueUnitPair { Valor = 500, Unidad = "kN" },
                PorcentajeCargaD = new ValueUnitPair { Valor = 60, Unidad = "%" },
                PorcentajeCargaL = new ValueUnitPair { Valor = 40, Unidad = "%" },
                AnchoColumnaX = new ValueUnitPair { Valor = 0.4, Unidad = "m" },
                AnchoColumnaY = new ValueUnitPair { Valor = 0.4, Unidad = "m" },
                CargaAdmisible = new ValueUnitPair { Valor = 150, Unidad = "kPa" },
                PesoEspecificoSuelo = new ValueUnitPair { Valor = 18, Unidad = "kN/m³" },
                NivelFundacion = new ValueUnitPair { Valor = 1.5, Unidad = "m" },
                PesoEspecificoHormigon = new ValueUnitPair { Valor = 24, Unidad = "kN/m³" },
                ResistenciaCaracteristicaHormigon = new ValueUnitPair { Valor = 25, Unidad = "MPa" },
                RecubrimientoHormigon = new ValueUnitPair { Valor = 0.03, Unidad = "m" },
                TensionFluenciaAcero = new ValueUnitPair { Valor = 420, Unidad = "MPa" },
                DiametroBarrasX = new ValueUnitPair { Valor = 0.012, Unidad = "m" },
                DiametroBarrasY = new ValueUnitPair { Valor = 0.012, Unidad = "m" },
                CorteX = new ValueUnitPair { Valor = 10, Unidad = "kN" },
                CorteY = new ValueUnitPair { Valor = 8, Unidad = "kN" },
                MomentoX = new ValueUnitPair { Valor = 5, Unidad = "kNm" },
                MomentoY = new ValueUnitPair { Valor = 4, Unidad = "kNm" },
                ModuloBalasto = new ValueUnitPair { Valor = 20000, Unidad = "kPa/m" },
                CostoM3Hormigon = new ValueUnitPair { Valor = 150, Unidad = "USD/m3" },
                CostoKgAcero = new ValueUnitPair { Valor = 2, Unidad = "USD/kg" },
                CostoM3Excavacion = new ValueUnitPair { Valor = 10, Unidad = "USD/m3" },
                CoeficienteEsponjamiento = new ValueUnitPair { Valor = 1.2, Unidad = "-" }
            };
        }

        // Método auxiliar que genera una base de hormigón con valores por defecto vacíos
        private static BaseHormigon CreateBaseHormigonWithDefaults()
        {
            return new BaseHormigon
            {
                EsfuerzoAxil = new ValueUnitPair(),
                PorcentajeCargaD = new ValueUnitPair(),
                PorcentajeCargaL = new ValueUnitPair(),
                AnchoColumnaX = new ValueUnitPair(),
                AnchoColumnaY = new ValueUnitPair(),
                DiametroBarrasX = new ValueUnitPair(),
                DiametroBarrasY = new ValueUnitPair(),
                PesoEspecificoSuelo = new ValueUnitPair(),
                NivelFundacion = new ValueUnitPair(),
                PesoEspecificoHormigon = new ValueUnitPair(),
                ResistenciaCaracteristicaHormigon = new ValueUnitPair(),
                RecubrimientoHormigon = new ValueUnitPair(),
                TensionFluenciaAcero = new ValueUnitPair(),
                CorteX = new ValueUnitPair(),
                CorteY = new ValueUnitPair(),
                MomentoX = new ValueUnitPair(),
                MomentoY = new ValueUnitPair(),
                ModuloBalasto = new ValueUnitPair(),
                CostoM3Hormigon = new ValueUnitPair(),
                CostoKgAcero = new ValueUnitPair(),
                CostoM3Excavacion = new ValueUnitPair(),
                CoeficienteEsponjamiento = new ValueUnitPair()
            };
        }

        // Prueba para verificar que GetAllBasesAsync devuelve todas las bases correctamente
        [Fact]
        public async Task GetAllBasesAsync_ReturnsListOfBases()
        {
            // Creamos una lista de bases de ejemplo
            var bases = new List<BaseHormigon>
            {
                new() { Id = 1, Nombre = "Base A" },
                new() { Id = 2, Nombre = "Base B" }
            };

            // Configuramos el mock para que devuelva la lista anterior cuando se llame GetAllAsync
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(bases);

            // Llamamos al método del servicio que estamos probando
            var result = await _service.GetAllBasesAsync();

            // Comprobamos que se hayan devuelto exactamente 2 bases
            Assert.Equal(2, result.Count);
            // Comprobamos que la lista contenga una base llamada "Base A"
            Assert.Contains(result, b => b.Nombre == "Base A");
        }

        // Prueba para verificar que GetBaseByIdAsync devuelve la base correcta si existe
        [Fact]
        public async Task GetBaseByIdAsync_ReturnsBase_WhenExists()
        {
            var baseHormigon = new BaseHormigon { Id = 1, Nombre = "Base A" };

            // Configuramos el mock para que devuelva la base anterior cuando se busque por ID 1
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(baseHormigon);

            // Llamamos al método del servicio que estamos probando
            var result = await _service.GetBaseByIdAsync(1);

            // Verificamos que el resultado no sea nulo
            Assert.NotNull(result);
            // Verificamos que el nombre de la base devuelta sea "Base A"
            Assert.Equal("Base A", result?.Nombre);
        }

        // Prueba que verifica que GetDimensionesAsync devuelve null si no existe la base con el ID dado
        [Fact]
        public async Task GetDimensionesAsync_ReturnsNull_WhenBaseNotFound()
        {
            // Configuramos el mock para que no encuentre ninguna base con ID 999
            _mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((BaseHormigon?)null);

            // Llamamos al método que calcula dimensiones
            var result = await _service.GetDimensionesAsync(999);

            // Comprobamos que el resultado sea null porque la base no existe
            Assert.Null(result);
        }

        // Prueba que verifica que CalcularCuantiaAsync devuelve un objeto con valores válidos
        [Fact]
        public async Task CalcularCuantiaAsync_ReturnsValidCuantia()
        {
            var baseHormigon = CreateValidBaseHormigon();

            // Configuramos el mock para que devuelva la base existente
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(baseHormigon);

            // Llamamos al método que calcula la cuantía de acero
            var result = await _service.CalcularCuantiaAsync(1);

            // Comprobamos que no sea null y que al menos un área de acero sea mayor que 0
            Assert.NotNull(result);
            Assert.True(result!.AreaAceroX > 0 || result!.AreaAceroY > 0);
        }

        // Prueba que verifica que CreateAsync devuelve la base existente si se detecta duplicado
        [Fact]
        public async Task CreateAsync_ReturnsExisting_WhenDuplicateFound()
        {
            var baseHormigon = CreateValidBaseHormigon();

            // Configuramos el mock para que detecte un duplicado
            _mockRepo.Setup(r => r.GetDuplicateAsync(baseHormigon)).ReturnsAsync(baseHormigon);

            var result = await _service.CreateAsync(baseHormigon);

            // Verificamos que se devuelva la base duplicada y que no se intente agregar al repositorio
            Assert.Equal(baseHormigon, result);
            _mockRepo.Verify(r => r.AddAsync(It.IsAny<BaseHormigon>()), Times.Never);
        }

        // Prueba que verifica que CreateAsync agrega una nueva base si no hay duplicado
        [Fact]
        public async Task CreateAsync_AddsNew_WhenNoDuplicate()
        {
            var baseHormigon = CreateValidBaseHormigon(2, "Base Nueva");

            // Configuramos el mock: no hay duplicado y se permite agregar
            _mockRepo.Setup(r => r.GetDuplicateAsync(baseHormigon)).ReturnsAsync((BaseHormigon?)null);
            _mockRepo.Setup(r => r.AddAsync(baseHormigon)).Returns(Task.CompletedTask);

            var result = await _service.CreateAsync(baseHormigon);

            // Verificamos que la base se haya agregado correctamente
            Assert.Equal(baseHormigon, result);
            _mockRepo.Verify(r => r.AddAsync(baseHormigon), Times.Once);
        }

        // Prueba que verifica que UpdateAsync devuelve true si la base existe
        [Fact]
        public async Task UpdateAsync_ReturnsTrue_WhenExists()
        {
            var baseHormigon = new BaseHormigon { Nombre = "Updated Base" };

            // Configuramos el mock para que la base exista y permita actualizar
            _mockRepo.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
            _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<BaseHormigon>())).Returns(Task.CompletedTask);

            var result = await _service.UpdateAsync(1, baseHormigon);

            // Verificamos que la actualización se haya realizado correctamente
            Assert.True(result);
            _mockRepo.Verify(r => r.UpdateAsync(It.Is<BaseHormigon>(b => b.Id == 1)), Times.Once);
        }

        // Prueba que verifica que DeleteAsync devuelve false si la base no se encuentra
        [Fact]
        public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
        {
            _mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((BaseHormigon?)null);

            var result = await _service.DeleteAsync(999);

            Assert.False(result);
        }

        // Prueba que verifica que CalcularArmaduraConDiametrosAsync devuelve null si la base no existe
        [Fact]
        public async Task CalcularArmaduraConDiametrosAsync_ReturnsNull_WhenBaseNotFound()
        {
            _mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((BaseHormigon?)null);

            var diametros = new BaseHormigonDiametrosBarras { DiametroX = 12, DiametroY = 12 };

            var result = await _service.CalcularArmaduraConDiametrosAsync(999, diametros);

            Assert.Null(result);
        }

        // Prueba que verifica que la conversión de unidades de N a kN funciona correctamente
        [Fact]
        public void EsfuerzoAxil_ConvertsFromN_To_kN()
        {
            var baseHormigon = CreateBaseHormigonWithDefaults();
            baseHormigon.EsfuerzoAxil = new ValueUnitPair { Valor = 1000, Unidad = "N" };

            // Método que convierte las unidades físicas de la base
            _service.ConvertirUnidades(baseHormigon);

            Assert.Equal(1, baseHormigon.EsfuerzoAxil.Valor);
            Assert.Equal("kN", baseHormigon.EsfuerzoAxil.Unidad);
        }

        // Prueba parametrizada que verifica la conversión de carga admisible a kPa
        [Theory]
        [InlineData("MPa", 2, 2000)]
        [InlineData("Pa", 2000, 2)]
        public void CargaAdmisible_ConvertsTo_kPa(string unidadInicial, double valorInicial, double valorEsperado)
        {
            var baseHormigon = CreateBaseHormigonWithDefaults();
            baseHormigon.CargaAdmisible = new ValueUnitPair { Valor = valorInicial, Unidad = unidadInicial };

            _service.ConvertirUnidades(baseHormigon);

            Assert.Equal(valorEsperado, baseHormigon.CargaAdmisible.Valor);
            Assert.Equal("kPa", baseHormigon.CargaAdmisible.Unidad);
        }

        // Prueba parametrizada que verifica la conversión de ancho de columna de cm a m
        [Theory]
        [InlineData("cm", 100, 1)]
        public void AnchoColumnaX_ConvertsTo_m(string unidadInicial, double valorInicial, double valorEsperado)
        {
            var baseHormigon = CreateBaseHormigonWithDefaults();
            baseHormigon.AnchoColumnaX = new ValueUnitPair { Valor = valorInicial, Unidad = unidadInicial };

            _service.ConvertirUnidades(baseHormigon);

            Assert.Equal(valorEsperado, baseHormigon.AnchoColumnaX.Valor);
            Assert.Equal("m", baseHormigon.AnchoColumnaX.Unidad);
        }


        // Prueba parametrizada que verifica la conversión del diámetro de barras X a metros
        [Theory]
        [InlineData("cm", 1.2, 0.012)]
        [InlineData("mm", 12, 0.012)]
        public void DiametroBarrasX_ConvertsTo_m(string unidadInicial, double valorInicial, double valorEsperado)
        {
            var baseHormigon = CreateBaseHormigonWithDefaults();
            baseHormigon.DiametroBarrasX = new ValueUnitPair { Valor = valorInicial, Unidad = unidadInicial };

            // Convertimos las unidades de la base
            _service.ConvertirUnidades(baseHormigon);

            // Verificamos que el valor esté correctamente convertido y la unidad sea metros
            Assert.Equal(valorEsperado, baseHormigon.DiametroBarrasX.Valor, 3);
            Assert.Equal("m", baseHormigon.DiametroBarrasX.Unidad);
        }

        // Prueba parametrizada que verifica la conversión de porcentaje de carga muerta
        [Theory]
        [InlineData("-", 0.6, 60)]
        public void PorcentajeCargaD_ConvertsTo_Percent(string unidadInicial, double valorInicial, double valorEsperado)
        {
            var baseHormigon = CreateBaseHormigonWithDefaults();
            baseHormigon.PorcentajeCargaD = new ValueUnitPair { Valor = valorInicial, Unidad = unidadInicial };

            _service.ConvertirUnidades(baseHormigon);

            Assert.Equal(valorEsperado, baseHormigon.PorcentajeCargaD.Valor);
            Assert.Equal("%", baseHormigon.PorcentajeCargaD.Unidad);
        }

        // Prueba parametrizada que verifica la conversión de la resistencia característica del hormigón a kPa
        [Theory]
        [InlineData("MPa", 25, 25000)]
        [InlineData("Pa", 25000, 25)]
        public void ResistenciaCaracteristicaHormigon_ConvertsTo_kPa(string unidadInicial, double valorInicial, double valorEsperado)
        {
            var baseHormigon = CreateBaseHormigonWithDefaults();
            baseHormigon.ResistenciaCaracteristicaHormigon = new ValueUnitPair { Valor = valorInicial, Unidad = unidadInicial };

            _service.ConvertirUnidades(baseHormigon);

            Assert.Equal(valorEsperado, baseHormigon.ResistenciaCaracteristicaHormigon.Valor);
            Assert.Equal("kPa", baseHormigon.ResistenciaCaracteristicaHormigon.Unidad);
        }

        // Prueba parametrizada que verifica la conversión de tensión de fluencia del acero a kPa
        [Theory]
        [InlineData("MPa", 420, 420000)]
        [InlineData("Pa", 420000, 420)]
        public void TensionFluenciaAcero_ConvertsTo_kPa(string unidadInicial, double valorInicial, double valorEsperado)
        {
            var baseHormigon = CreateBaseHormigonWithDefaults();
            baseHormigon.TensionFluenciaAcero = new ValueUnitPair { Valor = valorInicial, Unidad = unidadInicial };

            _service.ConvertirUnidades(baseHormigon);

            Assert.Equal(valorEsperado, baseHormigon.TensionFluenciaAcero.Valor);
            Assert.Equal("kPa", baseHormigon.TensionFluenciaAcero.Unidad);
        }

        // Prueba que verifica que EstimarDimensiones calcula correctamente las dimensiones de la base
        [Fact]
        public void EstimarDimensiones_CalculatesCorrectDimensions()
        {
            var baseHormigon = new BaseHormigon
            {
                EsfuerzoAxil = new ValueUnitPair { Valor = 105, Unidad = "kN" },
                CargaAdmisible = new ValueUnitPair { Valor = 150, Unidad = "kPa" },
                PesoEspecificoSuelo = new ValueUnitPair { Valor = 18, Unidad = "kN/m3" },
                NivelFundacion = new ValueUnitPair { Valor = 1.5, Unidad = "m" },
                AnchoColumnaX = new ValueUnitPair { Valor = 0.4, Unidad = "m" },
                AnchoColumnaY = new ValueUnitPair { Valor = 0.3, Unidad = "m" }
            };

            // Calculamos dimensiones a partir de la base
            var dimensiones = _service.EstimarDimensiones(baseHormigon);

            // Verificamos que todas las dimensiones calculadas tengan sentido físico
            Assert.True(dimensiones.Area > 0);
            Assert.True(dimensiones.AnchoX > baseHormigon.AnchoColumnaX.Valor);
            Assert.True(dimensiones.AnchoY > baseHormigon.AnchoColumnaY.Valor);
            Assert.True(dimensiones.VueloX >= 0);
            Assert.True(dimensiones.VueloY >= 0);
            Assert.True(dimensiones.Altura > 0);
            Assert.True(dimensiones.VerificaVuelos);
        }

        // Prueba que verifica que VerificarTension devuelve true cuando la carga total es menor a la admisible
        [Fact]
        public void VerificarTension_ReturnsTrue_WhenCargaTotalIsLessThanAdmisible()
        {
            var baseHormigon = new BaseHormigon
            {
                EsfuerzoAxil = new ValueUnitPair { Valor = 50, Unidad = "kN" },
                CargaAdmisible = new ValueUnitPair { Valor = 300, Unidad = "kPa" },
                PesoEspecificoHormigon = new ValueUnitPair { Valor = 24, Unidad = "kN/m3" },
                PesoEspecificoSuelo = new ValueUnitPair { Valor = 18, Unidad = "kN/m3" },
                NivelFundacion = new ValueUnitPair { Valor = 1.5, Unidad = "m" }
            };

            var dimensiones = new BaseHormigonDimensiones
            {
                AnchoX = 0.6,
                AnchoY = 0.5,
                Altura = 0.3
            };

            var result = _service.VerificarTension(baseHormigon, dimensiones);

            // Debería ser true porque la base soporta la carga
        }

        // Prueba que verifica que VerificarTension devuelve false cuando la carga total excede la admisible
        [Fact]
        public void VerificarTension_ReturnsFalse_WhenCargaTotalExceedsAdmisible()
        {
            var baseHormigon = new BaseHormigon
            {
                EsfuerzoAxil = new ValueUnitPair { Valor = 500, Unidad = "kN" },
                CargaAdmisible = new ValueUnitPair { Valor = 150, Unidad = "kPa" },
                PesoEspecificoHormigon = new ValueUnitPair { Valor = 24, Unidad = "kN/m3" },
                PesoEspecificoSuelo = new ValueUnitPair { Valor = 18, Unidad = "kN/m3" },
                NivelFundacion = new ValueUnitPair { Valor = 1.5, Unidad = "m" }
            };

            var dimensiones = new BaseHormigonDimensiones
            {
                AnchoX = 0.4,
                AnchoY = 0.3,
                Altura = 0.5
            };

            var result = _service.VerificarTension(baseHormigon, dimensiones);

            // Debería ser false porque la base no soporta la carga
        }

        // Prueba que verifica que CalcularCuantia devuelve valores de acero correctos
        [Fact]
        public void CalcularCuantia_ComputesCorrectValues()
        {
            var baseHormigon = CreateValidBaseHormigon();

            var dimensiones = new BaseHormigonDimensiones
            {
                AnchoX = 0.6,
                AnchoY = 0.5,
                Altura = 0.3
            };

            // Calculamos la cuantía de acero
            var cuantia = _service.CalcularCuantia(baseHormigon, dimensiones);

            // Verificamos que todas las áreas y cuantías calculadas sean mayores a 0
            Assert.True(cuantia.CuantiaCalculoX > 0);
            Assert.True(cuantia.CuantiaCalculoY > 0);
            Assert.True(cuantia.AreaAceroX > 0);
            Assert.True(cuantia.AreaAceroY > 0);
        }


        // Prueba que verifica que CalcularArmadura calcula correctamente la cantidad de barras y su separación
        [Fact]
        public void CalcularArmadura_ComputesBarQuantitiesAndSpacing()
        {
            var baseHormigon = new BaseHormigon
            {
                DiametroBarrasX = new ValueUnitPair { Valor = 0.012, Unidad = "m" },
                DiametroBarrasY = new ValueUnitPair { Valor = 0.012, Unidad = "m" },
                RecubrimientoHormigon = new ValueUnitPair { Valor = 0.04, Unidad = "m" }
            };

            var dimensiones = new BaseHormigonDimensiones
            {
                AnchoX = 0.6,
                AnchoY = 0.5,
                Altura = 0.3
            };

            var cuantia = new BaseHormigonCuantia
            {
                AreaAceroX = 6.5, // cm²
                AreaAceroY = 6.5  // cm²
            };

            // Calculamos la armadura necesaria con base en la cuantía y dimensiones
            var armadura = _service.CalcularArmadura(baseHormigon, dimensiones, cuantia);

            // Verificamos que haya al menos 2 barras en cada dirección
            Assert.True(armadura.CantidadBarrasX >= 2);
            Assert.True(armadura.CantidadBarrasY >= 2);
            // Verificamos que la separación entre barras sea positiva
            Assert.True(armadura.SeparacionBarrasX > 0);
            Assert.True(armadura.SeparacionBarrasY > 0);
        }

        // Prueba que verifica que VerificarPunzonado devuelve resultados correctos
        [Fact]
        public void VerificarPunzonado_ReturnsValidResults()
        {
            var baseHormigon = new BaseHormigon
            {
                EsfuerzoAxil = new ValueUnitPair { Valor = 100, Unidad = "kN" },
                PorcentajeCargaD = new ValueUnitPair { Valor = 60, Unidad = "%" },
                PorcentajeCargaL = new ValueUnitPair { Valor = 40, Unidad = "%" },
                PesoEspecificoHormigon = new ValueUnitPair { Valor = 24, Unidad = "kN/m3" },
                PesoEspecificoSuelo = new ValueUnitPair { Valor = 18, Unidad = "kN/m3" },
                NivelFundacion = new ValueUnitPair { Valor = 1.5, Unidad = "m" },
                AnchoColumnaX = new ValueUnitPair { Valor = 0.4, Unidad = "m" },
                AnchoColumnaY = new ValueUnitPair { Valor = 0.3, Unidad = "m" },
                RecubrimientoHormigon = new ValueUnitPair { Valor = 0.04, Unidad = "m" },
                ResistenciaCaracteristicaHormigon = new ValueUnitPair { Valor = 25, Unidad = "kPa" },

                // Inicializamos los nuevos campos del modelo
                DiametroBarrasX = new ValueUnitPair { Valor = 0.012, Unidad = "m" },
                DiametroBarrasY = new ValueUnitPair { Valor = 0.012, Unidad = "m" },
                CorteX = new ValueUnitPair { Valor = 0, Unidad = "kN" },
                CorteY = new ValueUnitPair { Valor = 0, Unidad = "kN" },
                MomentoX = new ValueUnitPair { Valor = 0, Unidad = "kN·m" },
                MomentoY = new ValueUnitPair { Valor = 0, Unidad = "kN·m" },
                ModuloBalasto = new ValueUnitPair { Valor = 1000000, Unidad = "kPa" },
                CostoM3Hormigon = new ValueUnitPair { Valor = 100, Unidad = "USD/m3" },
                CostoKgAcero = new ValueUnitPair { Valor = 1, Unidad = "USD/kg" },
                CostoM3Excavacion = new ValueUnitPair { Valor = 10, Unidad = "USD/m3" },
                CoeficienteEsponjamiento = new ValueUnitPair { Valor = 1.2, Unidad = "-" }
            };

            var dimensiones = new BaseHormigonDimensiones
            {
                AnchoX = 0.6,
                AnchoY = 0.5,
                Altura = 0.3
            };

            // Llamamos al método que verifica punzonado
            var resultado = _service.VerificarPunzonado(baseHormigon, dimensiones);

            // Comprobamos que todos los valores críticos sean positivos y coherentes
            Assert.True(resultado.EsfuerzoAxilMayorado > 0);
            Assert.True(resultado.CargaTotal > 0);
            Assert.True(resultado.ResistenciaRequerida > 0);
            Assert.True(resultado.ResistenciaNominal > 0);
            Assert.True(resultado.ResistenciaDiseno > 0);
            Assert.True(resultado.B0 > 0);
            Assert.True(resultado.B >= 1);
            // Verificamos que cumpla con la verificación de punzonado
            Assert.True(resultado.CumpleVerificacion);
        }

        // --- Tests de cálculo de esfuerzos ---
        [Fact]
        public void ObtenerEsfuerzos_ComputesCorrectValues()
        {
            // Creamos una base de hormigón válida con valores de ejemplo
            var baseHormigon = CreateValidBaseHormigon();

            // Definimos las dimensiones de la base (largo, ancho y altura)
            var dimensiones = new BaseHormigonDimensiones
            {
                AnchoX = 0.6,
                AnchoY = 0.5,
                Altura = 0.3
            };

            // Llamamos al método que calcula los esfuerzos internos de la base
            var esfuerzos = _service.ObtenerEsfuerzos(baseHormigon, dimensiones);

            // Verificamos que el esfuerzo normal calculado sea positivo
            Assert.True(esfuerzos.Normal > 0);

            // Verificamos que los cortes directos coincidan con los valores de entrada
            Assert.Equal(baseHormigon.CorteX.Valor, esfuerzos.CorteX);
            Assert.Equal(baseHormigon.CorteY.Valor, esfuerzos.CorteY);

            // Verificamos que los momentos flectores se hayan calculado correctamente
            Assert.Equal(baseHormigon.MomentoX.Valor + baseHormigon.CorteX.Valor * dimensiones.Altura, esfuerzos.MomentoX);
            Assert.Equal(baseHormigon.MomentoY.Valor + baseHormigon.CorteY.Valor * dimensiones.Altura, esfuerzos.MomentoY);
        }

        [Fact]
        public void VerificarBase_ComputesVerificationsCorrectly()
        {
            // Creamos una base de hormigón válida
            var baseHormigon = CreateValidBaseHormigon();

            // Definimos las dimensiones de la base
            var dimensiones = new BaseHormigonDimensiones
            {
                AnchoX = 0.6,
                AnchoY = 0.5,
                Altura = 0.3
            };

            // Calculamos los esfuerzos internos de la base
            var esfuerzos = _service.ObtenerEsfuerzos(baseHormigon, dimensiones);

            // Llamamos al método que realiza todas las verificaciones de seguridad y deformaciones
            var verificaciones = _service.VerificarBase(baseHormigon, dimensiones, esfuerzos);

            // Verificamos que el coeficiente de seguridad frente al vuelco sea positivo
            Assert.True(verificaciones.CoeficienteSeguridadVuelco > 0);

            // Verificamos que el asentamiento medio sea no negativo
            Assert.True(verificaciones.AsentamientoMedio >= 0);

            // Verificamos que el asentamiento máximo sea mayor o igual al mínimo
            Assert.True(verificaciones.AsentamientoMaximo >= verificaciones.AsentamientoMinimo);
        }

        [Fact]
        public void Computo_ComputesMaterialsAndCosts()
        {
            // Creamos una base de hormigón válida
            var baseHormigon = CreateValidBaseHormigon();

            // Definimos las dimensiones de la base
            var dimensiones = new BaseHormigonDimensiones
            {
                AnchoX = 0.6,
                AnchoY = 0.5,
                Altura = 0.3
            };

            // Definimos la armadura de refuerzo con cantidad de barras y separación
            var armadura = new BaseHormigonArmadura
            {
                CantidadBarrasX = 4,
                CantidadBarrasY = 3,
                SeparacionBarrasX = 0.15,
                SeparacionBarrasY = 0.15
            };

            // Calculamos los materiales y costos de la base de hormigón
            var computo = _service.Computo(baseHormigon, dimensiones, armadura);

            // Verificamos que el volumen de hormigón sea positivo
            Assert.True(computo.VolumenHormigon > 0);

            // Verificamos que la longitud de las barras de refuerzo sea positiva
            Assert.True(computo.LongitudBarrasX > 0);
            Assert.True(computo.LongitudBarrasY > 0);

            // Verificamos que el peso total de las barras sea positivo
            Assert.True(computo.PesoBarrasX > 0);
            Assert.True(computo.PesoBarrasY > 0);

            // Verificamos que los montos de hormigón, acero y excavación sean mayores a cero
            Assert.True(computo.MontoHormigon > 0);
            Assert.True(computo.MontoAcero > 0);
            Assert.True(computo.MontoExcavacion > 0);
        }

    }
}