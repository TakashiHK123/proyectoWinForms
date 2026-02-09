using System;
using System.Drawing;
using System.Windows.Forms;

namespace ConsultaDatos.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtCI;
        private Button btnBuscar;
        private Button btnLimpiar;
        private Button btnCrearPersona;
        private Button btnTransferencia;
        private Label lblCI;
        private Label lblNombre;
        private Label lblApellido;
        private Label lblEmail;
        private Label lblTelefono;
        private Label lblDireccion;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtEmail;
        private TextBox txtTelefono;
        private TextBox txtDireccion;
        private GroupBox grpBusqueda;
        private GroupBox grpDatos;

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
            this.btnBuscar = new Button();
            this.btnLimpiar = new Button();
            this.btnCrearPersona = new Button();
            this.btnTransferencia = new Button();
            this.lblCI = new Label();
            this.lblNombre = new Label();
            this.lblApellido = new Label();
            this.lblEmail = new Label();
            this.lblTelefono = new Label();
            this.lblDireccion = new Label();
            this.txtNombre = new TextBox();
            this.txtApellido = new TextBox();
            this.txtEmail = new TextBox();
            this.txtTelefono = new TextBox();
            this.txtDireccion = new TextBox();
            this.grpBusqueda = new GroupBox();
            this.grpDatos = new GroupBox();
            this.grpBusqueda.SuspendLayout();
            this.grpDatos.SuspendLayout();
            this.SuspendLayout();

            // grpBusqueda
            this.grpBusqueda.Controls.Add(this.lblCI);
            this.grpBusqueda.Controls.Add(this.txtCI);
            this.grpBusqueda.Controls.Add(this.btnBuscar);
            this.grpBusqueda.Controls.Add(this.btnLimpiar);
            this.grpBusqueda.Controls.Add(this.btnCrearPersona);
            this.grpBusqueda.Controls.Add(this.btnTransferencia);
            this.grpBusqueda.Location = new Point(12, 12);
            this.grpBusqueda.Name = "grpBusqueda";
            this.grpBusqueda.Size = new Size(460, 120);
            this.grpBusqueda.TabIndex = 0;
            this.grpBusqueda.TabStop = false;
            this.grpBusqueda.Text = "Búsqueda (API)";

            // lblCI
            this.lblCI.AutoSize = true;
            this.lblCI.Location = new Point(20, 30);
            this.lblCI.Name = "lblCI";
            this.lblCI.Size = new Size(25, 15);
            this.lblCI.TabIndex = 0;
            this.lblCI.Text = "CI:";

            // txtCI
            this.txtCI.Location = new Point(80, 27);
            this.txtCI.Name = "txtCI";
            this.txtCI.Size = new Size(150, 23);
            this.txtCI.TabIndex = 1;

            // btnBuscar
            this.btnBuscar.Location = new Point(250, 25);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new Size(90, 27);
            this.btnBuscar.TabIndex = 2;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new EventHandler(this.btnBuscar_Click);

            // btnLimpiar
            this.btnLimpiar.Location = new Point(350, 25);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new Size(90, 27);
            this.btnLimpiar.TabIndex = 3;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new EventHandler(this.btnLimpiar_Click);

            // btnCrearPersona
            this.btnCrearPersona.Location = new Point(80, 70);
            this.btnCrearPersona.Name = "btnCrearPersona";
            this.btnCrearPersona.Size = new Size(150, 30);
            this.btnCrearPersona.TabIndex = 4;
            this.btnCrearPersona.Text = "Crear Persona (API)";
            this.btnCrearPersona.UseVisualStyleBackColor = true;
            this.btnCrearPersona.Click += new EventHandler(this.btnCrearPersona_Click);

            // btnTransferencia
            this.btnTransferencia.Location = new Point(250, 70);
            this.btnTransferencia.Name = "btnTransferencia";
            this.btnTransferencia.Size = new Size(150, 30);
            this.btnTransferencia.TabIndex = 5;
            this.btnTransferencia.Text = "Transferencia (API)";
            this.btnTransferencia.UseVisualStyleBackColor = true;
            this.btnTransferencia.Click += new EventHandler(this.btnTransferencia_Click);

            // grpDatos
            this.grpDatos.Controls.Add(this.lblNombre);
            this.grpDatos.Controls.Add(this.txtNombre);
            this.grpDatos.Controls.Add(this.lblApellido);
            this.grpDatos.Controls.Add(this.txtApellido);
            this.grpDatos.Controls.Add(this.lblEmail);
            this.grpDatos.Controls.Add(this.txtEmail);
            this.grpDatos.Controls.Add(this.lblTelefono);
            this.grpDatos.Controls.Add(this.txtTelefono);
            this.grpDatos.Controls.Add(this.lblDireccion);
            this.grpDatos.Controls.Add(this.txtDireccion);
            this.grpDatos.Location = new Point(12, 145);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new Size(460, 220);
            this.grpDatos.TabIndex = 1;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos Personales";

            // lblNombre
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new Point(20, 35);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new Size(54, 15);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre:";

            // txtNombre
            this.txtNombre.Location = new Point(100, 32);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.ReadOnly = true;
            this.txtNombre.Size = new Size(340, 23);
            this.txtNombre.TabIndex = 1;

            // lblApellido
            this.lblApellido.AutoSize = true;
            this.lblApellido.Location = new Point(20, 70);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Size = new Size(54, 15);
            this.lblApellido.TabIndex = 2;
            this.lblApellido.Text = "Apellido:";

            // txtApellido
            this.txtApellido.Location = new Point(100, 67);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.ReadOnly = true;
            this.txtApellido.Size = new Size(340, 23);
            this.txtApellido.TabIndex = 3;

            // lblEmail
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new Point(20, 105);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new Size(39, 15);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "Email:";

            // txtEmail
            this.txtEmail.Location = new Point(100, 102);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.ReadOnly = true;
            this.txtEmail.Size = new Size(340, 23);
            this.txtEmail.TabIndex = 5;

            // lblTelefono
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new Point(20, 140);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new Size(58, 15);
            this.lblTelefono.TabIndex = 6;
            this.lblTelefono.Text = "Teléfono:";

            // txtTelefono
            this.txtTelefono.Location = new Point(100, 137);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.ReadOnly = true;
            this.txtTelefono.Size = new Size(340, 23);
            this.txtTelefono.TabIndex = 7;

            // lblDireccion
            this.lblDireccion.AutoSize = true;
            this.lblDireccion.Location = new Point(20, 175);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.Size = new Size(60, 15);
            this.lblDireccion.TabIndex = 8;
            this.lblDireccion.Text = "Dirección:";

            // txtDireccion
            this.txtDireccion.Location = new Point(100, 172);
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.ReadOnly = true;
            this.txtDireccion.Size = new Size(340, 23);
            this.txtDireccion.TabIndex = 9;

            // MainForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(484, 380);
            this.Controls.Add(this.grpBusqueda);
            this.Controls.Add(this.grpDatos);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Consulta de Datos Personales";
            this.grpBusqueda.ResumeLayout(false);
            this.grpBusqueda.PerformLayout();
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
