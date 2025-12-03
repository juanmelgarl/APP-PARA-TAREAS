# Gestor de Tareas en WinForms

Aplicación de escritorio en **C# WinForms** que permite gestionar tareas con operaciones **CRUD** (crear, leer, actualizar y eliminar).  
El proyecto utiliza **SQL Server** como base de datos, **Entity Framework Core** como ORM, y está diseñado con **arquitectura en capas**

##  Características
- Conexión a **SQL Server** mediante Entity Framework Core.
- Operaciones CRUD completas sobre la entidad `Tarea`.
- Interfaz gráfica con **DataGridView** para visualizar las tareas.
- Uso de **FlowLayoutPanel** para organizar botones y acciones.
- Consultas con **LINQ** para filtrar y ordenar tareas (pendientes, completadas, búsqueda por título).

##  Arquitectura
El proyecto está dividido en capas:
- **Domain** → Entidades (`Tarea`).
- **Infrastructure.Data** → Contexto de base de datos (`AppDbContext`).
- **Repository** → Servicios y lógica de acceso a datos (`Tareaservice`).
- **Application (WinForms)** → Formularios (`Form2`, `Form3`) y lógica de interfaz.

##  Requisitos
- Visual Studio 2022 o superior.
- SQL Server (ejemplo: `SQLEXPRESS`).
- .NET 5/6/7 (según configuración del proyecto).
- Cadena de conexión configurada en `Form2` o `appsettings.json`:

