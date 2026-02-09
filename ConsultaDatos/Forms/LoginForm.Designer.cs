using System;
using System.Drawing;
using System.Windows.Forms;

namespace ConsultaDatos.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnCancelar;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblTitulo;
        private Panel panelInfo;
        private Label lblInfo;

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
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.btnCancelar = new Button();
            this.lblUsername = new Label();
            this.lblPassword = new Label();
            this.lblTitulo = new Label();
            this.panelInfo = new Panel();
            this.lblInfo = new Label();
            this.panelInfo.SuspendLayout();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitulo.Location = new Point(20, 20);
            this.lblTitulo.Size = new Size(360, 35);
            this.lblTitulo.Text = "Iniciar Sesión";
            this.lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            // panelInfo
            this.panelInfo.BackColor = Color.LightYellow;
            this.panelInfo.BorderStyle = BorderStyle.FixedSingle;
            this.panelInfo.Controls.Add(this.lblInfo);
            this.panelInfo.Location = new Point(20, 65);
            this.panelInfo.Size = new Size(360, 80);

            // lblInfo
            this.lblInfo.Location = new Point(10, 10);
            this.lblInfo.Size = new Size(340, 60);
            this.lblInfo.Text = "Usuarios de prueba:\n" +
                               "• admin / admin123 (Administrador)\n" +
                               "• usuario / user123 (Usuario)";

            // lblUsername
            this.lblUsername.Location = new Point(20, 165);
            this.lblUsername.Size = new Size(80, 23);
            this.lblUsername.Text = "Usuario:";

            // txtUsername
            this.txtUsername.Location = new Point(110, 162);
            this.txtUsername.Size = new Size(270, 23);
            this.txtUsername.TabIndex = 0;

            // lblPassword
            this.lblPassword.Location = new Point(20, 205);
            this.lblPassword.Size = new Size(80, 23);
            this.lblPassword.Text = "Contraseña:";

            // txtPassword
            this.txtPassword.Location = new Point(110, 202);
            this.txtPassword.Size = new Size(270, 23);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.KeyPress += new KeyPressEventHandler(this.txtPassword_KeyPress);

            // btnLogin
            this.btnLogin.Location = new Point(110, 250);
            this.btnLogin.Size = new Size(130, 35);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "Iniciar Sesión";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);

            // btnCancelar
            this.btnCancelar.Location = new Point(250, 250);
            this.btnCancelar.Size = new Size(130, 35);
            this.btnCancelar.TabIndex = 3;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new EventHandler(this.btnCancelar_Click);

            // LoginForm
            this.ClientSize = new Size(400, 310);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.panelInfo);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnCancelar);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Login - Consulta de Datos";
            this.panelInfo.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
