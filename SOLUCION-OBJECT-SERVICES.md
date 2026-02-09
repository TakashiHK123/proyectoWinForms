# Solución: Error "object no contiene Services"

## 🔍 Problema

Visual Studio muestra el error:
```
"object" no contiene una definición para "Services"
```

Esto ocurre porque Visual Studio no está reconociendo correctamente el tipo `WebApplicationBuilder`.

## ✅ Solución Aplicada

He cambiado de tipos implícitos (`var`) a tipos explícitos en `Program.cs`:

**Antes:**
```csharp
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
```

**Ahora:**
```csharp
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
WebApplication app = builder.Build();
```

## 🔧 Pasos para Resolver

### Opción 1: Cerrar y Reabrir Visual Studio (MÁS EFECTIVO)

1. **Guarda todos los archivos** (Ctrl + Shift + S)
2. **Cierra Visual Studio completamente**
3. **Elimina carpetas de compilación:**
   - Elimina `ConsultaDatos.API/bin/`
   - Elimina `ConsultaDatos.API/obj/`
   - Elimina `ConsultaDatos/bin/`
   - Elimina `ConsultaDatos/obj/`
4. **Abre Visual Studio nuevamente**
5. **Abre** `ConsultaDatos.sln`
6. **Espera** a que Visual Studio restaure los paquetes (verás en la barra de estado)
7. **Build → Rebuild Solution**

### Opción 2: Limpiar desde Visual Studio

1. **Build → Clean Solution**
2. **Tools → NuGet Package Manager → Package Manager Console**
3. Ejecuta:
   ```powershell
   dotnet restore
   ```
4. **Build → Rebuild Solution**

### Opción 3: Desde Terminal (Más Rápido)

Abre PowerShell o CMD en la carpeta del proyecto:

```bash
# Limpiar
dotnet clean ConsultaDatos.sln

# Eliminar carpetas bin y obj
Remove-Item -Recurse -Force ConsultaDatos/bin, ConsultaDatos/obj -ErrorAction SilentlyContinue
Remove-Item -Recurse -Force ConsultaDatos.API/bin, ConsultaDatos.API/obj -ErrorAction SilentlyContinue

# Restaurar paquetes
dotnet restore ConsultaDatos.sln

# Compilar
dotnet build ConsultaDatos.sln
```

En CMD (Windows):
```cmd
dotnet clean ConsultaDatos.sln
rmdir /s /q ConsultaDatos\bin
rmdir /s /q ConsultaDatos\obj
rmdir /s /q ConsultaDatos.API\bin
rmdir /s /q ConsultaDatos.API\obj
dotnet restore ConsultaDatos.sln
dotnet build ConsultaDatos.sln
```

## 🎯 Verificar que Funciona

Después de compilar, deberías ver:

```
Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:XX.XX
```

## 🚀 Ejecutar

### Desde Visual Studio:

1. Presiona **F5**
2. Deberías ver:
   - Consola del API en http://localhost:5000
   - Ventana de WinForms

### Desde Terminal:

**Terminal 1 - API:**
```bash
cd ConsultaDatos.API
dotnet run
```

Deberías ver:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

**Terminal 2 - WinForms:**
```bash
cd ConsultaDatos
dotnet run
```

## ⚠️ Si Aún No Funciona

### Verificar .NET SDK

```bash
dotnet --version
```

Debes tener .NET 8.0 o superior. Si no:
1. Descarga desde: https://dotnet.microsoft.com/download/dotnet/8.0
2. Instala el **SDK** (no solo Runtime)
3. Reinicia Visual Studio

### Verificar que el proyecto es Web

En `ConsultaDatos.API/ConsultaDatos.API.csproj` debe decir:
```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
```

NO debe decir `Microsoft.NET.Sdk` (sin el `.Web`)

### Reinstalar Paquetes NuGet

En Visual Studio:
1. **Tools → NuGet Package Manager → Manage NuGet Packages for Solution**
2. Click en **Restore** (arriba a la derecha)
3. Espera a que termine
4. **Build → Rebuild Solution**

## 🔍 Diagnóstico Adicional

Si el error persiste, verifica en **Error List** (View → Error List):

1. Click en el error
2. Mira la **línea exacta** donde ocurre
3. Verifica que esa línea tenga el tipo correcto

Por ejemplo, si el error está en:
```csharp
builder.Services.AddControllers();
```

Asegúrate de que arriba diga:
```csharp
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
```

Y NO:
```csharp
var builder = WebApplication.CreateBuilder(args);
```

## ✅ Checklist de Verificación

- [ ] `Program.cs` usa tipos explícitos (`WebApplicationBuilder`, `WebApplication`)
- [ ] Todos los `using` están presentes
- [ ] `.csproj` dice `Sdk="Microsoft.NET.Sdk.Web"`
- [ ] .NET 8 SDK instalado
- [ ] Carpetas `bin/` y `obj/` eliminadas
- [ ] Paquetes NuGet restaurados
- [ ] Visual Studio cerrado y reabierto
- [ ] Proyecto compila sin errores

## 🎉 Resultado Esperado

Después de seguir estos pasos, el proyecto debería compilar correctamente y podrás ejecutarlo sin problemas.

Si después de todo esto aún tienes el error, puede ser un problema de caché de Visual Studio. En ese caso:

1. Cierra Visual Studio
2. Elimina la carpeta `.vs` (está oculta en la carpeta del proyecto)
3. Abre Visual Studio nuevamente
4. Abre la solución
5. Rebuild Solution
