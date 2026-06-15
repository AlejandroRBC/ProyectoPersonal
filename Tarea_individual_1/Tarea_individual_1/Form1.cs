namespace Tarea_individual_1
{
    public partial class Form1 : Form
    {
        private Bitmap? imagenOriginal;
        private int ventanaTamano = 10;
        private int ultimoClickX, ultimoClickY;
        private List<TexturaAprendida> texturasAprendidas = new();
        private Color[] coloresClases = {
            Color.Red, Color.Green, Color.Blue, Color.Yellow,
            Color.Cyan, Color.Magenta, Color.Orange, Color.Purple
        };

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
                pictureBoxImagen.Image = imagenOriginal;
                pictureBoxImagen.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void pictureBoxImagen_MouseClick(object sender, MouseEventArgs e)
        {
            if (imagenOriginal == null) return;

            float escalaX = (float)imagenOriginal.Width / pictureBoxImagen.ClientSize.Width;
            float escalaY = (float)imagenOriginal.Height / pictureBoxImagen.ClientSize.Height;
            ultimoClickX = (int)(e.X * escalaX);
            ultimoClickY = (int)(e.Y * escalaY);

            Color pixel = imagenOriginal.GetPixel(ultimoClickX, ultimoClickY);
            lblPixelRGB.Text = $"R:{pixel.R}  G:{pixel.G}  B:{pixel.B}  ({ultimoClickX},{ultimoClickY})";
        }

        private void btnAprender_Click(object sender, EventArgs e)
        {
            if (imagenOriginal == null)
            {
                MessageBox.Show("Abre una imagen primero.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtNombreTextura.Text))
            {
                MessageBox.Show("Escribe un nombre para la textura (ej: cesped, tierra).");
                return;
            }

            int inicioX = Math.Max(0, ultimoClickX - ventanaTamano / 2);
            int inicioY = Math.Max(0, ultimoClickY - ventanaTamano / 2);
            int finX = Math.Min(imagenOriginal.Width - 1, ultimoClickX + ventanaTamano / 2);
            int finY = Math.Min(imagenOriginal.Height - 1, ultimoClickY + ventanaTamano / 2);
            int sumaR = 0, sumaG = 0, sumaB = 0, contador = 0;

            for (int x = inicioX; x <= finX; x++)
                for (int y = inicioY; y <= finY; y++)
                {
                    Color c = imagenOriginal.GetPixel(x, y);
                    sumaR += c.R;
                    sumaG += c.G;
                    sumaB += c.B;
                    contador++;
                }

            TexturaAprendida textura = new()
            {
                Nombre = txtNombreTextura.Text,
                PromedioR = sumaR / contador,
                PromedioG = sumaG / contador,
                PromedioB = sumaB / contador
            };

            int indice = texturasAprendidas.FindIndex(t => t.Nombre == textura.Nombre);
            if (indice >= 0)
                texturasAprendidas[indice] = textura;
            else
                texturasAprendidas.Add(textura);

            ActualizarListaTexturas();
            txtNombreTextura.Clear();
        }

        private void ActualizarListaTexturas()
        {
            listBoxTexturas.Items.Clear();
            foreach (TexturaAprendida t in texturasAprendidas)
                listBoxTexturas.Items.Add($"{t.Nombre}  -  R:{t.PromedioR}  G:{t.PromedioG}  B:{t.PromedioB}");
        }

        private void btnClasificar_Click(object sender, EventArgs e)
        {
            if (imagenOriginal == null || texturasAprendidas.Count == 0)
            {
                MessageBox.Show("Abre una imagen y aprende al menos una textura.");
                return;
            }

            Bitmap imagenResultado = new(imagenOriginal.Width, imagenOriginal.Height);

            for (int x = 0; x < imagenOriginal.Width - ventanaTamano; x += ventanaTamano)
                for (int y = 0; y < imagenOriginal.Height - ventanaTamano; y += ventanaTamano)
                {
                    int sumaR = 0, sumaG = 0, sumaB = 0;
                    for (int i = x; i < x + ventanaTamano; i++)
                        for (int j = y; j < y + ventanaTamano; j++)
                        {
                            Color c = imagenOriginal.GetPixel(i, j);
                            sumaR += c.R;
                            sumaG += c.G;
                            sumaB += c.B;
                        }

                    int total = ventanaTamano * ventanaTamano;
                    int bloqueR = sumaR / total;
                    int bloqueG = sumaG / total;
                    int bloqueB = sumaB / total;

                    int mejorIndice = -1;
                    double menorDistancia = double.MaxValue;
                    for (int k = 0; k < texturasAprendidas.Count; k++)
                    {
                        TexturaAprendida t = texturasAprendidas[k];
                        double distancia = Math.Sqrt(
                            Math.Pow(bloqueR - t.PromedioR, 2) +
                            Math.Pow(bloqueG - t.PromedioG, 2) +
                            Math.Pow(bloqueB - t.PromedioB, 2));
                        if (distancia < menorDistancia)
                        {
                            menorDistancia = distancia;
                            mejorIndice = k;
                        }
                    }

                    Color colorClase = coloresClases[mejorIndice % coloresClases.Length];
                    for (int i = x; i < x + ventanaTamano && i < imagenOriginal.Width; i++)
                        for (int j = y; j < y + ventanaTamano && j < imagenOriginal.Height; j++)
                            imagenResultado.SetPixel(i, j, colorClase);
                }

            Form ventanaResultado = new()
            {
                Text = "Clasificacion de texturas",
                Size = new Size(800, 600),
                StartPosition = FormStartPosition.CenterScreen
            };
            PictureBox pb = new()
            {
                Dock = DockStyle.Fill,
                Image = imagenResultado,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            ventanaResultado.Controls.Add(pb);
            ventanaResultado.Show();

            string leyenda = "Leyenda de colores:\n";
            for (int i = 0; i < texturasAprendidas.Count; i++)
            {
                Color c = coloresClases[i % coloresClases.Length];
                leyenda += $"{texturasAprendidas[i].Nombre} -> RGB({c.R},{c.G},{c.B})\n";
            }
            MessageBox.Show(leyenda, "Clasificacion completada");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            texturasAprendidas.Clear();
            ActualizarListaTexturas();
        }

        private void numericVentana_ValueChanged(object sender, EventArgs e)
        {
            ventanaTamano = (int)numericVentana.Value;
        }

        private class TexturaAprendida
        {
            public string Nombre { get; set; } = "";
            public int PromedioR { get; set; }
            public int PromedioG { get; set; }
            public int PromedioB { get; set; }
        }
    }
}
