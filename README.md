# ServiceTopUps

API **ASP.NET Core 8** para **recargas móviles (top-ups)** y operaciones relacionadas: cotización de precios, catálogo de productos y proveedores, ubicación, destinatarios, transacciones y envío de recibos por correo. Integra **Ding Connect** como proveedor externo, **Redis**, **SendGrid**, **LaunchDarkly**, **Application Insights** y varias bases SQL vía **Dapper**.

## Arquitectura

| Proyecto | Rol |
|----------|-----|
| **ServiceTopUps.WebApi** | Host HTTP, Swagger, instaladores de DI, filtros de excepciones, autorización JWT / IdentityServer. |
| **ServiceTopUps.Core** | Casos de uso (MediatR-style `IRequest` / `IRequestDispatcher`), validaciones FluentValidation, modelos, contratos de acceso a datos e infraestructura (interfaces). |
| **ServiceTopUps.Infrastructure** | Implementaciones: **Ding**, pago, caché Redis, correo SendGrid, LaunchDarkly, Serilog, Identity Server cliente, etc. |
| **ServiceTopUps.Persistence** | Conexiones y repositorios **Dapper** contra catálogos TopUps, Wiresearch, WireTransac, WireSecurity. |
| **ServiceTopUps.UnitTest** | Pruebas **xUnit** + **Moq** sobre handlers y servicios. |

## Dependencias corporativas (NuGet)

Los paquetes **`Intermex.Online.Common.Services.Definitions`** y **`Intermex.Online.Common.WebApi.IdentityServer`** siguen referenciados por **identificador de paquete** y exponen tipos en el espacio de nombres `Intermex.Online.Common.*` (contratos de logging, entidades compartidas, extensiones y configuración de IdentityServer). El código **propio** usa el prefijo **`ServiceTopUps.*`**. Para compilar necesitas un feed NuGet donde existan esas versiones, o sustituirlos por tus propias abstracciones equivalentes.

## Configuración

Valores en `ServiceTopUps.WebApi/appsettings.json` (y `appsettings.Development.json`):

- **ConnectionStrings** — WireTransac, Wiresearch, WireDataEntry, WireSecurity, WireCompliance, Marketing, TopUpsCatalogs, TopUpsTransac (en el repo están como **localhost** + **Integrated Security** para desarrollo).
- **Redis** — servidor local por defecto.
- **IdentityServerSettings** / **IdentityServerSettingsForPrivateApi** — autoridad OIDC y cliente (placeholders).
- **DingSettings** — URL base y **ApiKey** (vacío en plantilla).
- **SendgridSettings**, **LaunchDarklySettings**, **HealthCheckKeys** — rellenar según entorno.

Usa **User Secrets** o variables de entorno en producción; no subir claves reales.

## Compilar y ejecutar

```powershell
dotnet restore .\ServiceTopUps.sln
dotnet build .\ServiceTopUps.sln
dotnet run --project .\ServiceTopUps.WebApi\ServiceTopUps.WebApi.csproj
```

Pruebas:

```powershell
dotnet test .\ServiceTopUps.sln
```

## API (rutas principales)

Los controladores usan rutas en minúsculas, por ejemplo:

- `transaction` — envío de top-up, consulta de transacción, recibo, reintento de correo, etc.
- `pricing`, `products`, `providers`, `recipient`, `countries`, `location` — según los controladores bajo `Controllers/`.

Documentación interactiva: **Swagger** (`Swagger` en configuración).

## Limpieza de marca en el código

- Solución y proyectos renombrados de **`Intermex.TopUps.*`** a **`ServiceTopUps.*`**.
- `appsettings` sin secretos ni hosts de empresa; Swagger con título genérico **Service TopUps API**.
- Donde aún aparece **`Intermex`** suele ser solo el prefijo de espacio de nombres **`Intermex.Online.Common`** procedente de los paquetes NuGet mencionados arriba.

---

*README basado en la estructura actual del repositorio.*
