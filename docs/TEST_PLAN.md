# Plan de pruebas – AutomationTestStore UI

| | |
|---|---|
| **Aplicación bajo prueba** | https://automationteststore.com (tienda pública de demostración) |
| **Nivel / tipo de prueba** | Nivel de sistema, regresión funcional de interfaz, automatizada |
| **Versión de este plan** | 1.0 – 2026-11-19 |

## 1. Objetivo

Verificar, con pruebas automáticas de interfaz, tres funciones de la tienda que usa el cliente:

- **UC-1** – un cliente nuevo puede registrarse y queda con la sesión iniciada.
- **UC-2** – el formulario de registro rechaza un login name cuya longitud está fuera del rango válido.
- **UC-3** – todos los productos de la página *Specials* se muestran con descuento.

La suite debe ejecutarse en Chrome y Firefox, en paralelo, estar guiada por datos (data-driven) y registrar en un log el flujo de ejecución.

## 2. Alcance

**Dentro del alcance**

| Área | Qué se comprueba |
|---|---|
| Registro (UC-1) | "Login or register" → "I am a new customer" → rellenar todos los campos obligatorios → cuenta creada → página *My Account* con el nombre del cliente → la cabecera muestra "Welcome back &lt;nombre&gt;" |
| Validación del registro (UC-2) | Enviar el formulario vacío muestra el error del login name; las longitudes del login name en los límites y junto a ellos (4, 5, 64, 65) muestran el error solo cuando están fuera del rango |
| Ofertas especiales (UC-3) | El enlace "Specials" de la cabecera abre la página; cada producto de cada página de la paginación tiene precio antiguo y precio nuevo, y el nuevo es menor |
| Navegadores | Google Chrome y Mozilla Firefox (última versión estable) |

**Fuera del alcance**

- Mensajes de validación de campos distintos de *Login name*.
- Inicio de sesión de un cliente existente, compra, carrito y búsqueda.
- Otros navegadores (Edge, Safari), diseño móvil, pruebas de accesibilidad, rendimiento y seguridad.
- Borrar las cuentas que crea UC-1 (la tienda pública no ofrece forma de hacerlo).

## 3. Enfoque de pruebas

| Técnica | Cómo se aplica |
|---|---|
| **BDD** | Los escenarios están escritos en Gherkin (`Features/*.feature`) con Reqnroll; cada caso de uso es un `Scenario Outline`. |
| **Data-driven** | Los datos de prueba están en `TestData/testdata.json`. Las tablas `Examples` los referencian por clave (`ukCustomer`, `tooShort`, …) y añaden la columna `browser`. |
| **Análisis de valores límite** | UC-2 usa las longitudes mín−1, mín, máx, máx+1 = 4, 5, 64, 65 (rango válido 5–64, guardado en `testdata.json`). |
| **Partición de equivalencia** | UC-1 usa dos perfiles de cliente de países y regiones distintos (United Kingdom / Greater London, Spain / Madrid). |
| **Cross-browser** | Cada fila de escenario se ejecuta una vez en Chrome y otra en Firefox. |
| **Ejecución en paralelo** | xUnit ejecuta en paralelo las tres clases de feature; cada hilo tiene su propio navegador (singleton `DriverManager` con `ThreadLocal`). |
| **Datos únicos** | El login name y el email se generan en cada ejecución, así UC-1 se puede repetir sin errores de "ya registrado". |

**Herramientas:** .NET 8, xUnit, Reqnroll, Selenium WebDriver 4 (Selenium Manager descarga los drivers), FluentAssertions, Serilog. Los localizadores son solo CSS; la interacción con las páginas pasa por Page Objects.

## 4. Casos de prueba

