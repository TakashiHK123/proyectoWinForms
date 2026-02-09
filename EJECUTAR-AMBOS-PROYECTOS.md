# 🚀 Ejecutar Ambos Proyectos Simultáneamente

## ✅ Opción 1: Multiple Startup Projects (RECOMENDADO)

Con esta configuración, Visual Studio ejecutará automáticamente el API y WinForms con un solo **F5**.

### Pasos:

1. **Click derecho** en la **Solution 'ConsultaDatos'** (arriba de todo en Solution Explorer)

2. Selecciona **Properties** o **Set Startup Projects...**

3. En la ventana que se abre, selecciona **Multiple startup projects**

4. Configura los proyectos:
   ```
   ConsultaDatos.API    → Action: Start
   ConsultaDatos        → Action: Start
   ```

5. **MUY IMPORTANTE:** Usa las flechas ↑↓ para ordenar:
   ```
   1. ConsultaDatos.API    (PRIMERO)
   2. ConsultaDatos        (SEGUNDO)
   ```
   
   El API debe estar PRIMERO para que inicie antes que WinForms.

6. Click **OK** o **Apply**

7. Ahora presiona **F5** o click en el botón verde **Start**

### ✅ Resultado:

Verás:
- **Consola del API** corriendo en http://localhost:5000
- **Ventana de WinForms** lista para usar
- (Opcional) **Navegador** con Swagger UI

## 🎯 Opción 2: Ejecutar Manualmente (Alternativa)

Si prefieres control manual:

### Paso 1: Iniciar el API

1. Click derecho en **ConsultaDatos.API**
2. **Debug → Start New Instance**
3. Verás la consola del API
4. Espera a ver: `Now listening on: http://localhost:5000`

### Paso 2: Iniciar WinForms

1. Click derecho en **ConsultaDatos**
2. **Debug → Start New Instance**
3. Verás la ventana de WinForms

## 🔧 Opción 3: Desde Terminal (2 Terminales)

### Terminal 1 - API:
```bash
cd ConsultaDatos.API
dotnet run
```

Espera a ver:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

### Terminal 2 - WinForms:
```bash
cd ConsultaDatos
dotnet run
```

## 📊 Verificar que Funciona

### 1. API está corriendo:
- Abre navegador: http://localhost:5000/swagger
- Deberías ver la documentación del API

### 2. WinForms está conectado:
- En WinForms, ingresa CI: `12345678`
- Click **Buscar**
- Deberías ver: Juan Pérez

Si ves los datos, significa que WinForms está comunicándose correctamente con el API.

## ⚠️ Problemas Comunes

### Problema 1: "Error al conectar con el API"

**Causa:** El API no está corriendo.

**Solución:**
1. Verifica que la consola del API esté abierta
2. Verifica que diga: `Now listening on: http://localhost:5000`
3. Si no está corriendo, inícialo primero

### Problema 2: "Puerto 5000 ya está en uso"

**Causa:** Otro proceso está usando el puerto 5000.

**Solución Rápida:**
1. Detén todos los procesos (Ctrl + C en las consolas)
2. Cierra Visual Studio
3. Abre Visual Studio nuevamente
4. Ejecuta de nuevo

**Solución Alternativa - Cambiar Puerto:**

En `ConsultaDatos.API/Properties/launchSettings.json`:
```json
{
  "profiles": {
    "http": {
      "applicationUrl": "http://localhost:5001"
    }
  }
}
```

Y en `ConsultaDatos/Program.cs`:
```csharp
string apiBaseUrl = "http://localhost:5001";
```

### Problema 3: WinForms inicia antes que el API

**Causa:** El orden de inicio no está configurado correctamente.

**Solución:**
1. Ve a **Solution Properties → Multiple Startup Projects**
2. Asegúrate de que `ConsultaDatos.API` esté PRIMERO
3. Usa las flechas para reordenar si es necesario

## 🎨 Configuración Visual Studio (Opcional)

### Desactivar el navegador automático:

Si no quieres que se abra Swagger automáticamente:

1. Click derecho en **ConsultaDatos.API**
2. **Properties**
3. **Debug → General**
4. Desmarca **Launch browser**

### Cambiar el proyecto de inicio predeterminado:

Si solo quieres ejecutar uno:

1. Click derecho en el proyecto (API o WinForms)
2. **Set as Startup Project**
3. Ahora F5 solo ejecutará ese proyecto

## 📋 Checklist de Ejecución

Antes de ejecutar, verifica:

- [ ] Proyecto compila sin errores (0 Errors)
- [ ] Multiple Startup Projects configurado
- [ ] ConsultaDatos.API está PRIMERO en la lista
- [ ] Puerto 5000 está libre
- [ ] .NET 8 SDK instalado

## 🎯 Flujo de Trabajo Recomendado

### Desarrollo Normal:
1. Abre Visual Studio
2. Abre `ConsultaDatos.sln`
3. Presiona **F5**
4. Ambos proyectos inician automáticamente
5. Trabaja normalmente
6. Para detener: **Shift + F5** o cierra las ventanas

### Debugging:
1. Pon breakpoints en ambos proyectos
2. Presiona **F5**
3. Visual Studio debuggeará ambos simultáneamente
4. Puedes ver el flujo: WinForms → API → Base de datos

### Testing:
1. Inicia ambos proyectos
2. Prueba en WinForms
3. Verifica en Swagger (http://localhost:5000/swagger)
4. Verifica en la base de datos (personas_api.db)

## 🔄 Reiniciar Proyectos

Si necesitas reiniciar:

1. **Detener todo:** Shift + F5
2. **Esperar** a que ambos procesos terminen
3. **Iniciar de nuevo:** F5

## 💡 Tip Pro

Crea un **perfil de lanzamiento personalizado**:

1. **Debug → ConsultaDatos.API Debug Properties**
2. Crea un nuevo perfil
3. Configura variables de entorno, puertos, etc.
4. Guarda el perfil

Ahora puedes cambiar entre perfiles fácilmente.

## ✅ Resumen

**Configuración recomendada:**
- ✅ Multiple Startup Projects
- ✅ API primero, WinForms segundo
- ✅ Un solo F5 para ejecutar todo
- ✅ Debugging simultáneo habilitado

**Resultado:**
- 🚀 Inicio rápido con un solo click
- 🐛 Debugging de ambos proyectos
- 🔄 Fácil de reiniciar
- 💻 Flujo de trabajo eficiente

¡Listo para desarrollar! 🎉
