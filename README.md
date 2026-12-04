# cometPOS

API REST para un sistema de punto de venta (POS), desarrollada con ASP.NET Core (.NET 10) y Entity Framework Core sobre PostgreSQL.

## Características

- **Organización**: gestión de empresas y sucursales (crear, listar, actualizar, desactivar).
- **Identidad y acceso**:
  - Autenticación por usuario/contraseña con emisión de JWT entregado en cookies `HttpOnly` (`access_token`) y refresh tokens con rotación.
  - Roles (`SuperAdmin`, `Admin`, etc.) protegiendo endpoints vía `[Authorize(Roles = ...)]`.
  - Bloqueo de cuenta por intentos fallidos (configurable) y endpoint de desbloqueo manual.
  - Cambio y reseteo de contraseñas.
  - Rate limiting en `login` y `refresh` para mitigar fuerza bruta.
- **Catálogo**: categorías, marcas, unidades de medida, productos, variantes y atributos.
- **Inventario**: lotes, series, movimientos e inventario por sucursal (modelado en EF Core).
- **Retornables**: control de envases/retornables y sus movimientos (modelado en EF Core).
- **Auditoría**: interceptor de EF Core (`AuditInterceptor`) que registra cambios en `AuditLog`, expuesto mediante un endpoint de consulta solo para `SuperAdmin`.
- Persistencia con Entity Framework Core (Npgsql) y migraciones versionadas.

## Estructura

```
cometPOS/
├── Controllers/
│   ├── Auditoria/      Consulta de logs de auditoría
│   ├── Catalogo/       Categorías, marcas, unidades de medida
│   ├── Identidad/      Auth (login/refresh/logout) y usuarios
│   └── Organizacion/   Sucursales
├── Data/               AppDbContext y AuditInterceptor
├── DTOs/                Objetos de transferencia de datos (por módulo)
├── Migrations/          Migraciones de EF Core
├── Models/
│   ├── Auditoria/       AuditLog
│   ├── Catalogo/        Producto, Categoria, Marca, Variantes, Atributos...
│   ├── Identidad/       Usuario, RefreshToken
│   ├── Inventario/      Lotes, series, movimientos de inventario
│   ├── Organizacion/     Empresa, Sucursal
│   └── Retornables/      Retornable, VarianteRetornable, movimientos
├── Services/
│   ├── Auditoria/       AuditService
│   └── Identidad/       TokenService, limpieza de refresh tokens
└── Program.cs
```

## Requisitos

### Software que debe estar instalado

