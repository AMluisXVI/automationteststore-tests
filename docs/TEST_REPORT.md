# Informe de ejecución de pruebas – AutomationTestStore UI

| | |
|---|---|
| **Plan de pruebas** | [TEST_PLAN.md](TEST_PLAN.md) |
| **Fecha de ejecución** | 2026-11-25, 22:09:32 – 22:11:16 (hora local); con el código de este repositorio, salvo el tope de seguridad de 50 páginas en `SpecialsPage`, añadido el 2026-11-26 (después se volvió a ejecutar UC-3: pasaron 2 de 2) |
| **Comando** | `ATS_Headless=true dotnet test` |
| **Resultado** | ✅ **CORRECTO** – pasaron 14 de 14 ejecuciones |

## 1. Resumen

| Métrica | Valor |
|---|---|
| Ejecuciones planificadas / ejecutadas | 14 / 14 |
| Pasaron | 14 (100 %) |
| Fallaron | 0 |
| Omitidas | 0 |
| Defectos del producto encontrados | 0 |
| Duración real | 1 min 44 s |
| Suma de las duraciones de las pruebas | 2 min 59 s (179,0 s) |
| Aceleración por el paralelo | ≈ 1,7× (3 clases de feature a la vez) |

| Caso de uso | Ejecuciones | Pasaron | Fallaron |
|---|---|---|---|
| UC-1 Registro de cuenta | 4 | 4 | 0 |
| UC-2 Validación del formulario de registro | 8 | 8 | 0 |
| UC-3 Ofertas especiales | 2 | 2 | 0 |
| **Total** | **14** | **14** | **0** |

## 2. Entorno

| Elemento | Valor |
|---|---|
| Sistema operativo | Fedora Linux 45 (kernel 7.3.5) |
| .NET SDK | 10.0.115 (el proyecto apunta a net8.0) |
| Chrome | 156.0.8078.79, headless |
| Firefox | 161.0, headless |
| Frameworks | xUnit 2.9.3, Reqnroll 3.3.4, Selenium 4.53.0, FluentAssertions 7.2.0, Serilog 4.4.0 |
| Web | https://automationteststore.com |

## 3. Resultados por caso de prueba

| ID | Título | Datos | Chrome | Firefox |
|---|---|---|---|---|
| TC-01 | Registrar un cliente de Reino Unido | `ukCustomer` | ✅ 14,7 s | ✅ 21,4 s |
| TC-02 | Registrar un cliente de España | `spainCustomer` | ✅ 14,5 s | ✅ 13,3 s |
| TC-03 | Login name demasiado corto | 4 caracteres | ✅ 10,3 s | ✅ 9,5 s |
| TC-04 | Login name en el mínimo | 5 caracteres | ✅ 38,4 s ¹ | ✅ 8,6 s |
| TC-05 | Login name en el máximo | 64 caracteres | ✅ 9,4 s | ✅ 8,6 s |
| TC-06 | Login name demasiado largo | 65 caracteres | ✅ 8,8 s | ✅ 8,9 s |
| TC-07 | Todas las ofertas tienen descuento | – | ✅ 5,5 s | ✅ 7,1 s |

¹ La página de inicio no cargó en 30 s; `HomePage.Open()` reintentó una vez y la prueba pasó (ver la línea del log "retrying once").

## 4. Evidencias del log de ejecución

| Comprobación | Valor observado |
|---|---|
| UC-1, título de *My Account* | `MY ACCOUNT John` / `MY ACCOUNT Lucia` (en los dos navegadores) |
| UC-1, cabecera | contiene `Welcome back John` / `Welcome back Lucia` |
| UC-2, texto del error (4 y 65 caracteres, y formulario vacío) | `Login name must be alphanumeric only and between 5 and 64 characters!` |
| UC-2, texto del error (5 y 64 caracteres) | vacío – sin error de longitud |
| UC-3, productos encontrados | 8 productos en 1 página, todos con precio antiguo y nuevo, el nuevo menor |
| Paralelo | UC-1, UC-2 y UC-3 empezaron en el mismo milisegundo (22:09:32.267) en los hilos T19, T13 y T20, cada uno con su propio navegador |

Detalle completo paso a paso: [execution-report.html](execution-report.html) (informe HTML de Reqnroll, 218 pasos, todos correctos).

## 5. Defectos

No se encontraron defectos del producto.

## 6. Observaciones

1. **El saludo usa el nombre de pila.** La tarea dice "Welcome back &lt;your_username&gt;", pero la web saluda con el *nombre de pila* del cliente, tanto en la cabecera como en la página *My Account*. Las pruebas comprueban el nombre de pila de los datos de prueba.
2. **Primero sale una página de confirmación.** Tras el registro la web muestra "Your account has been created!"; *My Account* se abre al pulsar *Continue*. El escenario incluye este paso.
3. **Hoy las ofertas caben en una página.** El recorrido de la paginación se verificó en Chrome y Firefox con `limit=4` (2 páginas de 4 productos), pero en esta ejecución había una sola página de 8 productos.
4. **No hay diferencia real de velocidad entre navegadores.** Chrome tardó 102 s en total y Firefox 77 s, pero 30 s del tiempo de Chrome son el reintento de la página de inicio en TC-04; sin él, los dos quedan parecidos. No hay diferencias funcionales.
5. **Datos de prueba en la web pública.** Esta ejecución creó 4 cuentas de cliente nuevas con login names generados.
6. **Tiempos de carga agotados en ejecuciones anteriores.** El 23 y 24 de noviembre, antes de que existiera el reintento, 3 de 10 ejecuciones completas tuvieron estos tiempos agotados (5 ejecuciones de prueba, en los dos navegadores), siempre al abrir la página de inicio; ninguna comprobación falló. La causa probable está en la observación 7. El límite se puede subir para una ejecución con `ATS_PageLoadTimeoutSeconds=60`.
7. **Reintento, capturas y el 503 (25 de noviembre).** Ahora la apertura de la página de inicio se reintenta una vez, y un escenario que falla guarda una captura. En 7 ejecuciones completas, el reintento recuperó un tiempo agotado real, y 3 ejecuciones tuvieron un fallo cada una, siempre después de enviar un formulario: en 2 de ellas la captura muestra a la tienda respondiendo *503 Service Unavailable*; la tercera (19:52, antes de añadir las capturas) falló en el mismo punto. No falló ninguna comprobación de las pruebas. Esas 7 ejecuciones fueron seguidas (unos 2 minutos entre una y otra), justo después de un script que cargó la página de inicio 180 veces; ninguna otra ejecución de pruebas usaba la tienda a la vez. Tres ejecuciones posteriores, solas y separadas 3 minutos, pasaron 14/14 (este informe es la tercera; usó el único reintento), así que lo más probable es que el 503 viniera de nuestro propio ritmo de peticiones a la tienda pública.

## 7. Conclusión

Todos los escenarios planificados de UC-1, UC-2 y UC-3 pasaron en Chrome y Firefox, ejecutados en paralelo, con los datos tomados de `testdata.json` y la ejecución registrada en el log de Serilog. Se cumplen los criterios de salida del plan de pruebas.
