<div align="center">

<img src=".github/readme/header.svg" width="100%" alt="AutomationTestStore: pruebas de UI automatizadas (Selenium + C# + BDD)"/>

[![UI tests](https://github.com/AMluisXVI/automationteststore-tests/actions/workflows/ui-tests.yml/badge.svg)](https://github.com/AMluisXVI/automationteststore-tests/actions/workflows/ui-tests.yml) ![C#](https://img.shields.io/badge/C%23-.NET_8-512BD4?style=flat-square&logo=dotnet&logoColor=512BD4&labelColor=000000) ![Selenium](https://img.shields.io/badge/Selenium-WebDriver-43B02A?style=flat-square&logo=selenium&logoColor=43B02A&labelColor=000000) ![Reqnroll](https://img.shields.io/badge/Reqnroll-BDD-23D96C?style=flat-square&logo=cucumber&logoColor=23D96C&labelColor=000000) ![xUnit](https://img.shields.io/badge/xUnit-parallel-512BD4?style=flat-square&labelColor=000000)

</div>

> **In short (EN):** BDD UI test suite for automationteststore.com written in C#/.NET 8 with Selenium WebDriver, Reqnroll and xUnit.
> 14 scenarios (registration, boundary-value validation of the login name, special offers across all pages) run **in parallel on Chrome and Firefox**,
> data-driven from JSON, with Serilog logs, screenshots on failure, a test plan and a test report. GitHub Actions runs the suite headless on every push. [Full English version below ↓](#english-version)

**Lo más destacado:** 14 escenarios · Chrome y Firefox en paralelo · Page Object + Singleton + Factory Method · datos en JSON · valores límite · logs con Serilog · captura en cada fallo · [plan de pruebas](docs/TEST_PLAN.md) · [informe](docs/TEST_REPORT.md) · CI en GitHub Actions.

<a id="proyecto-tarea-final"></a>
<img src=".github/readme/s01.svg" width="100%" alt="Proyecto (tarea final)"/>


Este proyecto contiene pruebas automáticas para la tienda de prueba https://automationteststore.com.
Un programa abre un navegador real (Chrome o Firefox), hace clic y escribe en la web como una persona,
y luego comprueba que la web responde como debe. Si algo no cuadra, la prueba falla y lo dice en el log.

<a id="la-tarea"></a>
<img src=".github/readme/s02.svg" width="100%" alt="La tarea"/>


**UC-1: crear una cuenta nueva**

- Abrir la página "Login or register".
- Pulsar "Continue" en la sección "I am a new customer.".
- Rellenar todos los campos obligatorios del formulario de registro y pulsar "Continue".
- Comprobar que la sesión se ha iniciado con la cuenta creada:
  - se muestra la página "My Account" y contiene el nombre del usuario;
  - la cabecera muestra "Welcome back <nombre_del_usuario>".

**UC-2: mensajes de validación del formulario de registro**

- Abrir la página "Login or register".
- Pulsar "Continue" en la sección "I am a new customer.".
- Dejar todos los campos vacíos y pulsar "Continue".
- Comprobar que debajo del campo "Login name" aparece el mensaje
  "Login name must be alphanumeric only and between <min> and <max> characters!"
  cada vez que el usuario escribe un valor fuera del rango válido.

**UC-3: ofertas especiales**

- Abrir la página "Special offers" pulsando "Specials" en la cabecera.
- Comprobar que todos los productos de la página tienen descuento.

Además, los tres casos (UC-1, UC-2 y UC-3) deben poder ejecutarse **en paralelo**, tener **logs** que muestren
qué está pasando y usar **pruebas guiadas por datos** (data-driven).

Herramientas pedidas:

- Herramienta de automatización: Selenium WebDriver.
- Navegadores: Chrome y Firefox.
- Localizadores: CSS.
- Ejecutor de pruebas: xUnit.
- Aserciones: FluentAssertions.
- [Opcional] Patrones: Singleton, Factory Method, Abstract Factory.
- [Opcional] Enfoque: BDD.
- [Opcional] Logger: Serilog.

<a id="cómo-está-resuelto"></a>
<img src=".github/readme/s03.svg" width="100%" alt="Cómo está resuelto"/>


| Requisito | Dónde y cómo |
|---|---|
| Selenium WebDriver | `Core/DriverManager` es un **Singleton**: hay un único gestor de navegadores y cada hilo tiene su propio navegador (`ThreadLocal`). `Core/DriverFactory` es un **Factory Method**: recibe "Chrome" o "Firefox" y devuelve el navegador ya configurado (ventana maximizada, modo headless opcional, tiempos de espera). |
| Chrome y Firefox | Cada escenario tiene una columna `browser` en su tabla `Examples`, así que cada caso se ejecuta en los dos navegadores. |
| Localizadores CSS | Todos los elementos se buscan con selectores CSS (ids, names, clases). Están como constantes al principio de cada page object, para cambiarlos en un solo sitio. Ver [Elección de selectores](#elección-de-selectores). |
| Page Object | Cada página de la web es una clase en `Pages/` que sabe cómo usarla: `HomePage`, `LoginOrRegisterPage`, `RegisterPage`, `AccountCreatedPage`, `MyAccountPage` y `SpecialsPage`. La cabecera, que aparece en todas, es `Pages/Components/HeaderComponent`. Todas heredan de `BasePage`, que tiene las esperas explícitas. |
| xUnit + BDD | **Reqnroll** (`Reqnroll.xUnit`). Los escenarios están escritos en lenguaje casi natural en `Features/*.feature`; el código de cada paso está en `Steps/`; lo que pasa antes y después de cada escenario está en `Hooks/`. |
| FluentAssertions | Las comprobaciones se leen como frases (`.Should().Be(...)`). En UC-3, `AssertionScope` revisa todos los productos y lista juntos todos los que no tienen descuento, en vez de parar en el primero. |
| Data-driven | `TestData/testdata.json` guarda los datos de los usuarios y el rango válido del login name (5 a 64). Las tablas `Examples` solo dicen qué usuario o qué caso usar, y el código lee los valores del JSON. |
| Ejecución en paralelo | xUnit ejecuta los tres features a la vez (`xunit.runner.json`, hasta 4 hilos). Cada hilo abre su propio navegador, así que no se pisan. |
| Logs | **Serilog** escribe en la consola y en `bin/Debug/net8.0/logs/run-<fecha-hora>.log`. Cada línea dice el hilo, el navegador y el escenario, para poder seguir cada prueba aunque corran a la vez. |

### Elección de selectores

Un selector es la "dirección" de un elemento dentro de la página. Un buen selector apunta a un único elemento,
lo hace por algo que **no cambia** cuando la web cambia de diseño y se entiende al leerlo.
Por eso se eligieron en este orden de preferencia:

1. **`id`** (`#...`): es único en la página por definición y es lo más estable y rápido.
   Se usa siempre que el elemento tiene uno.
2. **Atributo con significado** (`[title='Continue']`, `[href*='account/login']`): describe *qué es*
   el elemento (el botón "Continue", el enlace al login), no dónde está ni cómo se ve.
3. **Clase con significado** (`.pricenew`, `.priceold`, `.menu_specials`): la web usa esas clases
   para marcar qué es cada cosa, así que son estables.
4. **Estructura** (`>`, `:not()`, `:has()`): solo cuando no hay nada mejor, y siempre lo más corta posible.

Lo que se evitó a propósito:

- **XPath**: la tarea pide CSS. Además, CSS es más corto, más fácil de leer y algo más rápido.
- **Rutas largas y posiciones** (`div > div:nth-child(3) > span`): se rompen en cuanto la web añade
  o mueve un bloque.
- **Buscar por el texto visible**: cambia si la web cambia el texto o el idioma.

| Elemento | Selector | Por qué este |
|---|---|---|
| Campos del registro | `#AccountFrm_firstname`, `#AccountFrm_loginname`, ... | Cada campo tiene su propio `id`: único y estable. |
| Botón "Continue" del registro | `#AccountFrm button[title='Continue']` | Hay varios botones "Continue" en la web. El `id` del formulario dice *cuál* y el `title` dice *qué* botón. |
| Botón "Continue" de "I am a new customer" | `#accountFrm button[title='Continue']` | Igual: la página tiene dos formularios (cliente nuevo y login), y el `id` elige el correcto. |
| Error del login name | `.form-group:has(#AccountFrm_loginname) .help-block` | El mensaje no tiene `id`. `:has()` busca "el bloque que contiene el campo login name" y dentro su mensaje de ayuda, así no se confunde con los errores de los otros campos. |
| Enlace "Login or register" | `#customer_menu_top a[href*='account/login']` | El menú tiene `id`, y el `href` dice a dónde lleva el enlace, que no cambia aunque cambie el texto. |
| Enlace "Specials" | `#main_menu_top a.menu_specials` | El menú principal tiene `id`, y la web marca ese enlace con su propia clase. |
| Tarjetas de producto | `.thumbnails.grid > div:not(.clearfix)` | Los productos son los hijos directos de la rejilla. La web mete entre ellos `div.clearfix` vacíos solo para el diseño, y `:not()` los quita. |
| Nombre, precio nuevo y precio viejo | `.prdocutname`, `.pricenew`, `.priceold` | Se buscan **dentro de cada tarjeta**, no en toda la página, para que cada precio vaya con su producto. `.prdocutname` está mal escrito, pero es el nombre real de la clase en la web. |
| Botón ">" de la paginación | `ul.pagination li:not(.disabled) a[href*='page=']` | Solo enlaces activos que cambian de página. El código elige luego el que tiene el texto ">". |
| Títulos de página | `h1.heading1` | Es el título principal de cada página en esta web. |

Todos los selectores son constantes privadas al principio de su page object. Si la web cambia,
se arregla en un solo sitio y los pasos y escenarios no se tocan.

`:has()` necesita Chrome 105 o Firefox 121 o versiones más nuevas.

### Cómo fluye una prueba

1. `dotnet test` arranca xUnit, que encuentra los escenarios de los `.feature`.
2. Antes de cada escenario, el hook abre el navegador indicado en la fila de `Examples`.
3. Cada línea `Given / When / Then` llama a un método de `Steps/`.
4. Ese método usa los page objects para hacer clic o escribir, y FluentAssertions para comprobar el resultado.
5. Al terminar, el hook cierra el navegador. Si el escenario falló, antes guarda una captura de pantalla.

### Estructura del proyecto

```
AutomationTestStore.Tests/
  Core/         piezas comunes: DriverManager, DriverFactory, BrowserType,
                TestSettings (configuración), TestDataProvider (lee el JSON), LoggerConfig
  Pages/        page objects (+ Components/HeaderComponent)
  Features/     escenarios BDD: UC1_Registration, UC2_RegistrationValidation, UC3_SpecialOffers
  Steps/        código de cada paso de los escenarios
  Hooks/        abrir y cerrar el navegador, logs por escenario
  Models/       UserData (datos de un usuario), LoginNameRules (reglas de longitud)
  TestData/     testdata.json
  appsettings.json   URL de la tienda, headless, tiempos de espera
  xunit.runner.json  configuración del paralelo
  reqnroll.json      informe HTML
```

Cada capa solo usa las de debajo: `Core` no conoce las páginas, `Pages` no conoce los pasos, y `Steps` junta todo.

<a id="cómo-ejecutarlo"></a>
<img src=".github/readme/s04.svg" width="100%" alt="Cómo ejecutarlo"/>

Esta guía es para alguien que nunca ha ejecutado un proyecto .NET. Todos los comandos se escriben en una
**terminal**:

- **Windows:** abre "PowerShell" (búscalo en el menú Inicio).
- **macOS:** abre "Terminal" (en Aplicaciones → Utilidades).
- **Linux:** abre la terminal de tu escritorio.

### 1. Instalar lo necesario

| Qué | Para qué | Cómo comprobar que ya lo tienes |
|---|---|---|
| **.NET SDK 8** (o más nuevo) | Compilar y ejecutar las pruebas | `dotnet --version` muestra `8.x.x` o mayor |
| **Git** | Descargar el proyecto | `git --version` muestra una versión |
| **Google Chrome** | Navegador de las pruebas | Abre en tu equipo |
| **Mozilla Firefox** | Navegador de las pruebas | Abre en tu equipo |

Si al comprobarlo sale *"no se reconoce el comando"* o *"command not found"*, no está instalado.
Instálalo con el comando de tu sistema:

**Windows (PowerShell):**

```powershell
winget install Microsoft.DotNet.SDK.8
winget install Git.Git
winget install Google.Chrome
winget install Mozilla.Firefox
```

**macOS (con [Homebrew](https://brew.sh)):**

```bash
brew install --cask dotnet-sdk
brew install git
brew install --cask google-chrome firefox
```

**Linux (Ubuntu/Debian):**

```bash
sudo apt update
sudo apt install -y dotnet-sdk-8.0 git firefox
```

Chrome en Linux se descarga de https://www.google.com/chrome/. Si tu sistema no encuentra `dotnet-sdk-8.0`,
sigue la guía oficial: https://dotnet.microsoft.com/download/dotnet/8.0.

**Después de instalar, cierra la terminal y abre una nueva**, para que reconozca los programas nuevos.
Vuelve a comprobar con `dotnet --version`.

No hace falta instalar drivers de navegador (chromedriver, geckodriver): Selenium Manager descarga
solo el que corresponde a tu versión de Chrome y de Firefox la primera vez.

### 2. Descargar el proyecto

```bash
git clone https://github.com/AMluisXVI/automationteststore-tests.git
```

```bash
cd automationteststore-tests
```

El segundo comando te mete en la carpeta del proyecto. **Todos los comandos siguientes se ejecutan desde ahí.**

### 3. Ejecutar todas las pruebas

```bash
dotnet test
```

Qué va a pasar:

- La primera vez tarda más: descarga las librerías del proyecto (NuGet) y los drivers de los navegadores.
- Verás abrirse y cerrarse ventanas de Chrome y Firefox, varias a la vez (las pruebas corren en paralelo).
  **No las toques** mientras trabajan.
- Tarda unos 2 o 3 minutos en total.

Al final verás una línea de resumen como esta. Si dice `Failed: 0`, todo ha ido bien:

```
Passed!  - Failed:     0, Passed:    14, Skipped:     0, Total:    14
```

Si tu sistema está en español, sale traducida: `Correctas! - Con error: 0, Superado: 14, ... Total: 14`.

Son 14 ejecuciones: UC-1 ×4 (2 usuarios × 2 navegadores), UC-2 ×8 (4 longitudes × 2 navegadores) y UC-3 ×2 (1 por navegador).

Para parar las pruebas a mitad, pulsa `Ctrl + C`.

### 4. Otras formas de ejecutarlas

**Sin ventanas visibles (modo headless).** Los navegadores trabajan por detrás, sin abrir ventanas.
Es lo que se usa en un servidor de integración continua (CI).

Linux / macOS:

```bash
ATS_Headless=true dotnet test
```

Windows (PowerShell):

```powershell
$env:ATS_Headless="true"; dotnet test
```

En PowerShell la variable se queda puesta hasta que cierres la terminal. Para volver a ver las ventanas
sin cerrarla: `Remove-Item Env:ATS_Headless`.

Cualquier valor de `appsettings.json` se cambia igual, con el prefijo `ATS_`
(por ejemplo `ATS_PageLoadTimeoutSeconds=60`).

En CI (`.github/workflows/ui-tests.yml`) las pruebas se ejecutan así, en modo headless, en cada push y pull request a `main`. El informe HTML, los logs y las capturas quedan como artefacto del run.

**Solo un caso de uso** (cambia `UC_3` por `UC_1` o `UC_2`):

```bash
dotnet test --filter "FullyQualifiedName~UC_3"
```

**Solo un navegador** (cambia `Firefox` por `Chrome`):

```bash
dotnet test --filter "DisplayName~Firefox"
```

### 5. Ver los resultados

Cada ejecución deja, dentro de `AutomationTestStore.Tests/bin/Debug/net8.0/`:

- `reports/reqnroll_report.html`: informe con cada escenario y cada paso. Ábrelo con el navegador.
- `logs/run-<fecha-hora>.log`: el log completo de la ejecución.
- `logs/failed-<fecha-hora>.png`: una captura de pantalla por cada escenario que falle.

### Problemas frecuentes

| Qué ves | Qué hacer |
|---|---|
| `dotnet` no se reconoce como comando | Falta el SDK, o la terminal es anterior a instalarlo: instálalo y abre una terminal nueva. |
| `MSB1003: Specify a project or solution file` | No estás en la carpeta del proyecto: ejecuta `cd automationteststore-tests`. |
| Error de que no encuentra el navegador (`cannot find ... binary`) | Falta Chrome o Firefox: instálalo. |
| Falla un escenario con *503 Service Unavailable* o por tiempo de espera | La tienda pública está saturada o lenta, no es un fallo de las pruebas. Espera unos minutos y repite. Mira la captura en `logs/`. |
| La primera ejecución tarda mucho | Es normal: está descargando librerías y drivers. Las siguientes son más rápidas. |

<a id="informes"></a>
<img src=".github/readme/s05.svg" width="100%" alt="Informes"/>


- [Plan de pruebas](docs/TEST_PLAN.md): qué se prueba, cómo, los casos de prueba y los riesgos.
- [Informe de ejecución](docs/TEST_REPORT.md): resultados de la ejecución reportada (14 de 14 pasaron).
- [Informe HTML de esa ejecución](docs/execution-report.html): informe de Reqnroll con cada paso.

Cada `dotnet test` vuelve a generar:

- el informe HTML en `AutomationTestStore.Tests/bin/Debug/net8.0/reports/reqnroll_report.html`;
- el log en `AutomationTestStore.Tests/bin/Debug/net8.0/logs/`.

<a id="notas"></a>
<img src=".github/readme/s06.svg" width="100%" alt="Notas"/>


- **UC-1 crea una cuenta real** en la tienda pública cada vez que se ejecuta. Por eso el login name y el email
  se generan únicos en cada ejecución; si se repitieran, la tienda diría que ya existen.
- La tienda saluda por el **nombre de pila** ("Welcome back John"), no por el login name.
  Por eso UC-1 comprueba el nombre que viene en los datos de prueba.
- UC-2 prueba los **valores límite**: 4, 5, 64 y 65 caracteres. El rango válido es de 5 a 64 (está en `testdata.json`).
  Con 4 y 65 debe salir el error; con 5 y 64, no. Los errores suelen estar justo en los bordes, por eso se prueban esos.
- UC-3 recorre **todas las páginas** de ofertas, no solo la primera. Tiene un tope de 50 páginas para que,
  si la paginación de la web fallara, la prueba termine con un mensaje claro en vez de quedarse en bucle.
- La tienda pública a veces va lenta. Si la página de inicio tarda más de 30 s en cargar, se reintenta
  una vez; si vuelve a tardar, el escenario falla.
- La tienda también puede responder *503 Service Unavailable* (servidor saturado). Eso no se reintenta:
  el escenario falla y se guarda una captura junto al log (`logs/failed-<fecha-hora>.png`), que muestra el 503.
  Todo escenario que falla deja su captura.

<a id="english-version"></a>
<img src=".github/readme/s07.svg" width="100%" alt="English version"/>

**The task.** Automate three use cases on [automationteststore.com](https://automationteststore.com), runnable in parallel on Chrome and Firefox, with logs and data-driven tests:

| Use case | What the test does |
|---|---|
| **UC-1** Create an account | Opens "Login or register", chooses "I am a new customer", fills every required field and checks that "My Account" opens and the header says "Welcome back" with the user's first name. A unique login name and email are generated on every run. |
| **UC-2** Registration validation | Boundary values for the login name: 4, 5, 64 and 65 characters. The error under "Login name" must appear for 4 and 65 and not for 5 and 64. |
| **UC-3** Special offers | Opens "Specials" and checks that every product on every page has a discount. |

**How it is built.**

| Requirement | Where and how |
|---|---|
| Selenium WebDriver | `Core/DriverManager` is a **Singleton** with one browser per thread (`ThreadLocal`); `Core/DriverFactory` is a **Factory Method** that returns a configured Chrome or Firefox. |
| Page Object Model | One class per page in `Pages/`, plus `HeaderComponent`; all inherit explicit waits from `BasePage`. |
| BDD | **Reqnroll** scenarios in `Features/*.feature`, step code in `Steps/`, setup and teardown in `Hooks/`. |
| Assertions | FluentAssertions; UC-3 uses `AssertionScope` to list every product without a discount in one run. |
| Data-driven | `TestData/testdata.json` holds users and login-name rules; `Examples` tables only pick the case. |
| Parallel runs | xUnit runs the three features at once (up to 4 threads), each thread with its own browser. |
| Logs and evidence | Serilog logs per thread, browser and scenario; a screenshot is saved when a scenario fails. |
| Selectors | CSS only, chosen by stability: `id` first, then meaningful attributes and classes, structure only as a last resort. |

**Run it.** Needs the .NET 8 SDK, Git, Chrome and Firefox (Selenium Manager downloads the drivers). Clone with `git clone https://github.com/AMluisXVI/automationteststore-tests.git`, `cd automationteststore-tests`, then:

```bash
dotnet test                                   # all 14 tests
ATS_Headless=true dotnet test                 # headless, as in CI
dotnet test --filter "FullyQualifiedName~UC_3"
dotnet test --filter "DisplayName~Firefox"
```

**Reports.** [Test plan](docs/TEST_PLAN.md) · [Test report](docs/TEST_REPORT.md) (14 of 14 passed) · [Reqnroll HTML report](docs/execution-report.html). These documents are in Spanish.

<br>

<div align="center">

<a href="https://github.com/AMluisXVI"><img src="https://img.shields.io/badge/MORE_PROJECTS-000000?style=flat-square&logo=github&logoColor=e6edf3"/></a>
<a href="https://amluisxvi.github.io"><img src="https://img.shields.io/badge/PORTFOLIO-000000?style=flat-square&logo=googlechrome&logoColor=ffb86c"/></a>
<a href="https://www.linkedin.com/in/amluis16/"><img src="https://img.shields.io/badge/LINKEDIN-000000?style=flat-square&logo=linkedin&logoColor=58a6ff"/></a>

<br><br>
<img src=".github/readme/footer.svg" width="100%"/>

</div>
