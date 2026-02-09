# 🔴 Solucionar Breakpoints que no Aparecen

## ⚠️ Posibles Causas y Soluciones

### 1. El archivo no está compilado en modo Debug

**Solución:**
1. Ve a la barra superior de Visual Studio
2. Busca el dropdown que dice **"Release"** o **"Debug"**
3. Cámbialo a **"Debug"**
4. Recompila: **Build → Rebuild Solution**

### 2. Estás clickeando en el lugar equivocado

**Dónde hacer click:**
```
[Margen gris] | [Número] | [Código]
    AQUÍ      |    1     | using System;
    AQUÍ      |    2     | 
    AQUÍ      |    3     | public class AuthService
```

**Click en el margen gris** a la izquierda de los números de línea.

### 3. Los números de línea no están visibles

**Activar números de línea:**
1. **Tools → Options**
2. **Text Editor → All Languages → General**
3. Marca ✅ **Line numbers**
4. Click **OK**

### 4. El archivo es de solo lectura

**Verificar:**
- Mira la pestaña del archivo
- Si tiene un candado 🔒, es de solo lectura
- Click derecho en el archivo → **Properties**
- Desmarca **Read-only**

### 5. Usar el menú o atajo de teclado

**Método alternativo:**
1. Coloca el cursor en la línea donde quieres el breakpoint
2. Presiona **F9**
3. O ve a: **Debug → Toggle Breakpoint**

### 6. Verificar que el debugging está habilitado

**Verificar configuración:**
1. **Tools → Options**
2. **Debugging → General**
3. Asegúrate de que esté marcado:
   - ✅ Enable Just My Code
   - ✅ Enable .NET Framework source stepping (opcional)

### 7. El proyecto no está configurado para debugging

**Verificar:**
1. Click derecho en el proyecto **ConsultaDatos.API**
2. **Properties**
3. **Build → General**
4. **Optimize code** debe estar **desmarcado** ❌
5. **Debug symbols** debe estar en **Full** o **Portable**

## 🎯 Prueba Paso a Paso

### Paso 1: Verifica el modo Debug
```
Barra superior → Dropdown → Selecciona "Debug"
```

### Paso 2: Abre un archivo .cs
```
ConsultaDatos.API/Services/AuthService.cs
```

### Paso 3: Busca una línea con código
```csharp
public LoginResponse? Login(LoginRequest request)
{
    var usuario = _usuarioRepository.ObtenerPorUsername(request.Username); // ← Esta línea
```

### Paso 4: Click en el margen izquierdo
```
[CLICK AQUÍ] | 23 | var usuario = _usuarioRepository...
```

### Paso 5: Debería aparecer un círculo rojo 🔴

Si no aparece, presiona **F9** con el cursor en esa línea.

## 🔍 Verificar que el Breakpoint Funciona

### 1. Ver todos los breakpoints
```
Debug → Windows → Breakpoints
O presiona: Ctrl + Alt + B
```

Deberías ver una ventana con todos tus breakpoints.

### 2. Ejecutar en modo Debug
```
Presiona F5
```

### 3. Hacer que el código llegue al breakpoint
- Haz login desde WinForms o Swagger
- El código debería detenerse en el breakpoint

## 🎨 Cómo se ve un Breakpoint

### Breakpoint activo:
```
🔴 | 23 | var usuario = _usuarioRepository...
```

### Breakpoint desactivado:
```
⭕ | 23 | var usuario = _usuarioRepository...
```

### Línea actual (cuando está detenido):
```
🔴 | 23 | var usuario = _usuarioRepository...
🟨🟨🟨🟨🟨🟨🟨🟨🟨🟨🟨🟨🟨🟨🟨🟨🟨🟨🟨🟨🟨🟨🟨
```
(Fondo amarillo en toda la línea)

## 🛠️ Solución Definitiva

Si nada funciona, intenta esto:

### 1. Cierra Visual Studio completamente

### 2. Elimina carpetas de caché
```
ConsultaDatos.API/bin/
ConsultaDatos.API/obj/
ConsultaDatos/.vs/
```

### 3. Abre Visual Studio nuevamente

### 4. Abre la solución
```
ConsultaDatos.sln
```

### 5. Limpia y recompila
```
Build → Clean Solution
Build → Rebuild Solution
```

### 6. Intenta poner un breakpoint nuevamente

## 📸 Referencia Visual

El margen donde debes hacer click se ve así:

```
┌─────────────────────────────────────────┐
│ [Margen] | Nº  | Código                 │
├─────────────────────────────────────────┤
│          | 1   | using System;          │
│          | 2   |                        │
│   🔴     | 3   | public class Auth      │ ← Click aquí
│          | 4   | {                      │
│   🔴     | 5   |     var x = 1;         │ ← O aquí
│          | 6   | }                      │
└─────────────────────────────────────────┘
```

## ✅ Checklist de Verificación

- [ ] Modo **Debug** seleccionado (no Release)
- [ ] Números de línea visibles
- [ ] Archivo no es de solo lectura
- [ ] Click en el margen gris izquierdo
- [ ] O presionando F9 en la línea
- [ ] Proyecto compilado en modo Debug
- [ ] Ventana Breakpoints muestra el breakpoint (Ctrl+Alt+B)

## 🎯 Método Alternativo: Usar el Menú

Si el click no funciona:

1. **Coloca el cursor** en la línea donde quieres el breakpoint
2. **Debug → Toggle Breakpoint**
3. O presiona **F9**

Esto SIEMPRE debería funcionar.

## 💡 Tip: Breakpoint de Prueba

Prueba poner un breakpoint en un lugar simple:

```csharp
// En Program.cs
var builder = WebApplication.CreateBuilder(args); // 🔴 Pon breakpoint aquí
```

Si este breakpoint funciona, el problema es específico del archivo.
Si no funciona, el problema es de configuración de Visual Studio.

## 🆘 Si Nada Funciona

Como último recurso:

1. **Usa Console.WriteLine() para debugging:**
```csharp
public LoginResponse? Login(LoginRequest request)
{
    Console.WriteLine($"Login attempt: {request.Username}");
    
    var usuario = _usuarioRepository.ObtenerPorUsername(request.Username);
    Console.WriteLine($"Usuario found: {usuario != null}");
    
    if (usuario != null)
    {
        var hash = HashPassword(request.Password);
        Console.WriteLine($"Calculated hash: {hash}");
        Console.WriteLine($"Stored hash: {usuario.PasswordHash}");
        Console.WriteLine($"Match: {hash == usuario.PasswordHash}");
    }
    
    // ... resto del código
}
```

2. **Mira la consola del API** para ver los mensajes

## 🎉 Una vez que funcione

Cuando logres poner un breakpoint:
1. Ejecuta con F5
2. Haz login
3. El código se detendrá
4. Verás la línea en amarillo
5. Podrás inspeccionar variables

¡Debugging es muy poderoso una vez que funciona! 🔍
