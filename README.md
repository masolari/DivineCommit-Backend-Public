# DivineCommit — Backend

API REST del sistema de venta de entradas del **Teatro La Divine**: autenticación con JWT, gestión de usuarios y roles, cartelera de funciones, reserva de asientos, pagos y reembolsos, entradas en PDF, reportes de ventas y correos transaccionales.

Proyecto desarrollado en equipo para la asignatura Ingeniería de Software.

## Stack

- **ASP.NET Core (.NET 10)**, C#: arquitectura Controllers / Services / Models
- **PostgreSQL** con Entity Framework Core (Npgsql) y migraciones
- **JWT Bearer** para autenticación y autorización por roles (Admin / User)
- **Cloudinary** (imágenes), **SendGrid** (correos), **QuestPDF** (entradas en PDF)
- **BCrypt** para el hash de contraseñas
- **Swagger / OpenAPI** y **Docker**

## Cómo correrlo

Requisitos: .NET 10 SDK y una base PostgreSQL.

La configuración se lee **solo desde variables de entorno** (no hay secretos en el repo). ASP.NET Core usa `__` como separador de secciones, así que `Jwt__Key` equivale a `Jwt:Key`.

1. Copia `.env.example` a `.env` y completa los valores. `appsettings.Example.json` muestra la misma estructura si prefieres crear un `appsettings.Development.json` local (ambos están en `.gitignore`).
2. Carga las variables y ejecuta:

   ```powershell
   Get-Content .env | Where-Object { $_ -match '^\s*[^#].*=' } | ForEach-Object {
       $name, $value = $_ -split '=', 2
       [Environment]::SetEnvironmentVariable($name.Trim(), $value.Trim(), 'Process')
   }
   dotnet tool install --global dotnet-ef   # una sola vez
   dotnet ef database update
   dotnet run
   ```

   ```bash
   while IFS='=' read -r k v; do [[ $k =~ ^[A-Za-z_] ]] && export "$k=$v"; done < .env
   dotnet ef database update
   dotnet run
   ```

3. Swagger queda en `http://localhost:<puerto>/swagger` (solo en `Development`).

Al iniciar con la base vacía, el seeder crea los roles y un administrador usando `ADMIN_EMAIL` y `ADMIN_PASSWORD`.

### Con Docker

```bash
docker build -t divinecommit-backend .
docker run --env-file .env -p 8080:8080 divinecommit-backend
```
