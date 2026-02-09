# 📊 Datos de Prueba

El sistema inserta automáticamente 3 personas de prueba cuando se inicia por primera vez.

## 👥 Personas de Prueba

### Persona 1
```
CI:        12345678
Nombre:    Juan
Apellido:  Pérez
Email:     juan.perez@email.com
Teléfono:  099123456
Dirección: Av. Principal 123
```

### Persona 2
```
CI:        87654321
Nombre:    María
Apellido:  González
Email:     maria.gonzalez@email.com
Teléfono:  099654321
Dirección: Calle Secundaria 456
```

### Persona 3
```
CI:        11223344
Nombre:    Carlos
Apellido:  Rodríguez
Email:     carlos.rodriguez@email.com
Teléfono:  099112233
Dirección: Bulevar Central 789
```

## 🧪 Cómo Probar

### 1. Buscar Personas Existentes (WinForms)

Abre la aplicación WinForms y prueba con estos CIs:

**Test 1:**
- Ingresa CI: `12345678`
- Click **Buscar**
- Resultado esperado: Juan Pérez

**Test 2:**
- Ingresa CI: `87654321`
- Click **Buscar**
- Resultado esperado: María González

**Test 3:**
- Ingresa CI: `11223344`
- Click **Buscar**
- Resultado esperado: Carlos Rodríguez

**Test 4 (No existe):**
- Ingresa CI: `99999999`
- Click **Buscar**
- Resultado esperado: "No se encontró ninguna persona con ese CI"

### 2. Crear Nueva Persona

Click en **Crear Persona (API)** y prueba con estos datos:

**Ejemplo 1:**
```
CI:        55667788
Nombre:    Ana
Apellido:  López
Email:     ana.lopez@email.com
Teléfono:  099888777
Dirección: Calle Nueva 456
```

**Ejemplo 2:**
```
CI:        99887766
Nombre:    Pedro
Apellido:  Martínez
Email:     pedro.martinez@email.com
Teléfono:  099777666
Dirección: Avenida Sur 789
```

**Ejemplo 3:**
```
CI:        44332211
Nombre:    Laura
Apellido:  Fernández
Email:     laura.fernandez@email.com
Teléfono:  099555444
Dirección: Calle Norte 321
```

### 3. Realizar Transferencias

Click en **Transferencia (API)** y prueba con estos datos:

**Transferencia 1: Juan → María**
```
CI Origen:  12345678
CI Destino: 87654321
Monto:      500.00
Concepto:   Pago de alquiler
```

**Transferencia 2: María → Carlos**
```
CI Origen:  87654321
CI Destino: 11223344
Monto:      750.50
Concepto:   Préstamo personal
```

**Transferencia 3: Carlos → Juan**
```
CI Origen:  11223344
CI Destino: 12345678
Monto:      1000.00
Concepto:   Pago de servicios
```

### 4. Probar con Swagger UI

Abre el navegador en: http://localhost:5000/swagger

#### GET /api/personas/{ci}
1. Expande **GET /api/personas/{ci}**
2. Click **Try it out**
3. Ingresa CI: `12345678`
4. Click **Execute**
5. Verás la respuesta JSON:
```json
{
  "id": 1,
  "ci": "12345678",
  "nombre": "Juan",
  "apellido": "Pérez",
  "email": "juan.perez@email.com",
  "telefono": "099123456",
  "direccion": "Av. Principal 123"
}
```

#### POST /api/personas
1. Expande **POST /api/personas**
2. Click **Try it out**
3. Edita el JSON:
```json
{
  "ci": "66778899",
  "nombre": "Sofia",
  "apellido": "Ramírez",
  "email": "sofia.ramirez@email.com",
  "telefono": "099333222",
  "direccion": "Calle Este 555"
}
```
4. Click **Execute**
5. Verás la respuesta con la persona creada

#### GET /api/personas
1. Expande **GET /api/personas**
2. Click **Try it out**
3. Click **Execute**
4. Verás todas las personas en formato JSON

#### POST /api/transferencias
1. Expande **POST /api/transferencias**
2. Click **Try it out**
3. Edita el JSON:
```json
{
  "ciOrigen": "12345678",
  "ciDestino": "87654321",
  "monto": 250.00,
  "concepto": "Pago de cena"
}
```
4. Click **Execute**
5. Verás la transferencia creada

#### GET /api/transferencias/persona/{ci}
1. Expande **GET /api/transferencias/persona/{ci}**
2. Click **Try it out**
3. Ingresa CI: `12345678`
4. Click **Execute**
5. Verás todas las transferencias de esa persona

## 🗄️ Base de Datos

Los datos se guardan en:
```
ConsultaDatos.API/personas_api.db
```

Es un archivo SQLite que se crea automáticamente la primera vez que ejecutas el API.

## 🔄 Reiniciar Datos de Prueba

Si quieres volver a los datos originales:

1. **Detén el API** (Ctrl + C en la consola)
2. **Elimina el archivo:**
   ```
   ConsultaDatos.API/personas_api.db
   ```
3. **Inicia el API nuevamente**
4. Los 3 registros de prueba se crearán automáticamente

## 📝 Validaciones del Sistema

### Al Crear Persona:
- ✅ CI es requerido
- ✅ Nombre es requerido
- ✅ Apellido es requerido
- ✅ CI debe ser único (no puede haber duplicados)

### Al Realizar Transferencia:
- ✅ CI Origen es requerido
- ✅ CI Destino es requerido
- ✅ Monto debe ser mayor a 0
- ✅ No se puede transferir a la misma persona
- ✅ Ambas personas deben existir en la base de datos

## 🎯 Casos de Prueba Completos

### Caso 1: Flujo Completo Exitoso
1. Buscar persona existente (12345678) ✅
2. Crear nueva persona (55667788) ✅
3. Buscar la persona recién creada ✅
4. Realizar transferencia entre ellas ✅
5. Verificar que la transferencia se guardó ✅

### Caso 2: Validaciones
1. Intentar buscar CI vacío → Error ❌
2. Intentar crear persona sin nombre → Error ❌
3. Intentar crear persona con CI duplicado → Error ❌
4. Intentar transferencia con monto 0 → Error ❌
5. Intentar transferencia a mismo CI → Error ❌

### Caso 3: Integración API
1. Crear persona desde WinForms ✅
2. Verificar en Swagger que existe ✅
3. Crear transferencia desde WinForms ✅
4. Verificar en Swagger que se guardó ✅

## 🔍 Ver Datos en la Base de Datos

Si quieres ver los datos directamente en SQLite:

1. Descarga **DB Browser for SQLite**: https://sqlitebrowser.org/
2. Abre el archivo `ConsultaDatos.API/personas_api.db`
3. Ve a la pestaña **Browse Data**
4. Selecciona la tabla **Personas** o **Transferencias**
5. Verás todos los registros

## 📊 Resumen

- **3 personas** de prueba insertadas automáticamente
- **CIs de prueba:** 12345678, 87654321, 11223344
- **Base de datos:** SQLite (personas_api.db)
- **Acceso:** WinForms, Swagger UI, o directamente con DB Browser

¡Listo para probar! 🚀
