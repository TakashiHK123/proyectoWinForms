# 🔍 Verificar y Corregir Usuarios de Prueba

## 📍 Ubicación del Archivo

Los usuarios se insertan en:
```
ConsultaDatos.API/Data/SQLiteConnection.cs
Líneas 93-107
```

## 👥 Usuarios Configurados

```csharp
INSERT INTO Usuarios (Username, PasswordHash, Rol, FechaCreacion) VALUES
('admin', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 'Admin', datetime('now')),
('usuario', 'BPiZbadjt6lpsQKO4wB1aerzpjVIbdqyEdUSyFud+Ps=', 'Usuario', datetime('now'));
```

Donde:
- `jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=` = Hash de "admin123"
- `BPiZbadjt6lpsQKO4wB1aerzpjVIbdqyEdUSyFud+Ps=` = Hash de "user123"

## 🧪 Verificar Hash

Para verificar que el hash es correcto, puedes usar este código C#:

```csharp
using System;
using System.Security.Cryptography;
using System.Text;

string password = "admin123";
using var sha256 = SHA256.Create();
var bytes = Encoding.UTF8.GetBytes(password);
var hash = sha256.ComputeHash(bytes);
string hashString = Convert.ToBase64String(hash);
Console.WriteLine(hashString);
// Debería mostrar: jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=
```

## 🔧 Solución Paso a Paso

### 1. Detén el API
```
Shift + F5
```

### 2. Elimina la base de datos
Busca y elimina:
```
ConsultaDatos.API/bin/Debug/net8.0/personas_api.db
```

O también puede estar en:
```
ConsultaDatos.API/personas_api.db
```

### 3. Verifica el código en SQLiteConnection.cs

Abre: `ConsultaDatos.API/Data/SQLiteConnection.cs`

Busca la línea ~103 y verifica que diga:
```csharp
('admin', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 'Admin', datetime('now')),
```

### 4. Compila el proyecto
```
Build → Rebuild Solution
```

### 5. Ejecuta el API
```
F5
```

### 6. Verifica en la consola
Deberías ver:
```
Now listening on: http://localhost:5000
```

## 🧪 Probar Login

### Opción 1: Swagger

1. Abre: http://localhost:5000/swagger
2. POST /api/auth/login
3. Try it out
4. Ingresa:
```json
{
  "username": "admin",
  "password": "admin123"
}
```
5. Execute

**Resultado esperado:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "admin",
  "rol": "Admin",
  "expiracion": "2024-..."
}
```

### Opción 2: WinForms

1. Ejecuta WinForms (F5)
2. Ingresa:
   - Usuario: `admin`
   - Contraseña: `admin123`
3. Click Iniciar Sesión

**Resultado esperado:**
```
Bienvenido admin!
Rol: Admin
```

## 🔍 Debugging

Si aún no funciona, agrega logs en AuthService:

```csharp
public LoginResponse? Login(LoginRequest request)
{
    var usuario = _usuarioRepository.ObtenerPorUsername(request.Username);
    
    Console.WriteLine($"Usuario encontrado: {usuario != null}");
    
    if (usuario == null)
    {
        Console.WriteLine("Usuario no existe en BD");
        return null;
    }
    
    var passwordHash = HashPassword(request.Password);
    Console.WriteLine($"Hash calculado: {passwordHash}");
    Console.WriteLine($"Hash en BD: {usuario.PasswordHash}");
    Console.WriteLine($"Coinciden: {passwordHash == usuario.PasswordHash}");
    
    if (!VerifyPassword(request.Password, usuario.PasswordHash))
    {
        Console.WriteLine("Password no coincide");
        return null;
    }
    
    // ... resto del código
}
```

## 📊 Verificar Base de Datos Directamente

### Con DB Browser for SQLite:

1. Descarga: https://sqlitebrowser.org/
2. Abre: `ConsultaDatos.API/bin/Debug/net8.0/personas_api.db`
3. Browse Data → Tabla "Usuarios"
4. Deberías ver:

| Id | Username | PasswordHash | Rol | FechaCreacion |
|----|----------|--------------|-----|---------------|
| 1 | admin | jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg= | Admin | 2024-... |
| 2 | usuario | BPiZbadjt6lpsQKO4wB1aerzpjVIbdqyEdUSyFud+Ps= | Usuario | 2024-... |

## ⚠️ Posibles Problemas

### 1. Base de datos en otra ubicación
La base de datos puede estar en:
- `ConsultaDatos.API/personas_api.db`
- `ConsultaDatos.API/bin/Debug/net8.0/personas_api.db`

Elimina TODAS las copias.

### 2. Tabla Usuarios no existe
Si la tabla no existe, el código no la creó. Verifica que:
- El código de `createUsuariosTable` esté en SQLiteConnection.cs
- Se ejecute `command.ExecuteNonQuery()` para esa tabla

### 3. Hash incorrecto
Si el hash no coincide, regenera los hashes:

```csharp
// En Program.cs o en un test
var authService = new AuthService(...);
Console.WriteLine("admin123: " + authService.HashPassword("admin123"));
Console.WriteLine("user123: " + authService.HashPassword("user123"));
```

## ✅ Checklist

- [ ] Base de datos eliminada
- [ ] Código compilado
- [ ] API iniciado
- [ ] Tabla Usuarios existe
- [ ] 2 usuarios insertados
- [ ] Hash de contraseñas correcto
- [ ] Login en Swagger funciona
- [ ] Login en WinForms funciona

## 🎯 Si Todo Falla

Crea los usuarios manualmente con SQL:

```sql
-- Abre la base de datos con DB Browser
-- Ejecuta este SQL:

DELETE FROM Usuarios;

INSERT INTO Usuarios (Username, PasswordHash, Rol, FechaCreacion) VALUES
('admin', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 'Admin', datetime('now')),
('usuario', 'BPiZbadjt6lpsQKO4wB1aerzpjVIbdqyEdUSyFud+Ps=', 'Usuario', datetime('now'));
```

Luego prueba el login nuevamente.
