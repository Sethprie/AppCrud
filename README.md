# AppCrud

Proyecto de practica ASP.NET Core MVC CRUD basado en el tutorial de YouTube: https://www.youtube.com/watch?v=US6gd1yo9f8

## Tecnologias

- .NET 10.0
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server

## Instalacion

1. Restaurar dependencias:
```bash
dotnet restore
```

2. Configurar la cadena de conexion en `appsettings.json`

3. Aplicar migraciones:
```bash
dotnet ef database update
```

4. Ejecutar el proyecto:
```bash
dotnet run
```

## Notas

Este proyecto es una practica educativa. Se ira expandiendo con buenas practicas y patrones de diseño conforme se avance en el aprendizaje.
