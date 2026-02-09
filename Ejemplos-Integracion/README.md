# Ejemplos de Integración con el API

Esta carpeta contiene ejemplos de cómo diferentes tecnologías pueden consumir el API REST.

## 📁 Archivos

### 1. **WebClient.html**
Cliente web puro (HTML + JavaScript)
- Abre directamente en el navegador
- No requiere instalación
- Usa Fetch API nativa

**Uso:**
```bash
# Simplemente abre el archivo en tu navegador
start WebClient.html
```

### 2. **NodeJsClient.js**
Cliente Node.js con axios

**Instalación:**
```bash
npm install axios
```

**Uso:**
```bash
node NodeJsClient.js
```

### 3. **PythonClient.py**
Cliente Python con requests

**Instalación:**
```bash
pip install requests
```

**Uso:**
```bash
python PythonClient.py
```

## 🚀 Requisitos

Antes de ejecutar cualquier ejemplo, asegúrate de que el API esté corriendo:

```bash
cd ConsultaDatos.API
dotnet run
```

El API debe estar disponible en: http://localhost:5000

## 🔌 Cómo funciona

Todos los clientes hacen lo mismo pero en diferentes lenguajes:

1. **Consultar persona por CI** - GET /api/personas/{ci}
2. **Crear nueva persona** - POST /api/personas
3. **Listar todas las personas** - GET /api/personas
4. **Realizar transferencia** - POST /api/transferencias
5. **Consultar transferencias** - GET /api/transferencias/persona/{ci}

## 📡 Comunicación

```
Cliente (cualquier tecnología)
    ↓ HTTP Request (JSON)
    ↓
API REST (C# .NET)
    ↓ Procesa
    ↓
Base de Datos (SQLite)
    ↑
API REST
    ↑ HTTP Response (JSON)
    ↑
Cliente
```

## 🌐 Otros Clientes Posibles

- **Mobile**: Xamarin, MAUI, Flutter, React Native
- **Desktop**: WPF, Avalonia, Electron
- **Backend**: Java, PHP, Ruby, Go
- **BI Tools**: Power BI, Tableau
- **Automation**: PowerShell, Bash scripts
