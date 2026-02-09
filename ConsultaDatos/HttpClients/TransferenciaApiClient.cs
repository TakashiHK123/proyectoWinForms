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
    public class TransferenciaApiClient : ITransferenciaApiClient
    {
        private readonly HttpClient _httpClient;

        public TransferenciaApiClient(string baseUrl = "http://localhost:5000")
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

        public async Task<Transferencia> RealizarTransferenciaAsync(TransferenciaDto transferenciaDto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/transferencias", transferenciaDto);
                response.EnsureSuccessStatusCode();
                
                return await response.Content.ReadFromJsonAsync<Transferencia>() 
                    ?? throw new Exception("Error al realizar transferencia");
            }
            catch (HttpRequestException)
            {
                throw new Exception("Error al conectar con el API");
            }
        }

        public async Task<IEnumerable<Transferencia>> ObtenerPorPersonaAsync(string ci)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<IEnumerable<Transferencia>>($"/api/transferencias/persona/{ci}") 
                    ?? new List<Transferencia>();
            }
            catch
            {
                throw new Exception("Error al conectar con el API");
            }
        }
    }
}
