# 🐛 Debugging en Visual Studio - Guía Completa

## 🎯 Poner un Breakpoint (Punto de Parada)

### Método 1: Click en el margen izquierdo
1. Abre el archivo que quieres debuggear (ej: `AuthService.cs`)
2. Busca la línea donde quieres parar
3. **Click en el margen gris a la izquierda** del número de línea
4. Aparecerá un **círculo rojo** 🔴

### Método 2: Atajo de teclado
1. Coloca el cursor en la línea donde quieres parar
2. Presiona **F9**
3. Aparecerá el círculo rojo 🔴

### Método 3: Menú
1. Coloca el cursor en la línea
2. **Debug → Toggle Breakpoint**

## 🚀 Ejecutar en Modo Debug

### Iniciar con Debugging:
```
Presiona F5
```
O click en el botón verde **▶ Start** (con el ícono de play)

### Iniciar sin Debugging:
```
Presiona Ctrl + F5
```
(No se detendrá en los breakpoints)

## 🔍 Ejemplo Práctico: Debuggear el Login

### 1. Pon breakpoints en AuthService.cs

Abre: `ConsultaDatos.API/Services/AuthService.cs`

Pon breakpoints en estas líneas:

```csharp
public LoginResponse? Login(LoginRequest request)
{
    var usuario = _usuarioRepository.ObtenerPorUsername(request.Username); // 🔴 Breakpoint aquí
    
    if (usuario == null || !VerifyPassword(request.Password, usuario.PasswordHash))
    {
        return null; // 🔴 Breakpoint aquí
    }

    var token = _jwtService.GenerarToken(usuario); // 🔴 Breakpoint aquí
    
    return new LoginResponse // 🔴 Breakpoint aquí
    {
        Token = token,
        Username = usuario.Username,
        Rol = usuario.Rol,
        Expiracion = DateTime.UtcNow.AddHours(1)
    };
}
```

### 2. Ejecuta el API en modo Debug
```
F5
```

### 3. Haz login desde WinForms o Swagger

Cuando llegue a un breakpoint, **la ejecución se detendrá** y verás:
- La línea actual resaltada en **amarillo**
- Variables locales en la ventana **Locals**
- Puedes inspeccionar valores

## 🎮 Controles de Debugging

Cuando el código se detiene en un breakpoint:

| Tecla | Acción | Descripción |
|-------|--------|-------------|
| **F5** | Continue | Continúa hasta el siguiente breakpoint |
| **F10** | Step Over | Ejecuta la línea actual y va a la siguiente |
| **F11** | Step Into | Entra dentro del método que se está llamando |
| **Shift + F11** | Step Out | Sale del método actual |
| **Shift + F5** | Stop Debugging | Detiene completamente el debugging |

## 📊 Ventanas de Debugging

### Locals (Variables Locales)
```
Debug → Windows → Locals
```
Muestra todas las variables en el scope actual.

### Watch (Observar)
```
Debug → Windows → Watch → Watch 1
```
Agrega variables específicas para observar.

### Call Stack (Pila de Llamadas)
```
Debug → Windows → Call Stack
```
Muestra la secuencia de llamadas de métodos.

### Immediate Window (Ventana Inmediata)
```
Debug → Windows → Immediate
```
Ejecuta código mientras estás en un breakpoint.

## 🔍 Inspeccionar Variables

Cuando estás en un breakpoint:

### Método 1: Hover (Pasar el mouse)
- Pasa el mouse sobre cualquier variable
- Verás su valor en un tooltip
- Click en la flecha ▶ para expandir objetos

### Método 2: Ventana Locals
- Mira la ventana **Locals** (abajo)
- Verás todas las variables con sus valores
- Expande objetos para ver propiedades

### Método 3: Quick Watch
- Click derecho en una variable
- **Quick Watch** (o Shift + F9)
- Verás el valor detallado

## 💡 Ejemplo Completo: Debuggear Login

### Paso 1: Pon breakpoints

En `AuthService.cs`:
```csharp
public LoginResponse? Login(LoginRequest request)
{
    var usuario = _usuarioRepository.ObtenerPorUsername(request.Username); // 🔴 AQUÍ
    
    if (usuario == null) // 🔴 AQUÍ
    {
        return null;
    }
    
    var passwordHash = HashPassword(request.Password); // 🔴 AQUÍ
    
    if (passwordHash != usuario.PasswordHash) // 🔴 AQUÍ
    {
        return null;
    }
    
    var token = _jwtService.GenerarToken(usuario); // 🔴 AQUÍ
    
    return new LoginResponse { ... }; // 🔴 AQUÍ
}
```

