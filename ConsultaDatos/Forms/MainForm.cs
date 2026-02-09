using ConsultaDatos.Interfaces;
using ConsultaDatos.Models;
using System;
using System.Windows.Forms;

namespace ConsultaDatos.Forms
{
    public partial class MainForm : Form
    {
        private readonly IPersonaApiClient _personaApiClient;
        private readonly ITransferenciaApiClient _transferenciaApiClient;
        private readonly string _username;

        public MainForm(
            IPersonaApiClient personaApiClient,
            ITransferenciaApiClient transferenciaApiClient,
            string username)
        {
            _personaApiClient = personaApiClient;
            _transferenciaApiClient = transferenciaApiClient;
            _username = username;
            InitializeComponent();
            
            // Mostrar usuario logueado en el título
            this.Text = $"Consulta de Datos Personales - Usuario: {_username}";
        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                string ci = txtCI.Text.Trim();

                if (string.IsNullOrWhiteSpace(ci))
                {
                    MessageBox.Show("Por favor ingrese un CI", "Advertencia", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                btnBuscar.Enabled = false;
                btnBuscar.Text = "Buscando...";

                var persona = await _personaApiClient.ConsultarPorCIAsync(ci);

                if (persona != null)
                {
                    MostrarDatos(persona);
                }
                else
                {
                    LimpiarDatos();
                    MessageBox.Show("No se encontró ninguna persona con ese CI", "Información", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnBuscar.Enabled = true;
                btnBuscar.Text = "Buscar";
            }
        }

        private void MostrarDatos(Persona persona)
        {
            txtNombre.Text = persona.Nombre;
            txtApellido.Text = persona.Apellido;
            txtEmail.Text = persona.Email;
            txtTelefono.Text = persona.Telefono;
            txtDireccion.Text = persona.Direccion;
        }

        private void LimpiarDatos()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtEmail.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCI.Clear();
            LimpiarDatos();
            txtCI.Focus();
        }

        private void btnCrearPersona_Click(object sender, EventArgs e)
        {
            var form = new CrearPersonaForm(_personaApiClient);
            form.ShowDialog();
        }

        private void btnTransferencia_Click(object sender, EventArgs e)
        {
            var form = new TransferenciaForm(_transferenciaApiClient);
            form.ShowDialog();
        }
    }
}
