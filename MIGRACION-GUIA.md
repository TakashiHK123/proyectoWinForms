# Guía de Migración: De Local a API

## 🎯 Objetivo

Eliminar la duplicación y usar SOLO el API para todas las operaciones.

## ✅ Cambios Realizados

### 1. MainForm.cs - Búsqueda ahora usa API

**Antes:**
```csharp
private readonly IPersonaService _personaService;  // ❌ Local

private void btnBuscar_Click(object sender, EventArgs e)
{
    var persona = _personaService.ConsultarPorCI(ci);  // ❌ Síncrono, local
}
```

**Ahora:**
```csharp
private readonly IPersonaApiClient _personaApiClient;  // ✅ API

private async void btnBuscar_Click(object sender, EventArgs e)
{
    var persona = await _personaApiClient.ConsultarPorCIAsync(ci);  // ✅ Asíncrono, API
}
```

### 2. Program.cs - Sin dependencias locales

**Antes:**
```csharp
// ❌ Base de datos local
IDatabaseConnection databaseConnection = new SQLiteConnection();
IPersonaRepository personaRepository = new PersonaRepository(databaseConnection);
IPersonaService personaService = new PersonaService(personaRepository);

// ✅ Clientes HTTP
IPersonaApiClient personaApiClient = new PersonaApiClient(apiBaseUrl);
```

**Ahora:**
```csharp
// ✅ SOLO clientes HTTP
IPersonaApiClient personaApiClient = new PersonaApiClient(apiBaseUrl);
ITransferenciaApiClient transferenciaApiClient = new TransferenciaApiClient(apiBaseUrl);
```

### 3. MainForm.Designer.cs - Etiqueta actualizada

```csharp
this.grpBusqueda.Text = "Búsqueda (API)";  // ✅ Indica que usa API
```

## 🗑️ Archivos que puedes eliminar (Opcional)

Si quieres limpiar completamente el proyecto WinForms:

```bash
# Estos archivos ya NO se usan
ConsultaDatos/Data/SQLiteConnection.cs
ConsultaDatos/Repositories/PersonaRepository.cs
ConsultaDatos/Services/PersonaService.cs
ConsultaDatos/Interfaces/IPersonaRepository.cs
ConsultaDatos/Interfaces/IPersonaService.cs
ConsultaDatos/Interfaces/IDatabaseConnection.cs
```

**Nota:** Los dejé por si quieres mantenerlos como referencia, pero ya no se usan.

## 🔄 Flujo Actual

```
1. Usuario ingresa CI en WinForms
2. WinForms llama a PersonaApiClient.ConsultarPorCIAsync(ci)
3. PersonaApiClient hace HTTP GET a http://localhost:5000/api/personas/{ci}
4. API procesa la petición
5. API consulta SQLite
6. API responde con JSON
7. PersonaApiClient deserializa JSON a objeto Persona
8. WinForms muestra los datos
```

## ⚠️ Requisitos

**El API DEBE estar corriendo:**

```bash
# Terminal 1 - Iniciar API
cd ConsultaDatos.API
dotnet run

# Esperar a ver: "Now listening on: http://localhost:5000"

# Terminal 2 - Iniciar WinForms
cd ConsultaDatos
dotnet run
```

## 🐛 Manejo de Errores

Si el API no está corriendo, verás:

```
Error al buscar: Error al conectar con el API
```

**Solución:** Asegúrate de que el API esté corriendo en http://localhost:5000

## 🎨 Mejoras de UX

Agregué feedback visual:

```csharp
btnBuscar.Enabled = false;
btnBuscar.Text = "Buscando...";  // Usuario ve que está procesando

// ... llamada al API ...

btnBuscar.Enabled = true;
btnBuscar.Text = "Buscar";  // Vuelve al estado normal
```

## 📊 Ventajas de esta Arquitectura

### 1. Consistencia de Datos
```
Antes: WinForms DB ≠ API DB  ❌
Ahora: Solo API DB           ✅
```

### 2. Mantenimiento
```
Antes: Cambio de negocio → Modificar WinForms Y API  ❌
Ahora: Cambio de negocio → Modificar solo API       ✅
```

### 3. Escalabilidad
```
Antes: Cada cliente necesita su propia DB  ❌
Ahora: Todos los clientes usan el mismo API ✅
```

## 🔐 Próximos Pasos (Opcional)

### 1. Agregar Autenticación
```csharp
// En PersonaApiClient
_httpClient.DefaultRequestHeaders.Authorization = 
    new AuthenticationHeaderValue("Bearer", token);
```

### 2. Configuración de URL
```csharp
// En appsettings.json
{
  "ApiSettings": {
    "BaseUrl": "http://localhost:5000"
  }
}
```

### 3. Caché Local (Opcional)
Si necesitas trabajar offline:
```csharp
// Guardar en caché local las últimas consultas
// Pero la fuente de verdad sigue siendo el API
```

## ✅ Verificación

Para confirmar que todo funciona:

1. ✅ Inicia el API
2. ✅ Inicia WinForms
3. ✅ Busca CI: 12345678
4. ✅ Deberías ver: Juan Pérez
5. ✅ Crea una nueva persona
6. ✅ Realiza una transferencia

Si todo funciona, la migración fue exitosa.
