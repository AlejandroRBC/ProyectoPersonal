namespace Tarea_individual_2
{
    public partial class Form1 : Form
    {
        private Bitmap? imagenOriginal;
        private Bitmap? imagenResultado;
        private int tamanioFiltro = 3;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialogo = new();
            dialogo.Filter = "Imágenes|*.bmp;*.jpg;*.jpeg;*.png;*.gif";
            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                imagenOriginal = new Bitmap(dialogo.FileName);
                pictureBoxOriginal.Image = imagenOriginal;
                pictureBoxOriginal.SizeMode = PictureBoxSizeMode.Zoom;
                pictureBoxResultado.Image = null;
                btnGuardar.Enabled = false;
            }
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            if (imagenOriginal == null)
            {
                MessageBox.Show("Abre una imagen primero.");
                return;
            }

            Cursor = Cursors.WaitCursor;
            Application.DoEvents();

            int ancho = imagenOriginal.Width;
            int alto = imagenOriginal.Height;
            imagenResultado = new Bitmap(ancho, alto);
            int radio = tamanioFiltro / 2;
            int areaVentana = tamanioFiltro * tamanioFiltro;

            for (int x = 0; x < ancho; x++)
                for (int y = 0; y < alto; y++)
                {
                    int sumaR = 0, sumaG = 0, sumaB = 0;

                    for (int i = -radio; i <= radio; i++)
                        for (int j = -radio; j <= radio; j++)
                        {
                            int px = Math.Clamp(x + i, 0, ancho - 1);
                            int py = Math.Clamp(y + j, 0, alto - 1);
                            Color c = imagenOriginal.GetPixel(px, py);
                            sumaR += c.R;
                            sumaG += c.G;
                            sumaB += c.B;
                        }

                    int promedioR = sumaR / areaVentana;
                    int promedioG = sumaG / areaVentana;
                    int promedioB = sumaB / areaVentana;

                    imagenResultado.SetPixel(x, y, Color.FromArgb(promedioR, promedioG, promedioB));
                }

            pictureBoxResultado.Image = imagenResultado;
            pictureBoxResultado.SizeMode = PictureBoxSizeMode.Zoom;
            btnGuardar.Enabled = true;
            Cursor = Cursors.Default;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (imagenResultado == null) return;

            using SaveFileDialog dialogo = new();
            dialogo.Filter = "PNG|*.png|JPEG|*.jpg|BMP|*.bmp";
            dialogo.FileName = "imagen_suavizada.png";
            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                imagenResultado.Save(dialogo.FileName);
                MessageBox.Show("Imagen guardada correctamente.");
            }
        }

        private void numericTamanio_ValueChanged(object sender, EventArgs e)
        {
            tamanioFiltro = (int)numericTamanio.Value;
            if (tamanioFiltro % 2 == 0)
            {
                tamanioFiltro++;
                numericTamanio.Value = tamanioFiltro;
            }
        }
    }
}