| Software | Obligatorio | Para qué se usa |
|---|---|---|
| [.NET 10 SDK](https://dotnet.microsoft.com/download) | Sí | Compilar y ejecutar la API |
| [PostgreSQL 13+](https://www.postgresql.org/download/) | Sí | Base de datos |
| [Git](https://git-scm.com/downloads) | Sí | Clonar el repositorio |
| `dotnet-ef` (herramienta global) | Sí | Aplicar migraciones (`dotnet ef database update`) |
| Visual Studio 2026 o VS Code (con extensión C# Dev Kit) | Recomendado | Edición y depuración |
| pgAdmin o DBeaver | Opcional | Administrar la base de datos |
| Extensión REST Client / Postman | Opcional | Probar endpoints (`cometPOS.http`) |

Verifica la instalación:
```bash
dotnet --version
psql --version
git --version
dotnet ef --version
```

### Detalle de versiones

- [.NET 10 SDK]
- [PostgreSQL](https://www.postgresql.org/download/) — sin versión mínima fijada explícitamente; se recomienda una versión compatible con Npgsql 10.x (PostgreSQL 13 o superior).

### Paquetes NuGet principales

| Paquete | Versión | Uso |
|---|---|---|
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 10.0.14 | Validación de JWT (lectura desde cookie `access_token`) |
| `Microsoft.AspNetCore.OpenApi` | 10.0.14 | Documento OpenAPI (`/openapi/v1.json`) en desarrollo |
| `Microsoft.EntityFrameworkCore.Design` | 10.0.14 | Soporte de diseño para migraciones (`dotnet ef`) |
| `Microsoft.EntityFrameworkCore.Tools` | 10.0.14 | CLI de EF Core (`dotnet ef migrations`, `dotnet ef database update`) |
| `Npgsql.EntityFrameworkCore.PostgreSQL` | 10.0.3 | Proveedor de EF Core para PostgreSQL |

Estas versiones están fijadas en `cometPOS/cometPOS.csproj`; es la fuente de verdad si se actualizan paquetes — actualiza esta tabla cuando cambien.

Para instalar la herramienta global de EF Core (si no la tienes) usa la versión acorde al proyecto:
```bash
dotnet tool install --global dotnet-ef --version 10.0.14
# o si ya está instalada:
dotnet tool update --global dotnet-ef --version 10.0.14
```

### Requerimientos de la base de datos

- **Motor**: PostgreSQL 13 o superior (el proveedor Npgsql 10.x usa tipos como `jsonb`, por lo que no se admiten otros motores como SQL Server o MySQL).
- **Base de datos**: crear una base vacía (por ejemplo `cometpos`) antes de aplicar migraciones:
  ```sql
  CREATE DATABASE cometpos ENCODING 'UTF8';
  ```
- **Usuario**: un rol con permiso de conexión y de crear objetos (tablas, índices, secuencias) en el esquema `public` de esa base (por ejemplo, propietario de la base). Si se usa un usuario restringido, requiere `CREATE` sobre el esquema y acceso a la tabla `__EFMigrationsHistory`.
- **Codificación**: UTF-8.
- **Red**: el servidor debe aceptar conexiones desde la API (por defecto puerto `5432`; revisar `pg_hba.conf` y `listen_addresses` si no es local).
- **Extensiones**: no se requiere ninguna extensión adicional de PostgreSQL.
- **Esquema**: lo crean las migraciones de EF Core (`dotnet ef database update`); no se debe crear manualmente. Incluye tablas de organización (empresas, sucursales), identidad (usuarios, refresh tokens), catálogo, inventario, retornables, clientes y auditoría (`AuditLogs`, con columna `jsonb`).
- **Cadena de conexión** (se define en user-secrets o variable de entorno `ConnectionStrings__DefaultConnection`):
  `Host=localhost;Port=5432;Database=cometpos;Username=<usuario>;Password=<password>`
- **Producción**: usar SSL (`SSL Mode=Require`), contraseña robusta y respaldos periódicos (`pg_dump`).

## Configuración

1. Clona
   ```bash
   git clone <url-del-repositorio>
   cd cometPOS
   ```
2. Configura la cadena de conexión y los secretos (no se suben al repositorio) desde la carpeta del proyecto (`cometPOS/`):
   ```bash
   cd cometPOS
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=cometpos;Username=<usuario>;Password=<password>"
   dotnet user-secrets set "Jwt:Key" "<clave-secreta-larga>"
   dotnet user-secrets set "Jwt:Issuer" "cometPOS"
   dotnet user-secrets set "Jwt:Audience" "cometPOS"
   dotnet user-secrets set "Jwt:ExpireMinutes" "30"
   dotnet user-secrets set "Jwt:RefreshExpireDays" "7"
   ```
3. Configura los orígenes permitidos para CORS (requerido, ya que se envían credenciales/cookies) en `appsettings.json` o `appsettings.Development.json`:
   ```json
   {
     "Cors": {
       "Origenes": ["http://localhost:3000"]
     }
   }
   ```
4. (Opcional) Si la API corre detrás de un proxy inverso, define las IPs confiables:
   ```json
   {
     "ReverseProxy": {
       "KnownProxies": ["127.0.0.1"]
     }
   }
   ```
5. (Opcional) Ajusta los parámetros de bloqueo de cuenta y limpieza de refresh tokens (valores por defecto en `appsettings.json`):
   ```json
   {
     "Lockout": {
       "MaxIntentos": 5,
       "MinutosBloqueo": 15
     },
     "RefreshTokenCleanup": {
       "IntervalInDays": 6,
       "RetencionDias": 7
     }
   }
   ```
6. Aplica las migraciones:
   ```bash
   dotnet ef database update
   ```
7. Ejecuta el proyecto:
   ```bash
   dotnet run
   ```
   Por defecto queda disponible en `http://localhost:5135` (ver `Properties/launchSettings.json`). En entorno de desarrollo, el documento OpenAPI se expone en `/openapi/v1.json`.

## Autenticación

El login (`POST /api/auth/login`) devuelve el access token y el refresh token como cookies `HttpOnly`. Las solicitudes posteriores a endpoints protegidos no necesitan el header `Authorization`: basta con enviar las cookies (`credentials: include` desde el cliente). Usa `POST /api/auth/refresh` para renovar el access token y `POST /api/auth/logout` para cerrar sesión.

## Pruebas de endpoints

El archivo `cometPOS/cometPOS.http` contiene peticiones de ejemplo que puedes ejecutar con la extensión REST Client o con `dotnet` HTTP tooling. También puedes usar [Postman CLI](https://learning.postman.com/docs/postman-cli/postman-cli-overview/) (`postman collection run`, `postman mock`, etc.) si prefieres trabajar con colecciones de Postman.

## Licencia

Define aquí la licencia del proyecto.
