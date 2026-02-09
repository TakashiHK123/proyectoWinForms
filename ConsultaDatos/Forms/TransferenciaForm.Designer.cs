using System;
using System.Drawing;
using System.Windows.Forms;

namespace ConsultaDatos.Forms
{
    partial class TransferenciaForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtCIOrigen;
        private TextBox txtCIDestino;
        private TextBox txtMonto;
        private TextBox txtConcepto;
        private Button btnTransferir;
        private Button btnCancelar;
        private Label lblCIOrigen;
        private Label lblCIDestino;
        private Label lblMonto;
        private Label lblConcepto;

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
            this.txtCIOrigen = new TextBox();
            this.txtCIDestino = new TextBox();
            this.txtMonto = new TextBox();
            this.txtConcepto = new TextBox();
            this.btnTransferir = new Button();
            this.btnCancelar = new Button();
            this.lblCIOrigen = new Label();
            this.lblCIDestino = new Label();
            this.lblMonto = new Label();
            this.lblConcepto = new Label();
            this.SuspendLayout();

            this.lblCIOrigen.Location = new Point(20, 20);
            this.lblCIOrigen.Size = new Size(80, 23);
            this.lblCIOrigen.Text = "CI Origen:";
            this.txtCIOrigen.Location = new Point(110, 20);
            this.txtCIOrigen.Size = new Size(250, 23);

            this.lblCIDestino.Location = new Point(20, 60);
            this.lblCIDestino.Size = new Size(80, 23);
            this.lblCIDestino.Text = "CI Destino:";
            this.txtCIDestino.Location = new Point(110, 60);
            this.txtCIDestino.Size = new Size(250, 23);

            this.lblMonto.Location = new Point(20, 100);
            this.lblMonto.Size = new Size(80, 23);
            this.lblMonto.Text = "Monto:";
            this.txtMonto.Location = new Point(110, 100);
            this.txtMonto.Size = new Size(250, 23);

            this.lblConcepto.Location = new Point(20, 140);
            this.lblConcepto.Size = new Size(80, 23);
            this.lblConcepto.Text = "Concepto:";
            this.txtConcepto.Location = new Point(110, 140);
            this.txtConcepto.Size = new Size(250, 23);
            this.txtConcepto.Multiline = true;
            this.txtConcepto.Height = 60;

            this.btnTransferir.Location = new Point(110, 220);
            this.btnTransferir.Size = new Size(100, 30);
            this.btnTransferir.Text = "Transferir";
            this.btnTransferir.Click += new EventHandler(this.btnTransferir_Click);

            this.btnCancelar.Location = new Point(220, 220);
            this.btnCancelar.Size = new Size(100, 30);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Click += new EventHandler(this.btnCancelar_Click);

            this.ClientSize = new Size(400, 280);
            this.Controls.Add(this.lblCIOrigen);
            this.Controls.Add(this.txtCIOrigen);
            this.Controls.Add(this.lblCIDestino);
            this.Controls.Add(this.txtCIDestino);
            this.Controls.Add(this.lblMonto);
            this.Controls.Add(this.txtMonto);
            this.Controls.Add(this.lblConcepto);
            this.Controls.Add(this.txtConcepto);
            this.Controls.Add(this.btnTransferir);
            this.Controls.Add(this.btnCancelar);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Realizar Transferencia";
            this.ResumeLayout(false);
        }
    }
}
