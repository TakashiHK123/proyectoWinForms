using System;
using System.Windows.Forms;
using ConsultaDatos.HttpClients;
using ConsultaDatos.Models;

namespace ConsultaDatos.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthApiClient _authApiClient;
        public string? Token { get; private set; }
        public string? Username { get; private set; }

        public LoginForm(AuthApiClient authApiClient)
        {
            _authApiClient = authApiClient;
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;

                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Por favor ingrese usuario y contraseña", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                btnLogin.Enabled = false;
                btnLogin.Text = "Iniciando sesión...";

                var loginRequest = new LoginRequest
                {
                    Username = username,
                    Password = password
                };

                var response = await _authApiClient.LoginAsync(loginRequest);

                if (response != null)
                {
                    Token = response.Token;
                    Username = response.Username;
                    
                    MessageBox.Show($"Bienvenido {response.Username}!\nRol: {response.Rol}", 
                        "Login Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos", "Error de Login",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al conectar: {ex.Message}\n\nAsegúrate de que el API esté corriendo.", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Iniciar Sesión";
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }
    }
}
