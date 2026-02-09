# 🔐 JWT Implementado en WinForms - Guía Completa

## ✅ ¿Qué se agregó?

He implementado un sistema completo de autenticación JWT en WinForms que se integra con el API.

## 📋 Componentes Agregados

### 1. Formulario de Login (`LoginForm.cs`)
- Interfaz visual para ingresar usuario y contraseña
- Muestra usuarios de prueba disponibles
- Valida credenciales contra el API
- Guarda el token JWT al hacer login exitoso

### 2. Cliente de Autenticación (`AuthApiClient.cs`)
- Maneja las peticiones de login al API
- Envía credenciales y recibe token JWT

### 3. Modelos de Autenticación (`Auth.cs`)
- `LoginRequest` - Datos de login
- `LoginResponse` - Respuesta con token
- `RegisterRequest` - Datos de registro
- `RegisterResponse` - Respuesta de registro

### 4. Modificaciones en HttpClients
- `PersonaApiClient` - Ahora tiene método `SetAuthToken()`
- `TransferenciaApiClient` - Ahora tiene método `SetAuthToken()`
- Ambos envían el token JWT en el header `Authorization: Bearer [token]`

### 5. Flujo de Aplicación Modificado
- La aplicación ahora inicia con el formulario de Login
- Solo después de login exitoso se abre el MainForm
- El token se configura automáticamente en todos los clientes HTTP

## 🔄 Flujo de Autenticación

```
1. Usuario abre la aplicación
   ↓
2. Se muestra LoginForm
   ↓
3. Usuario ingresa credenciales
   ↓
4. LoginForm → AuthApiClient → API
   ↓
5. API valida y retorna token JWT
   ↓
6. LoginForm guarda el token
   ↓
7. Program.cs configura el token en PersonaApiClient y TransferenciaApiClient
   ↓
8. Se abre MainForm con el usuario autenticado
   ↓
9. Todas las peticiones al API incluyen el token en el header
```

## 👥 Usuarios de Prueba

| Username | Password | Rol |
|---|---|---|
| **admin** | admin123 | Admin |
| **usuario** | user123 | Usuario |

## 🔧 Cómo Funciona el Token

### 1. Login
```csharp
// Usuario ingresa credenciales
var loginRequest = new LoginRequest 
{ 
    Username = "admin", 
    Password = "admin123" 
};

// Se envía al API
var response = await authApiClient.LoginAsync(loginRequest);

// Se recibe el token
string token = response.Token;
```

### 2. Configurar Token en Clientes
```csharp
// El token se configura en cada cliente HTTP
personaApiClient.SetAuthToken(token);
transferenciaApiClient.SetAuthToken(token);
```

### 3. Envío Automático del Token
```csharp
// Internamente, cada request incluye:
// Header: Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...

// Ejemplo de request:
GET /api/personas/12345678
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

## 🎯 Probar la Aplicación

### 1. Iniciar el API
```bash
cd ConsultaDatos.API
dotnet run
```

Espera a ver:
```
Now listening on: http://localhost:5000
```

### 2. Iniciar WinForms
```bash
cd ConsultaDatos
dotnet run
```

### 3. Login
1. Se abrirá el formulario de Login
2. Ingresa:
   - **Usuario:** admin
   - **Contraseña:** admin123
3. Click en **Iniciar Sesión**
4. Verás mensaje: "Bienvenido admin! Rol: Admin"
5. Se abrirá el MainForm

### 4. Usar la Aplicación
Ahora puedes:
- Buscar personas por CI
- Crear nuevas personas
- Realizar transferencias

Todas las operaciones están autenticadas con JWT.

## 🔒 Seguridad Implementada

### 1. Token en Header
```http
GET /api/personas/12345678 HTTP/1.1
Host: localhost:5000
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### 2. Validación en el API
El API valida automáticamente:
- ✅ Token es válido
- ✅ Token no ha expirado
- ✅ Token fue firmado correctamente
- ✅ Usuario tiene permisos

### 3. Sin Token = Sin Acceso
Si intentas usar el API sin token:
```
Response: 401 Unauthorized
```

## 📊 Estructura del Token JWT

El token contiene:
```json
{
  "nameid": "1",
  "unique_name": "admin",
  "role": "Admin",
  "jti": "guid-unico",
  "exp": 1234567890,
  "iss": "ConsultaDatosAPI",
  "aud": "ConsultaDatosClients"
}
```

## ⏱️ Expiración del Token

- **Duración:** 60 minutos (1 hora)
- **Después de expirar:** El usuario debe hacer login nuevamente
- **Renovación:** Actualmente no implementada (se puede agregar)

## 🎨 Interfaz de Login

El formulario de login muestra:
- Campo de usuario
- Campo de contraseña (oculta)
- Panel informativo con usuarios de prueba
- Botón "Iniciar Sesión"
- Botón "Cancelar"

## 🔄 Manejo de Errores

### Error: Credenciales Incorrectas
```
Mensaje: "Usuario o contraseña incorrectos"
```

### Error: API No Disponible
```
Mensaje: "Error al conectar: [detalle]
Asegúrate de que el API esté corriendo."
```

### Error: Token Expirado
```
Response del API: 401 Unauthorized
Solución: Hacer login nuevamente
```

## 💡 Mejoras Futuras (Opcionales)

### 1. Recordar Usuario
```csharp
// Guardar username en configuración
Properties.Settings.Default.LastUsername = username;
Properties.Settings.Default.Save();
```

### 2. Renovación Automática de Token
```csharp
// Renovar token antes de que expire
if (tokenExpiraSoon)
{
    var newToken = await authApiClient.RefreshTokenAsync();
    SetAuthToken(newToken);
}
```

### 3. Logout
```csharp
// Botón de cerrar sesión
private void btnLogout_Click(object sender, EventArgs e)
{
    Application.Restart();
}
```

### 4. Roles y Permisos
```csharp
// Mostrar/ocultar funciones según rol
if (userRole == "Admin")
{
    btnEliminar.Visible = true;
}
```

## ✅ Checklist de Verificación

- [ ] API corriendo en puerto 5000
- [ ] WinForms compila sin errores
- [ ] Se muestra formulario de Login al iniciar
- [ ] Login con admin/admin123 funciona
- [ ] Se abre MainForm después del login
- [ ] Título muestra usuario logueado
- [ ] Búsqueda de personas funciona
- [ ] Crear persona funciona
- [ ] Realizar transferencia funciona

## 🎉 ¡Listo!

Ahora tienes un sistema completo de autenticación JWT:
- ✅ Login seguro
- ✅ Token JWT
- ✅ Envío automático del token
- ✅ API protegido
- ✅ Experiencia de usuario fluida

## 📝 Resumen del Flujo

```
Usuario → LoginForm → AuthApiClient → API
                                       ↓
                                   Valida credenciales
                                       ↓
                                   Genera token JWT
                                       ↓
API → Token → AuthApiClient → LoginForm
                                   ↓
                              Guarda token
                                   ↓
                              Program.cs
                                   ↓
                    Configura token en clientes HTTP
                                   ↓
                              MainForm
                                   ↓
                    Todas las peticiones incluyen token
                                   ↓
                              API valida token
                                   ↓
                              Procesa request
```

¡Tu aplicación ahora está completamente segura con JWT! 🔐