| ID | Caso de uso | Título | Datos de prueba (clave → valor) | Resultado esperado |
|---|---|---|---|---|
| TC-01 | UC-1 | Registrar un cliente de Reino Unido | `ukCustomer` → John Tester, London, United Kingdom / Greater London | Página "Your account has been created!"; la página *My Account* contiene "John"; la cabecera contiene "Welcome back John" |
| TC-02 | UC-1 | Registrar un cliente de España | `spainCustomer` → Lucia Prueba, Madrid, Spain / Madrid | Igual que TC-01, con "Lucia" |
| TC-03 | UC-2 | Login name demasiado corto | formulario vacío, luego `tooShort` → 4 caracteres | Error "Login name must be alphanumeric only and between 5 and 64 characters!" tras enviar vacío y tras 4 caracteres |
| TC-04 | UC-2 | Login name en el mínimo | formulario vacío, luego `minLength` → 5 caracteres | Error tras enviar vacío; **sin** error tras 5 caracteres |
| TC-05 | UC-2 | Login name en el máximo | formulario vacío, luego `maxLength` → 64 caracteres | Error tras enviar vacío; **sin** error tras 64 caracteres |
| TC-06 | UC-2 | Login name demasiado largo | formulario vacío, luego `tooLong` → 65 caracteres | Error tras enviar vacío y tras 65 caracteres |
| TC-07 | UC-3 | Todas las ofertas tienen descuento | – | La página lista al menos un producto; cada producto tiene precio antiguo y nuevo; precio nuevo < precio antiguo, en todas las páginas de la paginación |

Cada caso de prueba se ejecuta en **Chrome y Firefox** → 7 casos × 2 navegadores = **14 ejecuciones**.

Trazabilidad: UC-1 → TC-01, TC-02 · UC-2 → TC-03 … TC-06 · UC-3 → TC-07.

## 5. Entorno de pruebas

| Elemento | Valor |
|---|---|
| Sistema operativo | Fedora Linux 45 (sirve cualquier sistema con .NET 8 y los navegadores) |
| Runtime | .NET SDK 8 o superior (net8.0, funciona también con un runtime más nuevo) |
| Navegadores | Google Chrome (estable), Mozilla Firefox (estable) |
| Drivers | Los resuelve automáticamente Selenium Manager para la versión instalada de cada navegador |
| Configuración | `appsettings.json`; cualquier valor se puede cambiar con una variable de entorno `ATS_` (por ejemplo `ATS_Headless=true`) |
| Red | Acceso a internet a automationteststore.com |

## 6. Criterios de entrada y salida

**Entrada**

- La web está accesible y la solución compila sin errores ni avisos.
- Chrome y Firefox están instalados.

**Salida**

- Se han ejecutado las 14 ejecuciones.
- Pasa el 100 % de las ejecuciones, o cada fallo se analiza y se reporta como defecto del producto o defecto de la prueba.
- Se generan el informe de ejecución (`docs/TEST_REPORT.md`) y el informe HTML.

## 7. Riesgos y mitigaciones

| Riesgo | Impacto | Mitigación |
|---|---|---|
| La tienda pública va lenta o se cae un rato | Fallos falsos | Esperas explícitas (10 s) y esperas a la recarga de página; un reintento si la página de inicio no carga; captura de cada fallo; repetir la ejecución antes de reportar un defecto |
| Cambia el contenido de la web (número de ofertas, textos) | Las comprobaciones dejan de ser correctas | Las comprobaciones verifican reglas (precio antiguo > nuevo, error solo fuera del rango), no cantidades fijas |
| Las ofertas ocupan varias páginas | No se comprueban los productos de las páginas siguientes | `SpecialsPage` sigue el enlace ">" de la paginación hasta la última página (verificado a mano con `limit=4`) |
| Hay un driver de navegador viejo instalado en el equipo | El navegador no arranca | Se obliga a Selenium Manager a ignorar los drivers del `PATH` y usar el que corresponde |
| Ejecuciones en paralelo compartiendo un navegador | Pruebas inestables, pasos mezclados | Un WebDriver por hilo; un navegador por escenario |
| UC-1 crea cuentas reales en cada ejecución | Crecen los datos de prueba en la web pública | Login names únicos generados; se acepta, porque la web no permite borrar cuentas |

## 8. Entregables

- Código fuente de la solución de pruebas y `README.md` (descripción de la tarea, cómo ejecutarla).
- Este plan de pruebas.
- Informe de ejecución `docs/TEST_REPORT.md`.
- Informe HTML generado en cada ejecución: `AutomationTestStore.Tests/bin/Debug/net8.0/reports/reqnroll_report.html` (hay una copia de la ejecución reportada en `docs/execution-report.html`).
- Log de ejecución: `AutomationTestStore.Tests/bin/Debug/net8.0/logs/run-<fecha-hora>.log`.
