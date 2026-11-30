using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buscar_BuscarSiguiente
{
    public partial class Buscar : Form
    {
        public Buscar()
        {
            InitializeComponent();
            buttonBuscarSiguiente.Enabled = false;
        }

        private void buttonBuscar_Click(object sender, EventArgs e)
        {
            string texto = TextBoxTextoBuscar.Text;

            if (string.IsNullOrEmpty(texto))
            {
                buttonBuscarSiguiente.Enabled = false;
                MessageBox.Show("Introduce un texto para buscar.");
                return;
            }

            int indice = textBox2.Text.IndexOf(texto, StringComparison.OrdinalIgnoreCase);
            AplicarResultadoBusqueda(indice, texto.Length, actualizarEstadoSiguiente: true);
        }

        private void buttonBuscarSiguiente_Click(object sender, EventArgs e)
        {
            string texto = TextBoxTextoBuscar.Text;

            if (string.IsNullOrEmpty(texto))
            {
                buttonBuscarSiguiente.Enabled = false;
                MessageBox.Show("Introduce un texto para buscar.");
                return;
            }

            int inicioBusqueda = textBox2.SelectionStart + textBox2.SelectionLength;
            if (inicioBusqueda > textBox2.Text.Length)
            {
                inicioBusqueda = 0;
            }

            int indice = textBox2.Text.IndexOf(texto, inicioBusqueda, StringComparison.OrdinalIgnoreCase);

            if (indice == -1 && inicioBusqueda > 0)
            {
                indice = textBox2.Text.IndexOf(texto, 0, StringComparison.OrdinalIgnoreCase);
            }

            AplicarResultadoBusqueda(indice, texto.Length, actualizarEstadoSiguiente: false);
        }

        private void AplicarResultadoBusqueda(int indice, int longitud, bool actualizarEstadoSiguiente)
        {
            if (indice != -1)
            {
                if (actualizarEstadoSiguiente)
                {
                    buttonBuscarSiguiente.Enabled = true;
                }

                textBox2.HideSelection = false;
                textBox2.SelectionStart = indice;
                textBox2.SelectionLength = longitud;
                textBox2.ScrollToCaret();
                textBox2.Focus();
            }
            else
            {
                if (actualizarEstadoSiguiente)
                {
                    buttonBuscarSiguiente.Enabled = false;
                }

                MessageBox.Show("No se encuentra el texto.");
            }
        }
    }
}