# Solución de Errores de Compilación

## ✅ Problema Resuelto

Los errores de "Form", "EventArgs", etc. no encontrados se debían a que faltaban las directivas `using` en los archivos.

## 🔧 Cambios Realizados

He agregado los `using` necesarios en todos los archivos:

### Archivos de Formularios
```csharp
using System;
using System.Drawing;
using System.Windows.Forms;
```

### Archivos de HttpClients
```csharp
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
```

## 🚀 Pasos para Compilar en Visual Studio

### 1. Limpiar la Solución
```
Build → Clean Solution
```

### 2. Restaurar Paquetes NuGet
```
Tools → NuGet Package Manager → Package Manager Console
```
Ejecuta:
```powershell
Update-Package -reinstall
```

O simplemente:
```
Click derecho en Solution → Restore NuGet Packages
```

### 3. Reconstruir la Solución
```
Build → Rebuild Solution
```
O presiona: **Ctrl + Shift + B**

### 4. Verificar que no hay errores
En la ventana **Error List** (View → Error List) deberías ver:
```
0 Errors, 0 Warnings
```

## ⚠️ Si Aún Hay Errores

### Verificar .NET SDK

En la terminal de Visual Studio (View → Terminal):
```bash
dotnet --version
```

Deberías ver: `8.0.x` o superior

Si no tienes .NET 8:
1. Descarga desde: https://dotnet.microsoft.com/download/dotnet/8.0
2. Instala el SDK (no solo el Runtime)
3. Reinicia Visual Studio

### Verificar Workloads de Visual Studio

1. Abre **Visual Studio Installer**
2. Click en **Modify** en tu instalación
3. Asegúrate de tener marcado:
   - ✅ **.NET desktop development**
   - ✅ **ASP.NET and web development**
4. Click **Modify** para instalar

### Limpiar Caché de Visual Studio

Si los errores persisten:

1. Cierra Visual Studio
2. Elimina estas carpetas:
   ```
   ConsultaDatos/bin/
   ConsultaDatos/obj/
   ConsultaDatos.API/bin/
   ConsultaDatos.API/obj/
   ```
3. Abre Visual Studio nuevamente
4. Rebuild Solution

## 📋 Checklist de Verificación

- [ ] .NET 8 SDK instalado
- [ ] Visual Studio con workloads correctos
- [ ] Paquetes NuGet restaurados
- [ ] Solución limpiada y reconstruida
- [ ] 0 errores en Error List

## 🎯 Ejecutar el Proyecto

Una vez compilado sin errores:

### Configurar Multiple Startup Projects

1. Click derecho en **Solution 'ConsultaDatos'**
2. **Properties** o **Configure Startup Projects**
3. Selecciona **Multiple startup projects**
4. Configura:
   ```
   ConsultaDatos.API    → Start
   ConsultaDatos        → Start
   ```
5. Asegúrate que `ConsultaDatos.API` esté PRIMERO
6. Click **OK**

### Ejecutar

Presiona **F5** o click en el botón **Start**

Deberías ver:
1. Consola del API corriendo en http://localhost:5000
2. Ventana de WinForms

## 🐛 Errores Comunes y Soluciones

### Error: "Could not load file or assembly 'System.Data.SQLite'"

**Solución:**
```
Tools → NuGet Package Manager → Manage NuGet Packages for Solution
```
Busca: `System.Data.SQLite.Core`
Instala versión: `1.0.118`

### Error: "The type or namespace name 'ApplicationConfiguration' could not be found"

**Solución:**
Agrega en `Program.cs`:
```csharp
using System.Windows.Forms;
```

### Error: "Port 5000 is already in use"

**Solución:**
Cambia el puerto en `ConsultaDatos.API/Properties/launchSettings.json`:
```json
"applicationUrl": "http://localhost:5001"
```

Y actualiza en `ConsultaDatos/Program.cs`:
```csharp
string apiBaseUrl = "http://localhost:5001";
```

## ✅ Compilación Exitosa

Cuando todo esté correcto, verás en Output:
```
========== Build: 2 succeeded, 0 failed, 0 up-to-date, 0 skipped ==========
```

Y podrás ejecutar ambos proyectos sin problemas.
