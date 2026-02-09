# Compilar el Proyecto en Visual Studio

## ✅ Todos los `using` han sido agregados

He agregado todas las directivas `using` necesarias en todos los archivos del proyecto.

## 🔧 Pasos para Compilar

### 1. Limpiar la Solución
En Visual Studio:
```
Build → Clean Solution
```

### 2. Cerrar y Reabrir Visual Studio (Recomendado)
A veces Visual Studio necesita reiniciarse para reconocer los cambios.

### 3. Restaurar Paquetes NuGet
```
Click derecho en Solution 'ConsultaDatos' → Restore NuGet Packages
```

### 4. Reconstruir la Solución
```
Build → Rebuild Solution
```
O presiona: **Ctrl + Shift + B**

## 📋 Verificar Compilación

En la ventana **Output** deberías ver:
```
========== Rebuild All: 2 succeeded, 0 failed, 0 skipped ==========
```

En la ventana **Error List** deberías ver:
```
0 Errors, 0 Warnings (o solo warnings menores)
```

## 🚀 Ejecutar el Proyecto

### Configurar Multiple Startup Projects

1. Click derecho en **Solution 'ConsultaDatos'**
2. **Set Startup Projects...**
3. Selecciona **Multiple startup projects**
4. Configura:
   ```
   ConsultaDatos.API    → Start
   ConsultaDatos        → Start
   ```
5. **MUY IMPORTANTE:** Arrastra `ConsultaDatos.API` para que esté PRIMERO en la lista
6. Click **OK**

### Ejecutar

Presiona **F5** o click en el botón verde **Start**

Deberías ver:
1. **Consola del API** corriendo en http://localhost:5000
2. **Ventana de WinForms** con el formulario de consulta

## 🎯 Probar la Aplicación

### En WinForms:

1. **Buscar Persona:**
   - Ingresa CI: `12345678`
   - Click en **Buscar**
   - Deberías ver: Juan Pérez

2. **Crear Persona (API):**
   - Click en **Crear Persona (API)**
   - Llena el formulario
   - Click en **Guardar**

3. **Transferencia (API):**
   - Click en **Transferencia (API)**
   - Llena los datos
   - Click en **Transferir**

## ⚠️ Si Aún Hay Errores

### Error: "Task no se encuentra"

**Solución:** Verifica que estos archivos tengan:
```csharp
using System.Threading.Tasks;
```

Archivos que lo necesitan:
- `IPersonaApiClient.cs`
- `ITransferenciaApiClient.cs`
- `PersonaApiClient.cs`
- `TransferenciaApiClient.cs`

### Error: "IEnumerable no se encuentra"

**Solución:** Verifica que tengan:
```csharp
using System.Collections.Generic;
```

### Error: "Form no se encuentra"

**Solución:** Verifica que los archivos de Forms tengan:
```csharp
using System.Windows.Forms;
using System.Drawing;
```

### Error: "DateTime no se encuentra"

**Solución:** Verifica que `Transferencia.cs` tenga:
```csharp
using System;
```

## 🔍 Verificar Archivos Clave

### ConsultaDatos/Interfaces/IPersonaApiClient.cs
```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultaDatos.Models;

namespace ConsultaDatos.Interfaces
{
    public interface IPersonaApiClient
    {
        Task<Persona?> ConsultarPorCIAsync(string ci);
        Task<Persona> CrearPersonaAsync(PersonaDto personaDto);
        Task<IEnumerable<Persona>> ObtenerTodasAsync();
    }
}
```

### ConsultaDatos/HttpClients/PersonaApiClient.cs
```csharp
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using ConsultaDatos.Interfaces;
using ConsultaDatos.Models;

namespace ConsultaDatos.HttpClients
{
    public class PersonaApiClient : IPersonaApiClient
    {
        // ... implementación
    }
}
```

### ConsultaDatos/Forms/MainForm.cs
```csharp
using ConsultaDatos.Interfaces;
using ConsultaDatos.Models;
using System;
using System.Windows.Forms;

namespace ConsultaDatos.Forms
{
    public partial class MainForm : Form
    {
        // ... implementación
    }
}
```

## ✅ Checklist Final

- [ ] Todos los archivos tienen los `using` necesarios
- [ ] Paquetes NuGet restaurados
- [ ] Solución limpiada y reconstruida
- [ ] 0 errores en Error List
- [ ] Multiple Startup Projects configurado
- [ ] API configurado para iniciar primero
- [ ] Proyecto compila exitosamente

## 🎉 Éxito

Si todo está correcto, al presionar F5 verás:

1. **Terminal del API:**
   ```
   info: Microsoft.Hosting.Lifetime[14]
         Now listening on: http://localhost:5000
   ```

2. **Ventana de WinForms:**
   - Formulario de consulta visible
   - Botones funcionando
   - Puede buscar personas por CI

¡El proyecto está listo para usar!
