# 🔄 Reiniciar Base de Datos con Usuarios JWT

## ⚠️ Problema

La base de datos actual no tiene la tabla `Usuarios` porque fue creada antes de agregar JWT.

## ✅ Solución

Necesitas eliminar la base de datos anterior para que se cree nuevamente con la tabla de usuarios.

## 📋 Pasos para Reiniciar

### Opción 1: Desde Visual Studio (Más Fácil)

1. **Detén el API** si está corriendo (Shift + F5)

2. **En Solution Explorer:**
   - Busca el proyecto `ConsultaDatos.API`
   - Expande el proyecto
   - Busca el archivo `personas_api.db`
   - Click derecho → **Delete**

3. **Ejecuta el API nuevamente** (F5)
   - La base de datos se creará automáticamente
   - Con la tabla Usuarios y los usuarios de prueba

### Opción 2: Manualmente

1. **Detén el API** si está corriendo

2. **Navega a la carpeta:**
   ```
   ConsultaDatos.API/
   ```

3. **Elimina el archivo:**
   ```
   personas_api.db
   ```
   
   También elimina estos si existen:
   ```
   personas_api.db-shm
   personas_api.db-wal
   ```

4. **Ejecuta el API nuevamente**

### Opción 3: Desde Terminal

```bash
# Navega a la carpeta del API
cd ConsultaDatos.API

# Elimina la base de datos
del personas_api.db

# O en PowerShell
Remove-Item personas_api.db -ErrorAction SilentlyContinue

# Ejecuta el API
dotnet run
```

## ✅ Verificar que Funcionó

### 1. Verifica en la consola del API

Cuando inicies el API, deberías ver:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

### 2. Verifica en Swagger

1. Abre: http://localhost:5000/swagger
2. Busca el endpoint: **POST /api/auth/login**
3. Click **Try it out**
4. Ingresa:
   ```json
   {
     "username": "admin",
     "password": "admin123"
   }
   ```
5. Click **Execute**
6. Deberías recibir un token JWT

### 3. Verifica en WinForms

1. Ejecuta WinForms (F5)
2. Se abrirá el formulario de Login
3. Ingresa:
   - Usuario: `admin`
   - Contraseña: `admin123`
4. Click **Iniciar Sesión**
5. Deberías ver: "Bienvenido admin! Rol: Admin"

## 👥 Usuarios Creados Automáticamente

Después de eliminar y recrear la base de datos, tendrás:

### Usuarios:
| Username | Password | Rol |
|---|---|---|
| admin | admin123 | Admin |
| usuario | user123 | Usuario |

### Personas:
| CI | Nombre |
|---|---|
| 12345678 | Juan Pérez |
| 87654321 | María González |
| 11223344 | Carlos Rodríguez |

## 🔍 Verificar la Base de Datos (Opcional)

Si quieres ver la base de datos directamente:

1. **Descarga DB Browser for SQLite:**
   https://sqlitebrowser.org/

2. **Abre el archivo:**
   ```
   ConsultaDatos.API/personas_api.db
   ```

3. **Ve a la pestaña "Browse Data"**

4. **Selecciona la tabla "Usuarios"**

5. Deberías ver:
   ```
   Id | Username | PasswordHash | Rol | FechaCreacion
   1  | admin    | jGl25bVBB... | Admin | 2024-...
   2  | usuario  | BPiZbadjt... | Usuario | 2024-...
   ```

## ⚠️ Importante

**Cada vez que elimines la base de datos:**
- Se perderán todos los datos
- Se crearán nuevamente los datos de prueba
- Los usuarios admin y usuario estarán disponibles

## 🎯 Resumen Rápido

```bash
# 1. Detén el API
Shift + F5

# 2. Elimina personas_api.db
ConsultaDatos.API/personas_api.db → Delete

# 3. Inicia el API
F5

# 4. Prueba login
admin / admin123
```

## ✅ Checklist

- [ ] API detenido
- [ ] Archivo personas_api.db eliminado
- [ ] API iniciado nuevamente
- [ ] Login en Swagger funciona
- [ ] Login en WinForms funciona
- [ ] Puedo buscar personas
- [ ] Puedo crear personas
- [ ] Puedo hacer transferencias

¡Listo! Ahora deberías poder hacer login correctamente. 🎉
