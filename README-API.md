# Integración WinForms con API REST

## Arquitectura

El proyecto ahora incluye dos componentes:

### 1. ConsultaDatos.API (Web API)
API REST con endpoints para gestionar personas y transferencias.

**Endpoints:**

```
GET    /api/personas/{ci}           - Consultar persona por CI
POST   /api/personas                - Crear nueva persona
PUT    /api/personas/{ci}           - Actualizar persona
GET    /api/personas                - Listar todas las personas

POST   /api/transferencias          - Realizar transferencia
GET    /api/transferencias/{id}     - Consultar transferencia por ID
GET    /api/transferencias/persona/{ci} - Listar transferencias de una persona
```

### 2. ConsultaDatos (WinForms)
Cliente de escritorio que consume el API mediante HttpClient.

**Funcionalidades:**
- Consulta local de personas (SQLite local)
- Crear personas vía API
- Realizar transferencias vía API

## Principios SOLID Aplicados

**Single Responsibility**: Cada clase tiene una responsabilidad única
- Controllers: Manejan requests HTTP
- Services: Lógica de negocio
- Repositories: Acceso a datos
- HttpClients: Comunicación con API

**Open/Closed**: Extensible mediante interfaces

**Liskov Substitution**: Implementaciones intercambiables

**Interface Segregation**: 
- `IPersonaApiClient` - Operaciones de personas
- `ITransferenciaApiClient` - Operaciones de transferencias

**Dependency Inversion**: Todo depende de abstracciones

## Ejecución

### 1. Iniciar el API
```bash
cd ConsultaDatos.API
dotnet run
```
El API estará disponible en: http://localhost:5000
Swagger UI: http://localhost:5000/swagger

### 2. Iniciar WinForms
```bash
cd ConsultaDatos
dotnet run
```

## Ejemplos de Uso

### Crear Persona (API)
```json
POST /api/personas
{
  "ci": "99887766",
  "nombre": "Pedro",
  "apellido": "Martínez",
  "email": "pedro@email.com",
  "telefono": "099999999",
  "direccion": "Calle Nueva 100"
}
```

### Realizar Transferencia (API)
```json
POST /api/transferencias
{
  "ciOrigen": "12345678",
  "ciDestino": "87654321",
  "monto": 1500.50,
  "concepto": "Pago de servicios"
}
```

## Ventajas de esta Arquitectura

1. **Separación de responsabilidades**: WinForms y API son independientes
2. **Escalabilidad**: El API puede ser consumido por múltiples clientes
3. **Testeable**: Cada componente puede ser testeado independientemente
4. **Mantenible**: Cambios en el API no afectan la lógica de WinForms
5. **Reutilizable**: El API puede ser usado por web, mobile, etc.