### Paso 2: Ejecuta en Debug
```
F5
```

### Paso 3: Haz login

Desde WinForms o Swagger, intenta hacer login con:
```
username: admin
password: admin123
```

### Paso 4: Observa la ejecución

El código se detendrá en el primer breakpoint. Ahora puedes:

1. **Ver el valor de `request`:**
   - Pasa el mouse sobre `request`
   - Verás: `{ Username = "admin", Password = "admin123" }`

2. **Presiona F10** (Step Over)
   - Se ejecuta la línea actual
   - Avanza a la siguiente línea

3. **Ver el valor de `usuario`:**
   - Pasa el mouse sobre `usuario`
   - Si es `null`, el usuario no existe en la BD
   - Si tiene valor, verás: `{ Id = 1, Username = "admin", ... }`

4. **Presiona F10** varias veces
   - Observa cómo avanza línea por línea
   - Ve los valores de cada variable

5. **Ver el hash de la contraseña:**
   - Cuando llegues a `var passwordHash = ...`
   - Presiona F10
   - Pasa el mouse sobre `passwordHash`
   - Verás el hash calculado

6. **Comparar hashes:**
   - En la línea `if (passwordHash != usuario.PasswordHash)`
   - Pasa el mouse sobre ambas variables
   - Compara los valores
   - Si son diferentes, ahí está el problema

7. **Presiona F5** para continuar
   - O **Shift + F5** para detener

## 🎯 Debugging Específico para tu Problema

Para debuggear por qué no funciona el login:

### 1. Breakpoint en Login
```csharp
public LoginResponse? Login(LoginRequest request)
{
    var usuario = _usuarioRepository.ObtenerPorUsername(request.Username); // 🔴
```

### 2. Ejecuta y verifica:
- ¿`usuario` es null? → El usuario no está en la BD
- ¿`usuario` tiene valor? → Continúa

### 3. Breakpoint en verificación de password
```csharp
if (!VerifyPassword(request.Password, usuario.PasswordHash)) // 🔴
```

### 4. Step Into (F11) en VerifyPassword
```csharp
public bool VerifyPassword(string password, string hash)
{
    var passwordHash = HashPassword(password); // 🔴
    return passwordHash == hash; // 🔴
}
```

### 5. Compara los valores:
- `passwordHash` (calculado)
- `hash` (de la BD)
- ¿Son iguales?

## 🔧 Breakpoints Condicionales

Para breakpoints más avanzados:

1. Click derecho en el círculo rojo 🔴
2. **Conditions...**
3. Agrega una condición, ej:
   ```
   request.Username == "admin"
   ```
4. El breakpoint solo se activará cuando se cumpla la condición

## 📝 Tips Útiles

### Desactivar temporalmente un breakpoint:
- Click derecho en el círculo rojo
- **Disable Breakpoint**
- El círculo se vuelve hueco ⭕

### Eliminar un breakpoint:
- Click en el círculo rojo
- O presiona F9 en esa línea

### Eliminar todos los breakpoints:
```
Debug → Delete All Breakpoints
Ctrl + Shift + F9
```

### Ver todos los breakpoints:
```
Debug → Windows → Breakpoints
Ctrl + Alt + B
```

## 🎨 Colores en Debugging

- **Amarillo** 🟨: Línea actual (donde está detenido)
- **Rojo** 🔴: Breakpoint activo
- **Blanco** ⭕: Breakpoint desactivado
- **Verde** 🟢: Línea ejecutada (con Step Over)

## ✅ Checklist de Debugging

- [ ] Breakpoint puesto (círculo rojo visible)
- [ ] Ejecutando en modo Debug (F5, no Ctrl+F5)
- [ ] Ventana Locals visible
- [ ] Sé usar F10 (Step Over) y F11 (Step Into)
- [ ] Puedo ver valores de variables (hover)
- [ ] Sé cómo continuar (F5) o detener (Shift+F5)

## 🎉 ¡Listo para Debuggear!

Ahora puedes:
1. Poner breakpoints donde quieras
2. Ejecutar en modo Debug (F5)
3. Ver valores de variables
4. Avanzar paso a paso (F10)
5. Encontrar el problema

¡Debugging es tu mejor amigo para encontrar bugs! 🐛🔍
