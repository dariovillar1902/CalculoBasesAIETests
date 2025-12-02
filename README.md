# CalculoBasesAIE.Tests

Suite completa de pruebas automatizadas para la API CalculoBasesAIE. Incluye pruebas unitarias, de integración y end-to-end para garantizar la calidad y confiabilidad de toda la lógica de cálculo y verificación.

## 📋 Tabla de Contenidos

- [¿Qué es CalculoBasesAIE.Tests?](#qué-es-calculobasesaietests)
- [Características](#características)
- [Tipos de Pruebas](#tipos-de-pruebas)
- [Guía para Desarrolladores](#guía-para-desarrolladores)
- [Contribuir](#contribuir)
- [Soporte](#soporte)
- [Licencia](#licencia)

---

## ¿Qué es CalculoBasesAIE.Tests?

CalculoBasesAIE.Tests es el conjunto de pruebas automáticas que valida que todos los cálculos, funciones y endpoints de la API funcionan correctamente. Asegura que las fundaciones calculadas sean seguras y cumplan con todas las normas de ingeniería.

### ¿Por qué son importantes las pruebas?

- **Confianza**: Verifica que los cálculos son correctos
- **Seguridad**: Garantiza que no hay errores en verificaciones críticas
- **Calidad**: Detecta problemas antes de ir a producción
- **Mantenimiento**: Facilita cambios sin romper funcionalidades existentes
- **Documentación**: Las pruebas sirven como ejemplos de uso

## ✨ Características

**🧪 Pruebas Unitarias**

- Prueban funciones individuales de forma aislada
- Validan cálculos de dimensiones, armadura y costos
- Verifican lógica de negocio compleja

**🔗 Pruebas de Integración**

- Prueban múltiples componentes trabajando juntos
- Validan interacción con la base de datos
- Verifican que servicios se comunican correctamente

**🌐 Pruebas End-to-End**

- Prueban flujos completos de usuario
- Simulan solicitudes HTTP reales a la API
- Validan respuestas desde la perspectiva del cliente

**📊 Cobertura de Código**

- Tracking de qué código está siendo probado
- Identifica secciones sin pruebas
- Herramientas para medir y mejorar cobertura

**⚡ Ejecución Rápida**

- Pruebas optimizadas para ejecución rápida
- Mocks para evitar dependencias externas
- Feedback inmediato de problemas

---

# 👨‍💻 Guía para Desarrolladores

Esta sección está dirigida a desarrolladores que deseen ejecutar, escribir o mejorar las pruebas.

## 🔧 Requisitos Previos

- **.NET 9.0** o superior
- **Visual Studio, Visual Studio Code o Rider**
- Repositorio `CalculoBasesAIE` clonado en la misma carpeta padre

## 📥 Instalación y Configuración

### 1. Clonar el Repositorio

```bash
git clone <URL-del-repositorio>
cd CalculoBasesAIE.Tests
```

### 2. Restaurar Dependencias

```bash
dotnet restore
```

Esto instalará todos los paquetes necesarios:

- xUnit: Framework de pruebas
- Moq: Librería para crear mocks
- Microsoft.AspNetCore.Mvc.Testing: Testing de controllers
- Entity Framework Core: Para pruebas con BD

## 🧪 Ejecutar Pruebas

### Ejecutar todas las pruebas

```bash
dotnet test
```

### Ejecutar un archivo específico

```bash
dotnet test Controllers/BasesHormigonControllerTests.cs
```

### Ejecutar un test específico

```bash
dotnet test --filter "MethodName=GetBasesHormigon_ReturnsOk_WithListOfBases"
```

### Ejecutar con output detallado

```bash
dotnet test --verbosity detailed
```

### Ejecutar con cobertura de código

```bash
dotnet test /p:CollectCoverage=true /p:CoverageFormat=opencover
```

## 📁 Estructura del Proyecto

```
CalculoBasesAIE.Tests/
├── Controllers/                         # Pruebas unitarias de controllers
│   └── BasesHormigonControllerTests.cs # Tests del controlador principal
│                                        # - Tests GET (obtener bases)
│                                        # - Tests POST (crear bases)
│                                        # - Tests PUT (actualizar)
│                                        # - Tests DELETE (eliminar)
│
├── Integration/                         # Pruebas de integración
│   └── BasesHormigonIntegrationTests.cs# Tests de múltiples componentes
│                                        # - BD + Servicio + Controller
│                                        # - Flujos completos de datos
│
├── EndToEnd/                            # Pruebas end-to-end
│   └── BasesHormigonEndToEndTests.cs   # Tests como cliente HTTP
│                                        # - Solicitudes HTTP reales
│                                        # - Verificación de respuestas completas
│
├── CalculoBasesAIE.Tests.csproj        # Archivo de proyecto
└── README.md                            # Este archivo
```

## 🏗️ Tipos de Pruebas

### 1. Pruebas Unitarias (Controllers/)

Prueban métodos de controllers de forma aislada usando mocks.

**Ejemplo:**

```csharp
[Fact]
public async Task GetBasesHormigon_ReturnsOk_WithListOfBases()
{
    // Arrange: Preparar datos simulados
    var bases = new List<BaseHormigon>
    {
        new() { Id = 1, Nombre = "Base A" }
    };
    _mockService.Setup(s => s.GetAllBasesAsync()).ReturnsAsync(bases);

    // Act: Ejecutar el método
    var result = await _controller.GetBasesHormigon();

    // Assert: Verificar el resultado
    var okResult = Assert.IsType<OkObjectResult>(result.Result);
    Assert.NotNull(okResult.Value);
}
```

**Ventajas:**

- Rápidas de ejecutar
- Aisladas de dependencias externas
- Fáciles de escribir y mantener

### 2. Pruebas de Integración (Integration/)

Prueban múltiples capas funcionando juntas (controlador + servicio + BD).

**Características:**

- Usan la base de datos real (en memoria o test)
- Verifican que servicios se comunican correctamente
- Prueban flujos completos de datos

### 3. Pruebas End-to-End (EndToEnd/)

Simulan solicitudes HTTP reales a la API completa.

**Características:**

- Prueban como lo haría un cliente real
- Incluyen autenticación si aplica
- Verifican headers, status codes y respuestas completas

## 📝 Convenciones de Nombres de Tests

Los tests siguen el patrón: `NombreMetodo_Condicion_ResultadoEsperado`

**Ejemplos:**

- `GetBasesHormigon_ReturnsOk_WithListOfBases`
- `CreateBase_ReturnsCreated_WhenDataIsValid`
- `DeleteBase_ReturnsNotFound_WhenIdDoesNotExist`

## 🛠️ Stack Tecnológico

| Tecnología                           | Propósito               | Versión |
| ------------------------------------ | ----------------------- | ------- |
| **.NET**                             | Framework principal     | 9.0+    |
| **xUnit**                            | Framework de pruebas    | 2.9.x   |
| **Moq**                              | Mocking de dependencias | 4.20.x  |
| **Microsoft.AspNetCore.Mvc.Testing** | Testing de controllers  | 9.0.x   |
| **Entity Framework Core**            | ORM para pruebas        | 9.0.x   |
| **Coverlet**                         | Cobertura de código     | 6.0.x   |

## 📊 Estructura de una Prueba (AAA Pattern)

Todas las pruebas siguen el patrón Arrange-Act-Assert:

```csharp
[Fact]
public async Task NombreDelTest()
{
    // ARRANGE: Preparar los datos y dependencias
    var baseHormigon = new BaseHormigon { Id = 1, Nombre = "Test Base" };
    _mockService.Setup(s => s.GetBaseByIdAsync(1)).ReturnsAsync(baseHormigon);

    // ACT: Ejecutar la funcionalidad a probar
    var result = await _controller.GetBaseHormigon(1);

    // ASSERT: Verificar que el resultado es el esperado
    var okResult = Assert.IsType<OkObjectResult>(result.Result);
    var returnedBase = Assert.IsType<BaseHormigon>(okResult.Value);
    Assert.Equal(1, returnedBase.Id);
}
```

## 🧩 Usando Mocks

Los mocks simulan dependencias sin necesidad de ejecutarlas realmente:

```csharp
private readonly Mock<IBaseHormigonService> _mockService;

public BasesHormigonControllerTests()
{
    _mockService = new Mock<IBaseHormigonService>();
    _controller = new BasesHormigonController(_mockService.Object);
}

// Configurar lo que debe retornar el mock
_mockService
    .Setup(s => s.GetAllBasesAsync())
    .ReturnsAsync(listOfBases);

// Verificar que se llamó al mock
_mockService.Verify(s => s.GetAllBasesAsync(), Times.Once);
```

## ✍️ Escribir Nuevas Pruebas

### Pasos para crear una nueva prueba:

1. **Identificar qué probar** (método, caso de uso)
2. **Crear el archivo de test** en la carpeta correspondiente
3. **Usar el patrón AAA** (Arrange, Act, Assert)
4. **Nombrar según convención** (Método_Condición_Resultado)
5. **Ejecutar y validar**

### Ejemplo completo:

```csharp
using Moq;
using CalculoBasesAIE.Services.BaseHormigonService;
using CalculoBasesAIE.Controllers;
using CalculoBasesAIE.Models;
using Microsoft.AspNetCore.Mvc;

namespace CalculoBasesAIE.Tests.Controllers
{
    public class NuevasProbasTests
    {
        private readonly Mock<IBaseHormigonService> _mockService;
        private readonly BasesHormigonController _controller;

        public NuevasPruebasTests()
        {
            _mockService = new Mock<IBaseHormigonService>();
            _controller = new BasesHormigonController(_mockService.Object);
        }

        [Fact]
        public async Task CreateBase_ReturnsCreatedAtAction_WhenDataIsValid()
        {
            // Arrange
            var newBase = new BaseHormigon { Nombre = "Nueva Base", Id = 5 };
            _mockService.Setup(s => s.CreateBaseAsync(It.IsAny<BaseHormigon>()))
                .ReturnsAsync(newBase);

            // Act
            var result = await _controller.PostBaseHormigon(newBase);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(201, createdResult.StatusCode);
        }
    }
}
```

## 🔍 Verificar Cobertura

Para generar reporte de cobertura:

```bash
dotnet test /p:CollectCoverage=true /p:CoverageFormat=opencover /p:ExcludeByAttribute="Obsolete"
```

El reporte se genera en `coverage/` con detalles de qué código está siendo probado.

## 🚀 Integración Continua

Los tests se ejecutan automáticamente en:

- **Pull Requests**: Antes de poder mergear
- **Commits en main**: Antes de deploying
- **CI/CD Pipeline**: En cada cambio

## 🤝 Contribuir

Al contribuir al proyecto:

1. **Escribe tests** para nueva funcionalidad
2. **Ejecuta todos los tests**: `dotnet test`
3. **Verifica cobertura**: Asegúrate de tener buena cobertura
4. **Mantén los tests simples** y enfocados
5. **Documenta tests complejos** con comentarios

## 📞 Soporte

Para reportar problemas con las pruebas o sugerir mejoras, utiliza el [Issue Tracker](https://github.com/tuusuario/CalculoBasesAIE/issues).

## 📄 Licencia

Este proyecto está licenciado bajo la Licencia MIT. Ve el archivo [LICENSE](LICENSE) para más detalles.
