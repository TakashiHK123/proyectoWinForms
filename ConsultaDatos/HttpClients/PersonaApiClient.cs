using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using ConsultaDatos.Interfaces;
using ConsultaDatos.Models;

namespace ConsultaDatos.HttpClients
{
    public class PersonaApiClient : IPersonaApiClient
    {
        private readonly HttpClient _httpClient;

        public PersonaApiClient(string baseUrl = "http://localhost:5000")
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(baseUrl)
            };
        }

        public void SetAuthToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<Persona?> ConsultarPorCIAsync(string ci)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/personas/{ci}");
                
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<Persona>();
                }
                
                return null;
            }
            catch
            {
                throw new Exception("Error al conectar con el API");
            }
        }

        public async Task<Persona> CrearPersonaAsync(PersonaDto personaDto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/personas", personaDto);
                response.EnsureSuccessStatusCode();
                
                return await response.Content.ReadFromJsonAsync<Persona>() 
                    ?? throw new Exception("Error al crear persona");
            }
            catch (HttpRequestException)
            {
                throw new Exception("Error al conectar con el API");
            }
        }

        public async Task<IEnumerable<Persona>> ObtenerTodasAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<IEnumerable<Persona>>("/api/personas") 
                    ?? new List<Persona>();
            }
            catch
            {
                throw new Exception("Error al conectar con el API");
            }
        }
    }
}
