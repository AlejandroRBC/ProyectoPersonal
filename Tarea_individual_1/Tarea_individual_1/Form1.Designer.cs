namespace Tarea_individual_1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pictureBoxImagen = new PictureBox();
            btnAbrir = new Button();
            txtNombreTextura = new TextBox();
            btnAprender = new Button();
            listBoxTexturas = new ListBox();
            btnClasificar = new Button();
            btnLimpiar = new Button();
            numericVentana = new NumericUpDown();
            lblPixelRGB = new Label();
            lblInstruccion = new Label();
            lblVentana = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxImagen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericVentana).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxImagen
            // 
            pictureBoxImagen.BorderStyle = BorderStyle.Fixed3D;
            pictureBoxImagen.Location = new Point(12, 12);
            pictureBoxImagen.Name = "pictureBoxImagen";
            pictureBoxImagen.Size = new Size(540, 480);
            pictureBoxImagen.TabIndex = 0;
            pictureBoxImagen.TabStop = false;
            pictureBoxImagen.MouseClick += pictureBoxImagen_MouseClick;
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(570, 12);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(140, 30);
            btnAbrir.TabIndex = 1;
            btnAbrir.Text = "Abrir imagen";
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // lblInstruccion
            // 
            lblInstruccion.Location = new Point(570, 55);
            lblInstruccion.Name = "lblInstruccion";
            lblInstruccion.Size = new Size(200, 30);
            lblInstruccion.TabIndex = 2;
            lblInstruccion.Text = "1. Haz clic en una zona de la imagen";
            // 
            // txtNombreTextura
            // 
            txtNombreTextura.Location = new Point(570, 88);
            txtNombreTextura.Name = "txtNombreTextura";
            txtNombreTextura.PlaceholderText = "ej: cesped, tierra, cemento";
            txtNombreTextura.Size = new Size(140, 23);
            txtNombreTextura.TabIndex = 3;
            // 
            // btnAprender
            // 
            btnAprender.Location = new Point(570, 117);
            btnAprender.Name = "btnAprender";
            btnAprender.Size = new Size(140, 30);
            btnAprender.TabIndex = 4;
            btnAprender.Text = "Aprender textura";
            btnAprender.UseVisualStyleBackColor = true;
            btnAprender.Click += btnAprender_Click;
            // 
            // lblPixelRGB
            // 
            lblPixelRGB.Location = new Point(570, 160);
            lblPixelRGB.Name = "lblPixelRGB";
            lblPixelRGB.Size = new Size(200, 20);
            lblPixelRGB.TabIndex = 5;
            lblPixelRGB.Text = "Haz clic en la imagen";
            // 
            // listBoxTexturas
            // 
            listBoxTexturas.FormattingEnabled = true;
            listBoxTexturas.ItemHeight = 15;
            listBoxTexturas.Location = new Point(570, 195);
            listBoxTexturas.Name = "listBoxTexturas";
            listBoxTexturas.Size = new Size(200, 94);
            listBoxTexturas.TabIndex = 6;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(570, 295);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(95, 25);
            btnLimpiar.TabIndex = 7;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // lblVentana
            // 
            lblVentana.Location = new Point(570, 340);
            lblVentana.Name = "lblVentana";
            lblVentana.Size = new Size(90, 23);
            lblVentana.TabIndex = 8;
            lblVentana.Text = "Tamano ventana:";
            // 
            // numericVentana
            // 
            numericVentana.Location = new Point(660, 338);
            numericVentana.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            numericVentana.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numericVentana.Value = new decimal(new int[] { 10, 0, 0, 0 });
            numericVentana.Name = "numericVentana";
            numericVentana.Size = new Size(50, 23);
            numericVentana.TabIndex = 9;
            numericVentana.ValueChanged += numericVentana_ValueChanged;
            // 
            // btnClasificar
            // 
            btnClasificar.Location = new Point(570, 380);
            btnClasificar.Name = "btnClasificar";
            btnClasificar.Size = new Size(140, 35);
            btnClasificar.TabIndex = 10;
            btnClasificar.Text = "Clasificar texturas";
            btnClasificar.UseVisualStyleBackColor = true;
            btnClasificar.Click += btnClasificar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 510);
            Controls.Add(btnClasificar);
            Controls.Add(numericVentana);
            Controls.Add(lblVentana);
            Controls.Add(btnLimpiar);
            Controls.Add(listBoxTexturas);
            Controls.Add(lblPixelRGB);
            Controls.Add(btnAprender);
            Controls.Add(txtNombreTextura);
            Controls.Add(lblInstruccion);
            Controls.Add(btnAbrir);
            Controls.Add(pictureBoxImagen);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Clasificador de texturas";
            ((System.ComponentModel.ISupportInitialize)pictureBoxImagen).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericVentana).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private PictureBox pictureBoxImagen;
        private Button btnAbrir;
        private TextBox txtNombreTextura;
        private Button btnAprender;
        private ListBox listBoxTexturas;
        private Button btnClasificar;
        private Button btnLimpiar;
        private NumericUpDown numericVentana;
        private Label lblPixelRGB;
        private Label lblInstruccion;
        private Label lblVentana;
    }
}
