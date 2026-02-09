# Consulta de Datos Personales - WinForms

Aplicación WinForms que permite consultar datos personales mediante CI, implementando principios SOLID y SQLite.

## Arquitectura SOLID

- **S**ingle Responsibility: Cada clase tiene una única responsabilidad
- **O**pen/Closed: Extensible mediante interfaces
- **L**iskov Substitution: Las implementaciones son intercambiables
- **I**nterface Segregation: Interfaces específicas y cohesivas
- **D**ependency Inversion: Dependencias mediante abstracciones (interfaces)

## Estructura del Proyecto

```
ConsultaDatos/
├── Models/              # Entidades de dominio
├── Interfaces/          # Contratos (abstracciones)
├── Data/               # Conexión a base de datos
├── Repositories/       # Acceso a datos
├── Services/           # Lógica de negocio
└── Forms/              # Interfaz de usuario
```

## Datos de Prueba

La aplicación incluye 3 registros de ejemplo:
- CI: 12345678 - Juan Pérez
- CI: 87654321 - María González
- CI: 11223344 - Carlos Rodríguez

## Ejecución

```bash
dotnet restore
dotnet build
dotnet run --project ConsultaDatos
```
# proyectoWinForms
