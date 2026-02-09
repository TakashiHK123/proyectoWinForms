"""
Cliente Python para consumir el API de Consulta de Personas
Requiere: pip install requests
"""

import requests
import json

API_URL = "http://localhost:5000/api"

class PersonaApiClient:
    def __init__(self, base_url=API_URL):
        self.base_url = base_url
        self.session = requests.Session()
        self.session.headers.update({'Content-Type': 'application/json'})
    
    def consultar_persona(self, ci):
        """Consulta una persona por CI"""
        try:
            response = self.session.get(f"{self.base_url}/personas/{ci}")
            
            if response.status_code == 200:
                return response.json()
            elif response.status_code == 404:
                print(f"Persona con CI {ci} no encontrada")
                return None
            else:
                print(f"Error: {response.status_code}")
                return None
        except requests.exceptions.RequestException as e:
            print(f"Error de conexión: {e}")
            return None
    
    def crear_persona(self, ci, nombre, apellido, email="", telefono="", direccion=""):
        """Crea una nueva persona"""
        persona_dto = {
            "ci": ci,
            "nombre": nombre,
            "apellido": apellido,
            "email": email,
            "telefono": telefono,
            "direccion": direccion
        }
        
        try:
            response = self.session.post(
                f"{self.base_url}/personas",
                json=persona_dto
            )
            
            if response.status_code == 201:
                return response.json()
            else:
                error = response.json()
                print(f"Error: {error.get('mensaje', 'Error desconocido')}")
                return None
        except requests.exceptions.RequestException as e:
            print(f"Error de conexión: {e}")
            return None
    
    def listar_personas(self):
        """Lista todas las personas"""
        try:
            response = self.session.get(f"{self.base_url}/personas")
            
            if response.status_code == 200:
                return response.json()
            else:
                print(f"Error: {response.status_code}")
                return []
        except requests.exceptions.RequestException as e:
            print(f"Error de conexión: {e}")
            return []
    
    def realizar_transferencia(self, ci_origen, ci_destino, monto, concepto=""):
        """Realiza una transferencia"""
        transferencia_dto = {
            "ciOrigen": ci_origen,
            "ciDestino": ci_destino,
            "monto": monto,
            "concepto": concepto
        }
        
        try:
            response = self.session.post(
                f"{self.base_url}/transferencias",
                json=transferencia_dto
            )
            
            if response.status_code == 201:
                return response.json()
            else:
                error = response.json()
                print(f"Error: {error.get('mensaje', 'Error desconocido')}")
                return None
        except requests.exceptions.RequestException as e:
            print(f"Error de conexión: {e}")
            return None
    
    def obtener_transferencias_persona(self, ci):
        """Obtiene las transferencias de una persona"""
        try:
            response = self.session.get(f"{self.base_url}/transferencias/persona/{ci}")
            
            if response.status_code == 200:
                return response.json()
            else:
                print(f"Error: {response.status_code}")
                return []
        except requests.exceptions.RequestException as e:
            print(f"Error de conexión: {e}")
            return []


def main():
    """Ejemplo de uso del cliente"""
    client = PersonaApiClient()
    
    print("=== Cliente Python - API de Personas ===\n")
    
    # 1. Consultar persona existente
    print("1. Consultando persona con CI 12345678...")
    persona = client.consultar_persona("12345678")
    if persona:
        print(f"   Encontrada: {persona['nombre']} {persona['apellido']}")
        print(f"   Email: {persona['email']}\n")
    
    # 2. Crear nueva persona
    print("2. Creando nueva persona...")
    nueva_persona = client.crear_persona(
        ci="55667788",
        nombre="Ana",
        apellido="López",
        email="ana.lopez@email.com",
        telefono="099888777",
        direccion="Calle Nueva 456"
    )
    if nueva_persona:
        print(f"   Persona creada con ID: {nueva_persona['id']}\n")
    
    # 3. Listar todas las personas
    print("3. Listando todas las personas...")
    personas = client.listar_personas()
    print(f"   Total de personas: {len(personas)}")
    for p in personas:
        print(f"   - {p['ci']}: {p['nombre']} {p['apellido']}")
    print()
    
    # 4. Realizar transferencia
    print("4. Realizando transferencia...")
    transferencia = client.realizar_transferencia(
        ci_origen="12345678",
        ci_destino="87654321",
        monto=500.00,
        concepto="Pago de servicios"
    )
    if transferencia:
        print(f"   Transferencia realizada con ID: {transferencia['id']}")
        print(f"   Estado: {transferencia['estado']}\n")
    
    # 5. Consultar transferencias de una persona
    print("5. Consultando transferencias de CI 12345678...")
    transferencias = client.obtener_transferencias_persona("12345678")
    print(f"   Total de transferencias: {len(transferencias)}")
    for t in transferencias:
        print(f"   - ID {t['id']}: ${t['monto']} - {t['concepto']}")


if __name__ == "__main__":
    main()
