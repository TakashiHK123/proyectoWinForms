# 🔧 Configuración de Puertos - SOLUCIONADO

## ✅ Problema Resuelto

El API ahora está configurado para usar el puerto **5000**, que coincide con la configuración de WinForms.

## 📋 Configuración Actual

### API (Servidor)
**Archivo:** `ConsultaDatos.API/Properties/launchSettings.json`
```json
{
  "applicationUrl": "http://localhost:5000"
}
```

### WinForms (Cliente)
**Archivo:** `ConsultaDatos/Program.cs`
```csharp
string apiBaseUrl = "http://localhost:5000";
```

**Archivo:** `ConsultaDatos/HttpClients/PersonaApiClient.cs`
```csharp
public PersonaApiClient(string baseUrl = "http://localhost:5000")
```

**Archivo:** `ConsultaDatos/HttpClients/TransferenciaApiClient.cs`
```csharp
public TransferenciaApiClient(string baseUrl = "http://localhost:5000")
```

## 🚀 Cómo Ejecutar Ahora

1. **Detén** todos los procesos si están corriendo (Shift + F5)
2. **Cierra** Visual Studio
3. **Abre** Visual Studio nuevamente
4. **Abre** `ConsultaDatos.sln`
5. **Presiona F5**

Ahora verás:
- **API corriendo en:** http://localhost:5000
- **Swagger UI en:** http://localhost:5000/swagger
- **WinForms conectándose a:** http://localhost:5000

## ✅ Verificar que Funciona

### 1. Verificar el API
Abre el navegador en: **http://localhost:5000/swagger**

Deberías ver la documentación de Swagger.

### 2. Verificar WinForms
En la aplicación WinForms:
1. Ingresa CI: `12345678`
2. Click **Buscar**
3. Deberías ver: **Juan Pérez**

Si ves los datos, ¡todo está funcionando correctamente! ✅

## 🔄 Si Necesitas Cambiar el Puerto

### Cambiar a otro puerto (ejemplo: 5001)

**Paso 1:** Cambiar en el API

`ConsultaDatos.API/Properties/launchSettings.json`:
```json
{
  "applicationUrl": "http://localhost:5001"
}
```

**Paso 2:** Cambiar en WinForms

`ConsultaDatos/Program.cs`:
```csharp
string apiBaseUrl = "http://localhost:5001";
```

**Paso 3:** Recompilar
```
Build → Rebuild Solution
```

## ⚠️ Problemas Comunes

### Error: "Puerto 5000 ya está en uso"

**Solución 1:** Matar el proceso
```bash
# Windows PowerShell
Get-Process -Id (Get-NetTCPConnection -LocalPort 5000).OwningProcess | Stop-Process

# Windows CMD
netstat -ano | findstr :5000
taskkill /PID [número_del_proceso] /F
```

**Solución 2:** Usar otro puerto
Cambia a 5001, 5002, etc. siguiendo los pasos de arriba.

### Error: "Error al conectar con el API"

**Causa:** El API no está corriendo o está en otro puerto.

**Verificar:**
1. Mira la consola del API
2. Debe decir: `Now listening on: http://localhost:5000`
3. Si dice otro puerto, actualiza WinForms con ese puerto

### Error: "No se encontró ninguna persona"

**Causa:** El API está corriendo pero en una base de datos vacía.

**Solución:**
1. Detén el API
2. Elimina `ConsultaDatos.API/personas_api.db`
3. Inicia el API nuevamente
4. Los datos de prueba se crearán automáticamente

## 📊 Puertos por Defecto

| Componente | Puerto | URL |
|---|---|---|
| API REST | 5000 | http://localhost:5000 |
| Swagger UI | 5000 | http://localhost:5000/swagger |
| WinForms | N/A | Cliente (no tiene puerto) |

## 🎯 Configuración Recomendada

### Desarrollo Local
```
API: http://localhost:5000
```

### Producción (ejemplo)
```
API: https://api.miempresa.com
```

Para producción, solo cambia en `Program.cs`:
```csharp
#if DEBUG
    string apiBaseUrl = "http://localhost:5000";
#else
    string apiBaseUrl = "https://api.miempresa.com";
#endif
```

## 🔍 Verificar Configuración Actual

### Ver puerto del API:
Mira la consola cuando inicias el API:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

### Ver puerto en WinForms:
Abre `ConsultaDatos/Program.cs` y busca:
```csharp
string apiBaseUrl = "http://localhost:5000";
```

## ✅ Checklist

- [x] API configurado en puerto 5000
- [x] WinForms configurado para puerto 5000
- [x] launchSettings.json actualizado
- [x] Swagger abrirá automáticamente en http://localhost:5000/swagger
- [x] Ambos proyectos sincronizados

## 🎉 ¡Listo!

Ahora el API y WinForms están sincronizados en el puerto 5000. 

**Ejecuta con F5 y todo debería funcionar correctamente.**
