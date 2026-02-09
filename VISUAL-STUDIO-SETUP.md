# Abrir Proyecto en Visual Studio

## ✅ Sí, Visual Studio levantará todo el proyecto completo

El proyecto está configurado correctamente con:
- ✅ Archivo `.sln` (solución)
- ✅ Archivos `.csproj` (proyectos)
- ✅ Estructura estándar de .NET

## 🚀 Cómo Abrir en Visual Studio

### Opción 1: Abrir el archivo .sln (RECOMENDADO)

1. Abre Visual Studio 2022/2025
2. File → Open → Project/Solution
3. Navega a la carpeta del proyecto
4. Selecciona `ConsultaDatos.sln`
5. Click en "Open"

**O simplemente:**
- Doble click en `ConsultaDatos.sln` desde el explorador de Windows

### Opción 2: Abrir carpeta

1. File → Open → Folder
2. Selecciona la carpeta raíz del proyecto
3. Visual Studio detectará automáticamente los proyectos

## 📁 Estructura que verás en Visual Studio

```
Solution 'ConsultaDatos' (2 proyectos)
├── ConsultaDatos (WinForms)
│   ├── Dependencies
│   ├── Data/
│   ├── Forms/
│   │   ├── MainForm.cs
│   │   ├── MainForm.Designer.cs
│   │   ├── CrearPersonaForm.cs
│   │   ├── CrearPersonaForm.Designer.cs
│   │   ├── TransferenciaForm.cs
│   │   └── TransferenciaForm.Designer.cs
│   ├── HttpClients/
│   ├── Interfaces/
│   ├── Models/
│   ├── Repositories/
│   ├── Services/
│   ├── Program.cs
│   └── ConsultaDatos.csproj
│
└── ConsultaDatos.API (Web API)
    ├── Dependencies
    ├── Controllers/
    ├── Data/
    ├── Interfaces/
    ├── Models/
    ├── Repositories/
    ├── Services/
    ├── Program.cs
    ├── appsettings.json
    └── ConsultaDatos.API.csproj
```

## 🎯 Configurar Proyectos de Inicio

Para ejecutar ambos proyectos simultáneamente:

### Método 1: Configurar Multiple Startup Projects

1. Click derecho en la **Solution** (arriba de todo)
2. **Properties** (o **Configure Startup Projects**)
3. Selecciona **Multiple startup projects**
4. Configura:
   ```
   ConsultaDatos.API    → Start
   ConsultaDatos        → Start
   ```
5. **Importante:** Asegúrate que `ConsultaDatos.API` esté PRIMERO en la lista
6. Click **OK**

### Método 2: Ejecutar manualmente

1. Click derecho en `ConsultaDatos.API` → **Debug** → **Start New Instance**
2. Espera a que el API inicie (verás la consola)
3. Click derecho en `ConsultaDatos` → **Debug** → **Start New Instance**

## 🔧 Configuración del API en Visual Studio

### Ver Swagger UI

Cuando ejecutes el API, Visual Studio abrirá automáticamente:
```
https://localhost:5001/swagger
```

Si no abre, ve manualmente a:
```
http://localhost:5000/swagger
```

### Configurar Puerto (Opcional)

Si necesitas cambiar el puerto del API:

