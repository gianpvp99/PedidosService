# \# PedidosService

# 

# Gestión de pedidos con React, TypeScript, ASP.NET Core 8 y SQL Server.

# 

# \## Requisitos

# 

# En Windows, usa PowerShell 7.4+, el SDK de .NET 9 (desde 9.0.200), el runtime de ASP.NET Core 8, Node.js 24 y SQL Server.

# 

# \## API

# 

# Ejecuta estos comandos desde la raíz. La configuración de secretos se hace una sola vez.

# 

# ```powershell

# Set-Location .\\src\\PedidosService.Api

# dotnet dev-certs https --trust

# dotnet user-secrets set 'Jwt:Clave' (\[Convert]::ToBase64String(\[Security.Cryptography.RandomNumberGenerator]::GetBytes(32)))

# dotnet user-secrets set 'UsuarioDemo:Email' 'demo@pedidos.local'

# dotnet user-secrets set 'UsuarioDemo:Password' (Read-Host 'Elige una contraseña de prueba' -MaskInput)

# dotnet run --launch-profile https

# ```

# 

# La API crea `PedidosServiceDev` y el usuario de prueba en el primer arranque. Usa SQL Server local (`Server=.`) con autenticación de Windows. Para cambiar de instancia, edita `ConnectionStrings:Pedidos` en `appsettings.Development.json`.

# 

# \## Frontend

# 

# Abre otra terminal en la raíz del repositorio.

# 

# ```powershell

# Set-Location .\\frontend

# npm.cmd ci

# npm.cmd run dev

# ```

# 

# Abre la URL que muestra Vite e ingresa con `demo@pedidos.local` y la contraseña que elegiste.

# 

# \## Verificación

# 

# Ejecuta `dotnet test PedidosService.slnx` desde la raíz. Consulta los endpoints en \[Swagger](https://localhost:7269/swagger) y el esquema en el \[script SQL](scripts/PedidosService.sql).

# 

# Al eliminar un pedido, su número queda reservado. Si se reutiliza, la API devuelve `409 Conflict`.

# 

