using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EjercicioPictureBox
{
    public partial class Form1 : Form
    {
        private readonly List<string> imagenes;

        public Form1()
        {
            string carpetaImagenes = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "imagenes");

            imagenes = new List<string>
            {
                Path.Combine(carpetaImagenes, "imagen1.jpg"),
                Path.Combine(carpetaImagenes, "imagen2.jpg"),
                Path.Combine(carpetaImagenes, "imagen3.jpg"),
                Path.Combine(carpetaImagenes, "imagen4.jpg"),
                Path.Combine(carpetaImagenes, "imagen5.jpg"),
                Path.Combine(carpetaImagenes, "imagen6.jpg")
            };

            InitializeComponent();

            radioButton1.Text = Path.GetFileName(imagenes[0]);
            radioButton2.Text = Path.GetFileName(imagenes[1]);
            radioButton3.Text = Path.GetFileName(imagenes[2]);
            radioButton4.Text = Path.GetFileName(imagenes[3]);
            radioButton5.Text = Path.GetFileName(imagenes[4]);
            radioButton6.Text = Path.GetFileName(imagenes[5]);

            pictureBox1.Image = System.Drawing.Image.FromFile(imagenes[0]);
        }

        public void RadioButtons_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;

            // Solo actuar cuando este RadioButton pase a estar marcado
            if (rb != null && rb.Checked)
            {
                string valorSeleccionado = rb.Text;
                switch (valorSeleccionado) {
                    case "imagen1.jpg":
                        pictureBox1.Image = System.Drawing.Image.FromFile(imagenes[0]);
                        break;
                    case "imagen2.jpg":
                        pictureBox1.Image = System.Drawing.Image.FromFile(imagenes[1]);
                        break;
                    case "imagen3.jpg":
                        pictureBox1.Image = System.Drawing.Image.FromFile(imagenes[2]);
                        break;
                    case "imagen4.jpg":
                        pictureBox1.Image = System.Drawing.Image.FromFile(imagenes[3]);
                        break;
                    case "imagen5.jpg":
                        pictureBox1.Image = System.Drawing.Image.FromFile(imagenes[4]);
                        break;
                    case "imagen6.jpg":
                        pictureBox1.Image = System.Drawing.Image.FromFile(imagenes[5]);                       
                        break;
                    default:
                        break;

                }
            }
        }
    }
}
