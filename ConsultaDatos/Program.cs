using System;
using System.Windows.Forms;
using ConsultaDatos.Forms;
using ConsultaDatos.HttpClients;
using ConsultaDatos.Interfaces;

namespace ConsultaDatos
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Configuración del API
            string apiBaseUrl = "http://localhost:5000";
            
            // Crear clientes HTTP
            var authApiClient = new AuthApiClient(apiBaseUrl);
            var personaApiClient = new PersonaApiClient(apiBaseUrl);
            var transferenciaApiClient = new TransferenciaApiClient(apiBaseUrl);

            // Mostrar formulario de login
            using (var loginForm = new LoginForm(authApiClient))
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // Login exitoso - configurar token en los clientes
                    string token = loginForm.Token!;
                    personaApiClient.SetAuthToken(token);
                    transferenciaApiClient.SetAuthToken(token);

                    // Abrir aplicación principal
                    Application.Run(new MainForm(personaApiClient, transferenciaApiClient, loginForm.Username!));
                }
                else
                {
                    // Usuario canceló el login
                    MessageBox.Show("Debe iniciar sesión para usar la aplicación", "Login Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
