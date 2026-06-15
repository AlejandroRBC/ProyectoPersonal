namespace Tarea_individual_2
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
            pictureBoxOriginal = new PictureBox();
            pictureBoxResultado = new PictureBox();
            btnAbrir = new Button();
            btnAplicar = new Button();
            btnGuardar = new Button();
            numericTamanio = new NumericUpDown();
            lblTamanio = new Label();
            lblOriginal = new Label();
            lblResultado = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxResultado).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericTamanio).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxOriginal
            // 
            pictureBoxOriginal.BorderStyle = BorderStyle.Fixed3D;
            pictureBoxOriginal.Location = new Point(12, 40);
            pictureBoxOriginal.Name = "pictureBoxOriginal";
            pictureBoxOriginal.Size = new Size(360, 360);
            pictureBoxOriginal.TabIndex = 0;
            pictureBoxOriginal.TabStop = false;
            // 
            // pictureBoxResultado
            // 
            pictureBoxResultado.BorderStyle = BorderStyle.Fixed3D;
            pictureBoxResultado.Location = new Point(400, 40);
            pictureBoxResultado.Name = "pictureBoxResultado";
            pictureBoxResultado.Size = new Size(360, 360);
            pictureBoxResultado.TabIndex = 1;
            pictureBoxResultado.TabStop = false;
            // 
            // lblOriginal
            // 
            lblOriginal.Location = new Point(12, 15);
            lblOriginal.Name = "lblOriginal";
            lblOriginal.Size = new Size(100, 20);
            lblOriginal.TabIndex = 2;
            lblOriginal.Text = "Original";
            // 
            // lblResultado
            // 
            lblResultado.Location = new Point(400, 15);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(100, 20);
            lblResultado.TabIndex = 3;
            lblResultado.Text = "Suavizada";
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(12, 415);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(120, 30);
            btnAbrir.TabIndex = 4;
            btnAbrir.Text = "Abrir imagen";
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // lblTamanio
            // 
            lblTamanio.Location = new Point(150, 420);
            lblTamanio.Name = "lblTamanio";
            lblTamanio.Size = new Size(90, 20);
            lblTamanio.TabIndex = 5;
            lblTamanio.Text = "Tam. filtro:";
            // 
            // numericTamanio
            // 
            numericTamanio.Increment = new decimal(new int[] { 2, 0, 0, 0 });
            numericTamanio.Location = new Point(235, 418);
            numericTamanio.Maximum = new decimal(new int[] { 15, 0, 0, 0 });
            numericTamanio.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            numericTamanio.Name = "numericTamanio";
            numericTamanio.Size = new Size(50, 23);
            numericTamanio.TabIndex = 6;
            numericTamanio.Value = new decimal(new int[] { 3, 0, 0, 0 });
            numericTamanio.ValueChanged += numericTamanio_ValueChanged;
            // 
            // btnAplicar
            // 
            btnAplicar.Location = new Point(310, 415);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(140, 30);
            btnAplicar.TabIndex = 7;
            btnAplicar.Text = "Aplicar filtro suavizado";
            btnAplicar.UseVisualStyleBackColor = true;
            btnAplicar.Click += btnAplicar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Enabled = false;
            btnGuardar.Location = new Point(470, 415);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(120, 30);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "Guardar resultado";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 465);
            Controls.Add(btnGuardar);
            Controls.Add(btnAplicar);
            Controls.Add(numericTamanio);
            Controls.Add(lblTamanio);
            Controls.Add(btnAbrir);
            Controls.Add(lblResultado);
            Controls.Add(lblOriginal);
            Controls.Add(pictureBoxResultado);
            Controls.Add(pictureBoxOriginal);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Filtro de suavizado";
            ((System.ComponentModel.ISupportInitialize)pictureBoxOriginal).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxResultado).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericTamanio).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private PictureBox pictureBoxOriginal;
        private PictureBox pictureBoxResultado;
        private Button btnAbrir;
        private Button btnAplicar;
        private Button btnGuardar;
        private NumericUpDown numericTamanio;
        private Label lblTamanio;
        private Label lblOriginal;
        private Label lblResultado;
    }
}
