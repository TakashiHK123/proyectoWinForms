using System;
using System.Drawing;
using System.Windows.Forms;

namespace ConsultaDatos.Forms
{
    partial class CrearPersonaForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtCI;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtEmail;
        private TextBox txtTelefono;
        private TextBox txtDireccion;
        private Button btnGuardar;
        private Button btnCancelar;
        private Label lblCI;
        private Label lblNombre;
        private Label lblApellido;
        private Label lblEmail;
        private Label lblTelefono;
        private Label lblDireccion;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtCI = new TextBox();
            this.txtNombre = new TextBox();
            this.txtApellido = new TextBox();
            this.txtEmail = new TextBox();
            this.txtTelefono = new TextBox();
            this.txtDireccion = new TextBox();
            this.btnGuardar = new Button();
            this.btnCancelar = new Button();
            this.lblCI = new Label();
            this.lblNombre = new Label();
            this.lblApellido = new Label();
            this.lblEmail = new Label();
            this.lblTelefono = new Label();
            this.lblDireccion = new Label();
            this.SuspendLayout();

            int yPos = 20;
            int spacing = 40;

            this.lblCI.Location = new Point(20, yPos);
            this.lblCI.Size = new Size(80, 23);
            this.lblCI.Text = "CI:";
            this.txtCI.Location = new Point(110, yPos);
            this.txtCI.Size = new Size(250, 23);

            yPos += spacing;
            this.lblNombre.Location = new Point(20, yPos);
            this.lblNombre.Size = new Size(80, 23);
            this.lblNombre.Text = "Nombre:";
            this.txtNombre.Location = new Point(110, yPos);
            this.txtNombre.Size = new Size(250, 23);

            yPos += spacing;
            this.lblApellido.Location = new Point(20, yPos);
            this.lblApellido.Size = new Size(80, 23);
            this.lblApellido.Text = "Apellido:";
            this.txtApellido.Location = new Point(110, yPos);
            this.txtApellido.Size = new Size(250, 23);

            yPos += spacing;
            this.lblEmail.Location = new Point(20, yPos);
            this.lblEmail.Size = new Size(80, 23);
            this.lblEmail.Text = "Email:";
            this.txtEmail.Location = new Point(110, yPos);
            this.txtEmail.Size = new Size(250, 23);

            yPos += spacing;
            this.lblTelefono.Location = new Point(20, yPos);
            this.lblTelefono.Size = new Size(80, 23);
            this.lblTelefono.Text = "Teléfono:";
            this.txtTelefono.Location = new Point(110, yPos);
            this.txtTelefono.Size = new Size(250, 23);

            yPos += spacing;
            this.lblDireccion.Location = new Point(20, yPos);
            this.lblDireccion.Size = new Size(80, 23);
            this.lblDireccion.Text = "Dirección:";
            this.txtDireccion.Location = new Point(110, yPos);
            this.txtDireccion.Size = new Size(250, 23);

            yPos += spacing + 10;
            this.btnGuardar.Location = new Point(110, yPos);
            this.btnGuardar.Size = new Size(100, 30);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new EventHandler(this.btnGuardar_Click);

            this.btnCancelar.Location = new Point(220, yPos);
            this.btnCancelar.Size = new Size(100, 30);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Click += new EventHandler(this.btnCancelar_Click);

            this.ClientSize = new Size(400, yPos + 60);
            this.Controls.Add(this.lblCI);
            this.Controls.Add(this.txtCI);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblApellido);
            this.Controls.Add(this.txtApellido);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.lblDireccion);
            this.Controls.Add(this.txtDireccion);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnCancelar);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Crear Persona";
            this.ResumeLayout(false);
        }
    }
}