**En `ConsultaDatos.API/Properties/launchSettings.json`:**
```json
{
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "launchUrl": "swagger",
      "applicationUrl": "http://localhost:5000",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

## 🎨 Diseñador de Formularios

Visual Studio abrirá el diseñador visual para los formularios:

1. Doble click en `MainForm.cs` → Verás el código
2. Click derecho → **View Designer** → Verás el diseñador visual
3. Puedes arrastrar controles desde el Toolbox

## 🐛 Debugging

### Breakpoints

Puedes poner breakpoints en:
- **WinForms**: `MainForm.cs`, `CrearPersonaForm.cs`, etc.
- **API**: `PersonasController.cs`, `PersonaService.cs`, etc.

### Debug simultáneo

Si configuraste Multiple Startup Projects:
1. Pon breakpoints en ambos proyectos
2. Presiona **F5**
3. Visual Studio debuggeará ambos al mismo tiempo

## 📦 Restaurar Paquetes NuGet

Visual Studio restaurará automáticamente los paquetes al abrir, pero si no:

1. Click derecho en la **Solution**
2. **Restore NuGet Packages**

O desde Package Manager Console:
```powershell
Update-Package -reinstall
```

## ⚙️ Requisitos de Visual Studio

### Workloads necesarios:

1. **.NET desktop development** (para WinForms)
2. **ASP.NET and web development** (para API)

### Verificar instalación:

1. Visual Studio Installer
2. Modify
3. Asegúrate de tener marcados:
   - ✅ .NET desktop development
   - ✅ ASP.NET and web development

## 🔍 Explorar el Código

### Solution Explorer

- **Ctrl + Alt + L**: Abrir Solution Explorer
- **Ctrl + ;**: Buscar archivos
- **Ctrl + T**: Go to All

### Navegar código

- **F12**: Ir a definición
- **Ctrl + -**: Navegar hacia atrás
- **Ctrl + Shift + -**: Navegar hacia adelante

## 🧪 Ejecutar y Probar

### Ejecutar API solo:
1. Click derecho en `ConsultaDatos.API`
2. **Set as Startup Project**
3. Presiona **F5**

### Ejecutar WinForms solo:
1. Click derecho en `ConsultaDatos`
2. **Set as Startup Project**
3. Presiona **F5**

### Ejecutar ambos:
1. Configura Multiple Startup Projects (ver arriba)
2. Presiona **F5**

## 📊 Output y Consolas

Verás varias ventanas:

1. **Output**: Compilación y mensajes
2. **Error List**: Errores y warnings
3. **Console** (API): Logs del servidor
4. **WinForms**: La aplicación visual

## 🎯 Atajos Útiles

| Atajo | Acción |
|-------|--------|
| F5 | Iniciar con debugging |
| Ctrl + F5 | Iniciar sin debugging |
| Shift + F5 | Detener debugging |
| F9 | Toggle breakpoint |
| F10 | Step over |
| F11 | Step into |
| Ctrl + K, Ctrl + D | Formatear documento |
| Ctrl + . | Quick actions |

## ⚠️ Posibles Problemas

### 1. "No se puede iniciar el proyecto"

**Solución:**
- Asegúrate de tener .NET 8 SDK instalado
- Verifica en Terminal: `dotnet --version`

### 2. "Puerto 5000 ya está en uso"

**Solución:**
- Cambia el puerto en `launchSettings.json`
- O mata el proceso: `netstat -ano | findstr :5000`

### 3. "No se encuentra System.Data.SQLite"

**Solución:**
- Click derecho en proyecto → Manage NuGet Packages
- Busca "System.Data.SQLite.Core"
- Instala versión 1.0.118

### 4. Formularios no se ven en el diseñador

**Solución:**
- Rebuild Solution (Ctrl + Shift + B)
- Cierra y reabre Visual Studio
- Click derecho en formulario → Open With → Windows Forms Designer

## ✅ Verificación Final

Para confirmar que todo funciona:

1. ✅ Abre `ConsultaDatos.sln` en Visual Studio
2. ✅ Verás 2 proyectos en Solution Explorer
3. ✅ Build Solution (Ctrl + Shift + B) → Sin errores
4. ✅ Configura Multiple Startup Projects
5. ✅ Presiona F5
6. ✅ Deberías ver:
   - Consola del API corriendo
   - Ventana de WinForms
   - Swagger UI en el navegador (opcional)

## 🎓 Recursos

- [Visual Studio Docs](https://docs.microsoft.com/visualstudio)
- [WinForms Designer](https://docs.microsoft.com/dotnet/desktop/winforms/controls)
- [ASP.NET Core](https://docs.microsoft.com/aspnet/core)

---

**Nota:** Si tienes Visual Studio 2019, también funcionará, pero se recomienda 2022 o superior para .NET 8.
