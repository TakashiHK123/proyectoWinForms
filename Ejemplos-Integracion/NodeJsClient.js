/**
 * Cliente Node.js para consumir el API de Consulta de Personas
 * Requiere: npm install axios
 */

const axios = require('axios');

const API_URL = 'http://localhost:5000/api';

class PersonaApiClient {
    constructor(baseUrl = API_URL) {
        this.client = axios.create({
            baseURL: baseUrl,
            headers: {
                'Content-Type': 'application/json'
            }
        });
    }

    async consultarPersona(ci) {
        try {
            const response = await this.client.get(`/personas/${ci}`);
            return response.data;
        } catch (error) {
            if (error.response?.status === 404) {
                console.log(`Persona con CI ${ci} no encontrada`);
                return null;
            }
            throw new Error(`Error al consultar persona: ${error.message}`);
        }
    }

    async crearPersona(personaDto) {
        try {
            const response = await this.client.post('/personas', personaDto);
            return response.data;
        } catch (error) {
            const mensaje = error.response?.data?.mensaje || error.message;
            throw new Error(`Error al crear persona: ${mensaje}`);
        }
    }

    async actualizarPersona(ci, personaDto) {
        try {
            const response = await this.client.put(`/personas/${ci}`, personaDto);
            return response.data;
        } catch (error) {
            const mensaje = error.response?.data?.mensaje || error.message;
            throw new Error(`Error al actualizar persona: ${mensaje}`);
        }
    }

    async listarPersonas() {
        try {
            const response = await this.client.get('/personas');
            return response.data;
        } catch (error) {
            throw new Error(`Error al listar personas: ${error.message}`);
        }
    }

    async realizarTransferencia(transferenciaDto) {
        try {
            const response = await this.client.post('/transferencias', transferenciaDto);
            return response.data;
        } catch (error) {
            const mensaje = error.response?.data?.mensaje || error.message;
            throw new Error(`Error al realizar transferencia: ${mensaje}`);
        }
    }

    async obtenerTransferenciasPersona(ci) {
        try {
            const response = await this.client.get(`/transferencias/persona/${ci}`);
            return response.data;
        } catch (error) {
            throw new Error(`Error al obtener transferencias: ${error.message}`);
        }
    }
}

// Ejemplo de uso
async function main() {
    const client = new PersonaApiClient();

    console.log('=== Cliente Node.js - API de Personas ===\n');

    try {
        // 1. Consultar persona existente
        console.log('1. Consultando persona con CI 12345678...');
        const persona = await client.consultarPersona('12345678');
        if (persona) {
            console.log(`   Encontrada: ${persona.nombre} ${persona.apellido}`);
            console.log(`   Email: ${persona.email}\n`);
        }

        // 2. Crear nueva persona
        console.log('2. Creando nueva persona...');
        const nuevaPersona = await client.crearPersona({
            ci: '44556677',
            nombre: 'Luis',
            apellido: 'García',
            email: 'luis.garcia@email.com',
            telefono: '099777888',
            direccion: 'Avenida Central 789'
        });
        console.log(`   Persona creada con ID: ${nuevaPersona.id}\n`);

        // 3. Listar todas las personas
        console.log('3. Listando todas las personas...');
        const personas = await client.listarPersonas();
        console.log(`   Total de personas: ${personas.length}`);
        personas.forEach(p => {
            console.log(`   - ${p.ci}: ${p.nombre} ${p.apellido}`);
        });
        console.log();

        // 4. Realizar transferencia
        console.log('4. Realizando transferencia...');
        const transferencia = await client.realizarTransferencia({
            ciOrigen: '12345678',
            ciDestino: '87654321',
            monto: 750.50,
            concepto: 'Pago de alquiler'
        });
        console.log(`   Transferencia realizada con ID: ${transferencia.id}`);
        console.log(`   Estado: ${transferencia.estado}\n`);

        // 5. Consultar transferencias de una persona
        console.log('5. Consultando transferencias de CI 12345678...');
        const transferencias = await client.obtenerTransferenciasPersona('12345678');
        console.log(`   Total de transferencias: ${transferencias.length}`);
        transferencias.forEach(t => {
            console.log(`   - ID ${t.id}: $${t.monto} - ${t.concepto}`);
        });

    } catch (error) {
        console.error('Error:', error.message);
    }
}

// Ejecutar si es el archivo principal
if (require.main === module) {
    main();
}

module.exports = PersonaApiClient;
