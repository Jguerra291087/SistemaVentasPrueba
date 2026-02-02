# SalesSystem - Sistema de Productos y Ventas

Sistema de escritorio que gestiona productos y ventas, con base de datos SQL Server. Desarrollada en .NET 8 con  arquitectura limpia.

## Características

- **Autenticación** con JWT (JSON Web Tokens)
- **Gestión de productos** (CRUD): crear, listar, editar y eliminar productos
- **Registro de ventas** permitiendo varios ítems por venta
- **Reportes** de ventas con filtros por fecha y paginación
- **Patrón de resiliencia** (Polly): reintentos automáticos
- **Interfaz ** en Windows Forms

## Tecnologías

| Componente        | Tecnología                    |
|-------------------|-------------------------------|
| Lenguaje          | C#                            |
| Plataforma        | .NET 8                        |
| Base de datos     | SQL Server (Express/LocalDB)  |
| ORM               | Entity Framework Core         |
| UI                | Windows Forms                 |
| Autenticación     | JWT, BCrypt.NET-Next          |
| Resiliencia       | Polly                         |
| Arquitectura      | Clean Architecture             |

## Arquitectura

```
SalesSystem/
├── Entities/ # SalesSystem.Domain – Entidades (Products, Sales, ItemSales, User)
├── SalesSystem.Application/ # Interfaces (IAuthService, IProductsService, ISalesService, IUnitOfWork, repos), servicios, PagedResult
├── SalesSystem.Infrastructure/ # DbContext, migraciones, repositorios, UnitOfWork, JWT, BCrypt, Polly
└── SalesSystem/ # SalesSystem.WinForms – Formularios (Login, Main, Productos, Ventas, Reportes), Program.cs, SessionContext
```

## Requisitos previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server) (o SQL Server LocalDB)

## Inicio rápido

### Ejecución local

1. **Configurar la base de datos**
   - Crear la base de datos `SalesSystem` en SQL Server
   - O usar LocalDB (la cadena de conexión por defecto lo usa)
   - Las migraciones se aplican automáticamente al iniciar la aplicación.

2. **Configurar la cadena de conexión**
   - Editar `DesignTimeDbContextFactory.cs` y ajustar `Program.cs`

4. **Ejecutar la aplicación de escritorio**
   ```bash
   cd SalesSystem.WinForms
   dotnet run
   ```

## Usuario por defecto

Al iniciar la aplicación por primera vez se crea un usuario administrador:

| Campo       | Valor     |
|-------------|-----------|
| Usuario     | `admin`  |
| Contraseña  | `admin`|

