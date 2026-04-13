namespace Vista
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtRutaXml;
        private System.Windows.Forms.Button btnCargarXml;
        private System.Windows.Forms.TreeView treeViewXml;
        private System.Windows.Forms.TextBox txtCarpetaSalida;
        private System.Windows.Forms.Button btnSeleccionarSalida;
        private System.Windows.Forms.ComboBox cmbOrigen;
        private System.Windows.Forms.Button btnPrevisualizar;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.Button btnComprimirZip;
        private System.Windows.Forms.Button btnComprimirRar;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ListBox lstArchivos;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtRutaXml = new System.Windows.Forms.TextBox();
            this.btnCargarXml = new System.Windows.Forms.Button();
            this.treeViewXml = new System.Windows.Forms.TreeView();
            this.txtCarpetaSalida = new System.Windows.Forms.TextBox();
            this.btnSeleccionarSalida = new System.Windows.Forms.Button();
            this.cmbOrigen = new System.Windows.Forms.ComboBox();
            this.btnPrevisualizar = new System.Windows.Forms.Button();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.btnComprimirZip = new System.Windows.Forms.Button();
            this.btnComprimirRar = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lstArchivos = new System.Windows.Forms.ListBox();
            this.SuspendLayout();

            // txtRutaXml
            this.txtRutaXml.Location = new System.Drawing.Point(12, 12);
            this.txtRutaXml.Size = new System.Drawing.Size(500, 22);

            // btnCargarXml
            this.btnCargarXml.Location = new System.Drawing.Point(520, 10);
            this.btnCargarXml.Size = new System.Drawing.Size(120, 25);
            this.btnCargarXml.Text = "Cargar XML";
            this.btnCargarXml.Click += new System.EventHandler(this.btnCargarXml_Click);

            // treeViewXml
            this.treeViewXml.Location = new System.Drawing.Point(12, 45);
            this.treeViewXml.Size = new System.Drawing.Size(400, 400);

            // txtCarpetaSalida
            this.txtCarpetaSalida.Location = new System.Drawing.Point(12, 460);
            this.txtCarpetaSalida.Size = new System.Drawing.Size(500, 22);

            // btnSeleccionarSalida
            this.btnSeleccionarSalida.Location = new System.Drawing.Point(520, 458);
            this.btnSeleccionarSalida.Size = new System.Drawing.Size(120, 25);
            this.btnSeleccionarSalida.Text = "Salida";
            this.btnSeleccionarSalida.Click += new System.EventHandler(this.btnSeleccionarSalida_Click);

            // cmbOrigen
            this.cmbOrigen.Location = new System.Drawing.Point(420, 50);
            this.cmbOrigen.Size = new System.Drawing.Size(220, 24);

            // btnPrevisualizar
            this.btnPrevisualizar.Location = new System.Drawing.Point(420, 90);
            this.btnPrevisualizar.Size = new System.Drawing.Size(220, 30);
            this.btnPrevisualizar.Text = "Previsualizar";
            this.btnPrevisualizar.Click += new System.EventHandler(this.btnPrevisualizar_Click);

            // btnGenerar
            this.btnGenerar.Location = new System.Drawing.Point(420, 130);
            this.btnGenerar.Size = new System.Drawing.Size(220, 30);
            this.btnGenerar.Text = "Generar XML";
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);

            // btnComprimirZip
            this.btnComprimirZip.Location = new System.Drawing.Point(420, 170);
            this.btnComprimirZip.Size = new System.Drawing.Size(220, 30);
            this.btnComprimirZip.Text = "Comprimir ZIP";
            this.btnComprimirZip.Click += new System.EventHandler(this.btnComprimirZip_Click);

            // btnComprimirRar
            this.btnComprimirRar.Location = new System.Drawing.Point(420, 210);
            this.btnComprimirRar.Size = new System.Drawing.Size(220, 30);
            this.btnComprimirRar.Text = "Comprimir RAR";
            this.btnComprimirRar.Click += new System.EventHandler(this.btnComprimirRar_Click);

            // lstArchivos
            this.lstArchivos.Location = new System.Drawing.Point(420, 250);
            this.lstArchivos.Size = new System.Drawing.Size(220, 195);

            // progressBar1
            this.progressBar1.Location = new System.Drawing.Point(12, 500);
            this.progressBar1.Size = new System.Drawing.Size(628, 20);

            // lblEstado
            this.lblEstado.Location = new System.Drawing.Point(12, 525);
            this.lblEstado.Size = new System.Drawing.Size(600, 20);
            this.lblEstado.Text = "Estado...";

            // FrmPrincipal
            this.ClientSize = new System.Drawing.Size(660, 560);
            this.Controls.Add(this.txtRutaXml);
            this.Controls.Add(this.btnCargarXml);
            this.Controls.Add(this.treeViewXml);
            this.Controls.Add(this.txtCarpetaSalida);
            this.Controls.Add(this.btnSeleccionarSalida);
            this.Controls.Add(this.cmbOrigen);
            this.Controls.Add(this.btnPrevisualizar);
            this.Controls.Add(this.btnGenerar);
            this.Controls.Add(this.btnComprimirZip);
            this.Controls.Add(this.btnComprimirRar);
            this.Controls.Add(this.lstArchivos);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.lblEstado);
            this.Text = "XML Splitter SAT";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}