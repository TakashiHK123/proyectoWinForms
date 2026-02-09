# 🔐 Autenticación JWT Implementada

## ✅ ¿Qué se agregó?

He implementado un sistema completo de autenticación JWT (JSON Web Tokens) en el API.

## 📋 Componentes Agregados

### 1. Modelos
- `Usuario` - Modelo de usuario con username, password hash y rol
- `LoginRequest` - Datos para login (username, password)
- `LoginResponse` - Respuesta con token JWT
- `RegisterRequest` - Datos para registro

### 2. Servicios
- `AuthService` - Maneja login, registro y hash de contraseñas
- `JwtService` - Genera y valida tokens JWT

### 3. Repositorio
- `UsuarioRepository` - Acceso a datos de usuarios en SQLite

### 4. Controller
- `AuthController` - Endpoints de autenticación (/api/auth/login, /api/auth/register)

### 5. Base de Datos
- Nueva tabla `Usuarios` en SQLite
- 2 usuarios de prueba creados automáticamente

## 👥 Usuarios de Prueba

| Username | Password | Rol |
|---|---|---|
| **admin** | admin123 | Admin |
| **usuario** | user123 | Usuario |

## 🔧 Endpoints de Autenticación

### POST /api/auth/login
Obtener token JWT

**Request:**
```json
{
  "username": "admin",
  "password": "admin123"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "admin",
  "rol": "Admin",
  "expiracion": "2024-01-01T13:00:00Z"
}
```

### POST /api/auth/register
Registrar nuevo usuario

**Request:**
```json
{
  "username": "nuevo_usuario",
  "password": "password123",
  "rol": "Usuario"
}
```

**Response:**
```json
{
  "id": 3,
  "username": "nuevo_usuario",
  "rol": "Usuario"
}
```

## 🔒 Endpoints Protegidos

Ahora TODOS los endpoints de personas y transferencias requieren autenticación:

- ❌ GET /api/personas/{ci} - Requiere token
- ❌ POST /api/personas - Requiere token
- ❌ GET /api/personas - Requiere token
- ❌ POST /api/transferencias - Requiere token
- ❌ GET /api/transferencias/persona/{ci} - Requiere token

## 🧪 Cómo Probar en Swagger

### 1. Obtener Token

1. Abre http://localhost:5000/swagger
2. Expande **POST /api/auth/login**
3. Click **Try it out**
4. Ingresa:
   ```json
   {
     "username": "admin",
     "password": "admin123"
   }
   ```
5. Click **Execute**
6. **Copia el token** de la respuesta

### 2. Autorizar en Swagger

1. Click en el botón **Authorize** (candado verde arriba a la derecha)
2. En el campo **Value**, ingresa: `Bearer [tu_token]`
   ```
   Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
   ```
3. Click **Authorize**
4. Click **Close**

### 3. Usar Endpoints Protegidos

Ahora puedes usar cualquier endpoint:
- GET /api/personas/12345678
- POST /api/personas
- POST /api/transferencias

## 🔑 Cómo Funciona JWT

### 1. Login
```
Cliente → POST /api/auth/login → API
API valida credenciales
API genera token JWT
API → Token → Cliente
```

### 2. Usar API con Token
```
Cliente → GET /api/personas/12345678
Header: Authorization: Bearer [token]
API valida token
API procesa request
API → Respuesta → Cliente
```

### 3. Token Expirado
```
Cliente → Request con token expirado
API → 401 Unauthorized
Cliente debe hacer login nuevamente
```

## ⏱️ Configuración del Token

- **Duración:** 60 minutos (1 hora)
- **Algoritmo:** HS256 (HMAC-SHA256)
- **Issuer:** ConsultaDatosAPI
- **Audience:** ConsultaDatosClients

## 🔐 Seguridad

### Password Hashing
Las contraseñas se guardan con SHA256:
```csharp
SHA256(password) → Hash almacenado en BD
```

### Token JWT
Contiene:
- **UserId:** ID del usuario
- **Username:** Nombre de usuario
- **Role:** Rol (Admin/Usuario)
- **Expiration:** Fecha de expiración

## 📦 Paquetes NuGet Agregados

```xml
<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.0.0" />
<PackageReference Include="System.IdentityModel.Tokens.Jwt" Version="7.0.0" />
```

## 🚀 Próximos Pasos

Ahora necesitas actualizar WinForms para:
1. Agregar formulario de Login
2. Guardar el token JWT
3. Enviar el token en cada request al API

Voy a crear eso en el siguiente paso.

## ⚠️ Importante

**Antes de ejecutar:**
1. Elimina la base de datos anterior: `ConsultaDatos.API/personas_api.db`
2. Ejecuta el API
3. La nueva base de datos se creará con la tabla Usuarios

## ✅ Verificar Instalación

1. Ejecuta el API
2. Abre Swagger: http://localhost:5000/swagger
3. Deberías ver el nuevo endpoint: **POST /api/auth/login**
4. Intenta hacer login con: admin / admin123
5. Deberías recibir un token JWT

¡JWT está listo en el API! 🎉
