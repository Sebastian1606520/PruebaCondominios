# PruebaCondominios - Sistema de Gestión de Condominios

Sistema web desarrollado en **ASP.NET Core MVC** y **Bootstrap 5** para la gestión integral de condominios, domicilios, residentes, roles, permisos, áreas comunes y arriendos.

## Requisitos previos

- **.NET SDK** compatible con el proyecto.
- **SQL Server** y **SQL Server Management Studio (SSMS)**.
- **Visual Studio 2026** (o CLI de .NET).

## Configuración de la base de datos (SQL Server)

1. **Cadena de conexión:** El proyecto ya tiene configurada en `appsettings.json` la conexión a SQL Server con las siguientes credenciales de desarrollo:
   - **Usuario SQL Server:** `sa`
   - **Contraseña SQL Server:** `123`
   *(Si en tu equipo local la instancia de SQL Server tiene otro nombre de servidor o clave de `sa`, ajusta únicamente el parámetro `Server` o `Password` en `appsettings.json`).*

2. **Carga obligatoria de datos iniciales (IMPORTANTE):**
   - La base de datos inicia completamente vacía.
   - Antes de ejecutar la aplicación, es **indispensable ejecutar el script SQL con la estructura y los datos iniciales (seed)** en SQL Server.
   - Sin estos datos iniciales (roles, permisos, menús dinámicos, estados y catálogos base), el sistema no cargará los módulos ni permitirá navegar correctamente.
  
3. **Si no se carga los datos inciales se crea un usuario Administrador por código**
   - Por código se crea un usuario con el rol Administrador para poder visualizar el sistema y todos los modulos que lo componen
   - Este usuario con el rol específico se lo puede visualizar en la carpeta Utilitarios, en donde se tiene el archivo para iniciar el usuario el cual se carga en la base de datos Condominios
   - El nombre de usuario creado es: `admin_condominio`
   - La contraseña del usuario creado es: `1234`
