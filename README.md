# Sistema de administración de restaurante

Aplicación de escritorio hecha con **C# y Windows Forms** para administrar productos, categorías, roles y usuarios. La información se almacena en **SQL Server** mediante **Entity Framework Core**.

## Requisitos

- Windows
- Visual Studio con soporte para desarrollo de escritorio de .NET
- .NET 10 SDK
- SQL Server local
- Herramientas de Entity Framework Core para aplicar migraciones desde Visual Studio

## Configuración

La cadena de conexión se configura en `Datos/RestauranteDbContext.cs`.
Por defecto, la aplicación utiliza SQL Server en `localhost` y una base de datos llamada `RestauranteDb`.

Antes de ejecutar la aplicación, comprueba que la cadena de conexión corresponda a tu instancia de SQL Server y a tu método de autenticación. No guardes contraseñas reales en el repositorio.

## Crear o actualizar la base de datos

En Visual Studio:

1. Abre **Herramientas → Administrador de paquetes NuGet → Consola del Administrador de paquetes**.
2. Selecciona `Restaurante` como **Proyecto predeterminado**.
3. Ejecuta:

   ```powershell
   Update-Database
   ```

Este comando crea o actualiza las tablas definidas por las migraciones del proyecto.
Si prefieres ejecutar SQL manualmente, asegúrate de crear el esquema correspondiente a las entidades y relaciones actuales.

## Ejecutar

Abre `Restaurante.csproj` en Visual Studio, restaura los paquetes y ejecuta el proyecto. 
El menú principal permite abrir las pantallas de administración de productos, roles y usuarios.

## Funcionalidades

- **Productos:** consultar, crear, editar y eliminar productos.
- **Categorías:** consultar categorías disponibles para asignarlas a productos.
- **Roles:** consultar, crear, editar y eliminar roles.
- **Usuarios:** consultar, crear, editar y eliminar usuarios; asignarles un rol.
- **Validación y mensajes:** los formularios informan al usuario de errores, validaciones y operaciones completadas.

Los roles asignados a usuarios no se pueden eliminar mientras tengan usuarios asociados. 
El nombre de usuario debe ser único.

## Tablas principales

| Tabla | Propósito |
|---|---|
| `Productos` | Datos de los productos y referencia a su categoría. |
| `Categorias` | Categorías disponibles para los productos. |
| `Roles` | Roles que se pueden asignar a los usuarios. |
| `Usuarios` | Datos de las cuentas y referencia al rol asignado. |
| `__EFMigrationsHistory` | Registro interno de migraciones aplicadas por Entity Framework Core. |

`Productos.CategoriasId` referencia a `Categorias.Id`. `Usuarios.RolId` referencia a `Roles.Id`.

## Organización del proyecto

- `Presentacion/`: formularios Windows Forms y controles de la interfaz.
- `Negocio/`: servicios con las operaciones y reglas de la aplicación.
- `Datos/`: contexto de Entity Framework Core y entidades.
- `Migrations/`: cambios versionados del esquema de la base de datos.

La interfaz llama a los servicios de negocio, y estos acceden a SQL Server usando Entity Framework Core.
Las consultas de EF Core parametrizan los valores para evitar construir SQL concatenando entradas del usuario.

## Contraseñas

Las contraseñas nuevas o modificadas se guardan como hashes PBKDF2 con sal; no se almacenan en texto plano. Este sistema administra usuarios y roles,
pero no incluye por sí mismo un formulario de inicio de sesión ni verificación de contraseñas.

##Script de base de datos


USE [RestauranteDb];
GO

IF OBJECT_ID(N'dbo.Roles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Roles
    (
        Id     int IDENTITY(1,1) NOT NULL,
        Nombre nvarchar(80) NOT NULL,
        CONSTRAINT PK_Roles PRIMARY KEY (Id)
    );
END;
GO

IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios
    (
        Id              int IDENTITY(1,1) NOT NULL,
        NombreUsuario   nvarchar(50) NOT NULL,
        NombreCompleto  nvarchar(120) NOT NULL,
        Correo          nvarchar(254) NOT NULL,
        ContrasenaHash  nvarchar(256) NOT NULL,
        RolId           int NOT NULL,
        CONSTRAINT PK_Usuarios PRIMARY KEY (Id),
        CONSTRAINT FK_Usuarios_Roles_RolId
            FOREIGN KEY (RolId) REFERENCES dbo.Roles(Id)
            ON DELETE NO ACTION
    );

    CREATE UNIQUE INDEX IX_Usuarios_NombreUsuario
        ON dbo.Usuarios (NombreUsuario);

    CREATE INDEX IX_Usuarios_RolId
        ON dbo.Usuarios (RolId);
END;
GO
<img width="886" height="659" alt="image" src="https://github.com/user-attachments/assets/da6d78d3-a127-4249-8e84-4e9109e06c62" />

##Funcionalidad

<img width="340" height="314" alt="image" src="https://github.com/user-attachments/assets/811137e8-8408-49a4-8a38-51a4f217394b" />

<img width="784" height="558" alt="image" src="https://github.com/user-attachments/assets/d90fe7e3-f338-4c17-b343-606eb5164391" />

<img width="860" height="558" alt="image" src="https://github.com/user-attachments/assets/0d5d82ae-2e31-4b65-a9df-f36eeda171eb" />

<img width="631" height="501" alt="image" src="https://github.com/user-attachments/assets/568528ae-3fc1-4197-9534-c8a4043352cf" />

<img width="886" height="444" alt="image" src="https://github.com/user-attachments/assets/61bf7034-3511-4b02-80a1-91d9de63ae4f" />
