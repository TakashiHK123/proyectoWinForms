# 👤 Registrar Usuario Manualmente

## ✅ El API funciona correctamente

Si Swagger responde "usuario no registrado", significa que:
- ✅ El API está corriendo
- ✅ La tabla Usuarios existe
- ❌ El usuario no se insertó automáticamente

## 🔧 Solución: Registrar usuario con Swagger

### Paso 1: Abre Swagger
```
http://localhost:5000/swagger
```

### Paso 2: Registrar usuario Admin

1. Busca el endpoint: **POST /api/auth/register**
2. Click en **Try it out**
3. Ingresa este JSON:
```json
{
  "username": "admin",
  "password": "admin123",
  "rol": "Admin"
}
```
4. Click **Execute**

**Respuesta esperada:**
```json
{
  "id": 1,
  "username": "admin",
  "rol": "Admin"
}
```

### Paso 3: Registrar usuario normal

1. En el mismo endpoint **POST /api/auth/register**
2. Click **Try it out**
3. Ingresa:
```json
{
  "username": "usuario",
  "password": "user123",
  "rol": "Usuario"
}
```
4. Click **Execute**

**Respuesta esperada:**
```json
{
  "id": 2,
  "username": "usuario",
  "rol": "Usuario"
}
```

### Paso 4: Probar Login

1. Busca el endpoint: **POST /api/auth/login**
2. Click **Try it out**
3. Ingresa:
```json
{
  "username": "admin",
  "password": "admin123"
}
```
4. Click **Execute**

**Respuesta esperada:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "admin",
  "rol": "Admin",
  "expiracion": "2024-..."
}
```

## 🎯 Ahora prueba en WinForms

1. Ejecuta WinForms (F5)
2. Ingresa:
   - Usuario: `admin`
   - Contraseña: `admin123`
3. Click **Iniciar Sesión**
4. Debería funcionar ✅

## 🔍 ¿Por qué no se insertaron automáticamente?

Puede ser que:
1. La tabla Usuarios ya existía vacía
2. El código de inserción no se ejecutó
3. Hubo un error silencioso

## 🛠️ Solución Permanente

Para que se inserten automáticamente la próxima vez:

### Opción 1: Eliminar TODO y empezar de cero

1. Detén el API (Shift + F5)
2. Elimina TODOS estos archivos:
   ```
   ConsultaDatos.API/personas_api.db
   ConsultaDatos.API/personas_api.db-shm
   ConsultaDatos.API/personas_api.db-wal
   ConsultaDatos.API/bin/Debug/net8.0/personas_api.db
   ConsultaDatos.API/bin/Debug/net8.0/personas_api.db-shm
   ConsultaDatos.API/bin/Debug/net8.0/personas_api.db-wal
   ```
3. Ejecuta el API (F5)
4. Los usuarios deberían insertarse automáticamente

### Opción 2: Verificar el código

Abre: `ConsultaDatos.API/Data/SQLiteConnection.cs`

Verifica que en el método `InsertSampleData` esté este código:

```csharp
// Insertar usuarios de prueba (password: "admin123" y "user123")
string checkUsuariosQuery = "SELECT COUNT(*) FROM Usuarios";
using var checkUsuariosCommand = connection.CreateCommand();
checkUsuariosCommand.CommandText = checkUsuariosQuery;
var usuariosCount = Convert.ToInt32(checkUsuariosCommand.ExecuteScalar());

if (usuariosCount == 0)
{
    // Hash de "admin123" y "user123"
    string insertUsuariosQuery = @"
        INSERT INTO Usuarios (Username, PasswordHash, Rol, FechaCreacion) VALUES
        ('admin', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 'Admin', datetime('now')),
        ('usuario', 'BPiZbadjt6lpsQKO4wB1aerzpjVIbdqyEdUSyFud+Ps=', 'Usuario', datetime('now'));";

    using var insertUsuariosCommand = connection.CreateCommand();
    insertUsuariosCommand.CommandText = insertUsuariosQuery;
    insertUsuariosCommand.ExecuteNonQuery();
}
```

## 📊 Verificar Usuarios Registrados

### En Swagger:

Puedes crear un endpoint para listar usuarios (opcional):

```csharp
[HttpGet]
[AllowAnonymous]
public ActionResult<IEnumerable<string>> GetUsernames()
{
    // Solo para debugging
    var usuarios = _usuarioRepository.ObtenerTodos();
    return Ok(usuarios.Select(u => u.Username));
}
```

### Con DB Browser:

1. Descarga: https://sqlitebrowser.org/
2. Abre: `ConsultaDatos.API/bin/Debug/net8.0/personas_api.db`
3. Browse Data → Tabla "Usuarios"
4. Verás los usuarios registrados

## ✅ Resumen Rápido

**Para usar la aplicación AHORA:**
1. Abre Swagger: http://localhost:5000/swagger
2. POST /api/auth/register → Registra "admin" / "admin123"
3. POST /api/auth/login → Prueba el login
4. Usa WinForms normalmente

**Para que funcione automáticamente:**
1. Elimina todas las bases de datos
2. Reinicia el API
3. Los usuarios se crearán automáticamente

## 🎉 ¡Listo!

Una vez registrado el usuario con Swagger, ya puedes usar WinForms normalmente.
