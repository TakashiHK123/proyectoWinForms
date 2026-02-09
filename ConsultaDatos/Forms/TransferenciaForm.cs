using ConsultaDatos.Interfaces;
using ConsultaDatos.Models;
using System;
using System.Windows.Forms;

namespace ConsultaDatos.Forms
{
    public partial class TransferenciaForm : Form
    {
        private readonly ITransferenciaApiClient _transferenciaApiClient;

        public TransferenciaForm(ITransferenciaApiClient transferenciaApiClient)
        {
            _transferenciaApiClient = transferenciaApiClient;
            InitializeComponent();
        }

        private async void btnTransferir_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarCampos())
                    return;

                var transferenciaDto = new TransferenciaDto
                {
                    CIOrigen = txtCIOrigen.Text.Trim(),
                    CIDestino = txtCIDestino.Text.Trim(),
                    Monto = decimal.Parse(txtMonto.Text.Trim()),
                    Concepto = txtConcepto.Text.Trim()
                };

                btnTransferir.Enabled = false;
                var transferencia = await _transferenciaApiClient.RealizarTransferenciaAsync(transferenciaDto);

                MessageBox.Show($"Transferencia realizada exitosamente\nID: {transferencia.Id}", 
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnTransferir.Enabled = true;
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtCIOrigen.Text))
            {
                MessageBox.Show("El CI de origen es requerido", "Validación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCIDestino.Text))
            {
                MessageBox.Show("El CI de destino es requerido", "Validación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtMonto.Text, out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Ingrese un monto válido mayor a cero", "Validación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
