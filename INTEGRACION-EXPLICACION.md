# Integración del API con Diferentes Clientes

## 🔄 Cómo funciona la comunicación

### WinForms → API

```
[WinForms Client]
    ↓ HTTP Request (JSON)
    ↓ POST /api/personas
    ↓ { "ci": "12345678", "nombre": "Juan", ... }
    ↓
[API REST]
    ↓ Procesa con Services/Repositories
    ↓ Guarda en SQLite
    ↓
[API REST]
    ↑ HTTP Response (JSON)
    ↑ Status: 201 Created
    ↑ { "id": 1, "ci": "12345678", "nombre": "Juan", ... }
    ↑
[WinForms Client]
```

### Flujo en código WinForms:

```csharp
// 1. Cliente crea DTO
var personaDto = new PersonaDto { CI = "12345678", Nombre = "Juan" };

// 2. HttpClient envía POST
var response = await _httpClient.PostAsJsonAsync("/api/personas", personaDto);

// 3. API procesa y responde
// 4. Cliente recibe respuesta
var persona = await response.Content.ReadFromJsonAsync<Persona>();
```

## 🔌 El API puede integrarse con CUALQUIER cliente

### 1. Aplicación Web (React, Angular, Vue)

```javascript
// JavaScript/TypeScript
async function crearPersona() {
  const response = await fetch('http://localhost:5000/api/personas', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      ci: '12345678',
      nombre: 'Juan',
      apellido: 'Pérez',
      email: 'juan@email.com'
    })
  });
  
  const persona = await response.json();
  console.log('Persona creada:', persona);
}
```

### 2. Aplicación Móvil (Xamarin, MAUI, Flutter)

```csharp
// C# (Xamarin/MAUI)
public class PersonaApiService
{
    private readonly HttpClient _httpClient;
    
    public PersonaApiService()
    {
        _httpClient = new HttpClient { 
            BaseAddress = new Uri("http://api.miempresa.com") 
        };
    }
    
    public async Task<Persona> CrearPersonaAsync(PersonaDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/personas", dto);
        return await response.Content.ReadFromJsonAsync<Persona>();
    }
}
```

### 3. Otro Backend (Python, Node.js, Java)

```python
# Python
import requests

def crear_persona():
    url = "http://localhost:5000/api/personas"
    data = {
        "ci": "12345678",
        "nombre": "Juan",
        "apellido": "Pérez",
        "email": "juan@email.com"
    }
    
    response = requests.post(url, json=data)
    persona = response.json()
    print(f"Persona creada: {persona}")
```

```javascript
// Node.js
const axios = require('axios');

async function crearPersona() {
  const response = await axios.post('http://localhost:5000/api/personas', {
    ci: '12345678',
    nombre: 'Juan',
    apellido: 'Pérez',
    email: 'juan@email.com'
  });
  
  console.log('Persona creada:', response.data);
}
```

### 4. Herramientas de Testing (Postman, curl)

```bash
# curl
curl -X POST http://localhost:5000/api/personas \
  -H "Content-Type: application/json" \
  -d '{
    "ci": "12345678",
    "nombre": "Juan",
    "apellido": "Pérez",
    "email": "juan@email.com"
  }'
```

### 5. Excel/Power BI (Power Query)

```powerquery
// Power Query (Excel/Power BI)
let
    url = "http://localhost:5000/api/personas",
    Source = Json.Document(Web.Contents(url)),
    ToTable = Table.FromList(Source, Splitter.SplitByNothing())
in
    ToTable
```

## 🏗️ Ventajas de esta Arquitectura

### 1. **Separación de Responsabilidades**
- API: Lógica de negocio y datos
- Cliente: Presentación e interacción

### 2. **Múltiples Clientes**
```
                    ┌─────────────┐
                    │  WinForms   │
                    └──────┬──────┘
                           │
        ┌──────────────────┼──────────────────┐
        │                  │                  │
   ┌────▼────┐       ┌─────▼─────┐     ┌─────▼─────┐
   │   Web   │       │   Mobile  │     │  Otro API │
   │  React  │       │   MAUI    │     │  Node.js  │
   └────┬────┘       └─────┬─────┘     └─────┬─────┘
        │                  │                  │
        └──────────────────┼──────────────────┘
                           │
                    ┌──────▼──────┐
                    │  API REST   │
                    │  (Puerto    │
                    │   5000)     │
                    └──────┬──────┘
                           │
                    ┌──────▼──────┐
                    │   SQLite    │
                    └─────────────┘
```

### 3. **Escalabilidad**
- Puedes agregar autenticación (JWT)
- Puedes agregar rate limiting
- Puedes deployar en la nube (Azure, AWS)
- Puedes agregar caché (Redis)

### 4. **Testeable**
```csharp
// Test unitario del API
[Fact]
public async Task CrearPersona_DebeRetornarPersonaCreada()
{
    // Arrange
    var client = _factory.CreateClient();
    var personaDto = new PersonaDto { CI = "12345678", Nombre = "Juan" };
    
    // Act
    var response = await client.PostAsJsonAsync("/api/personas", personaDto);
    
    // Assert
    response.StatusCode.Should().Be(HttpStatusCode.Created);
}
```

## 🔐 Mejoras Comunes para Producción

### 1. Autenticación JWT
```csharp
// API
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => { ... });

// Cliente
_httpClient.DefaultRequestHeaders.Authorization = 
    new AuthenticationHeaderValue("Bearer", token);
```

### 2. CORS para Web
```csharp
// API - Program.cs
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWeb", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

app.UseCors("AllowWeb");
```

### 3. Versionado de API
```csharp
[ApiController]
[Route("api/v1/[controller]")]
public class PersonasController : ControllerBase { }

[ApiController]
[Route("api/v2/[controller]")]
public class PersonasV2Controller : ControllerBase { }
```

## 📡 Comunicación en Detalle

### Request HTTP (WinForms → API)
```http
POST /api/personas HTTP/1.1
Host: localhost:5000
Content-Type: application/json
Content-Length: 123

{
  "ci": "12345678",
  "nombre": "Juan",
  "apellido": "Pérez",
  "email": "juan@email.com",
  "telefono": "099123456",
  "direccion": "Av. Principal 123"
}
```

### Response HTTP (API → WinForms)
```http
HTTP/1.1 201 Created
Content-Type: application/json
Location: /api/personas/12345678

{
  "id": 1,
  "ci": "12345678",
  "nombre": "Juan",
  "apellido": "Pérez",
  "email": "juan@email.com",
  "telefono": "099123456",
  "direccion": "Av. Principal 123"
}
```

## 🎯 Resumen

El API es **agnóstico del cliente**:
- No sabe si lo llama WinForms, Web, Mobile, etc.
- Solo recibe HTTP y responde JSON
- Cualquier tecnología que hable HTTP puede usarlo
- Es el patrón estándar de la industria (REST)

Esta es la arquitectura moderna de aplicaciones empresariales.
