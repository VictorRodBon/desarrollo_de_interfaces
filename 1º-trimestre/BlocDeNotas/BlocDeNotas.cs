using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace BlocDeNotas
{
    public partial class BlocDeNotas : Form
    {
        private string _rutaActual;
        private bool _hayCambios;
        private string _textoBusqueda = string.Empty;

        public BlocDeNotas()
        {
            InitializeComponent();
            Contenido.TextChanged += (_, __) => MarcarCambios(true);
            FormClosing += (_, e) => e.Cancel = !ConfirmarDescartarCambios();
            ActualizarTitulo();
        }

        private void MarcarCambios(bool estado)
        {
            if (_hayCambios == estado) return;
            _hayCambios = estado;
            ActualizarTitulo();
        }

        private void ActualizarTitulo()
        {
            string nombre = string.IsNullOrWhiteSpace(_rutaActual) ? "Sin título" : Path.GetFileName(_rutaActual);
            Text = $"{(_hayCambios ? "*" : "")}{nombre} - Bloc de notas";
        }

        private bool ConfirmarDescartarCambios()
        {
            if (!_hayCambios) return true;

            string nombre = string.IsNullOrWhiteSpace(_rutaActual) ? "Sin título" : Path.GetFileName(_rutaActual);
            var respuesta = MessageBox.Show(this, $"¿Guardar los cambios en { nombre}?", "Bloc de notas",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            return respuesta == DialogResult.Yes ? Guardar() : respuesta == DialogResult.No;
        }

        private void CargarContenido(string texto, string ruta)
        {
            Contenido.Text = texto;
            _rutaActual = ruta;
            _hayCambios = false;
            ActualizarTitulo();
        }

        private void buscarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var buscar = new Buscar())
            {
                if (buscar.ShowDialog(this) != DialogResult.OK) return;

                _textoBusqueda = buscar.DatoDevuelto ?? string.Empty;
                if (string.IsNullOrEmpty(_textoBusqueda)) return;

                BuscarTexto(0);
            }
        }

        private void buscarSiguienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_textoBusqueda)) return;

            int inicio = Contenido.SelectionStart + Contenido.SelectionLength;
            if (!BuscarTexto(inicio) && inicio > 0)
            {
                BuscarTexto(0);
            }
        }

        private bool BuscarTexto(int inicio)
        {
            if (inicio > Contenido.Text.Length) inicio = 0;

            int indice = Contenido.Text.IndexOf(_textoBusqueda, inicio, StringComparison.OrdinalIgnoreCase);
            bool encontrado = indice != -1;
            buscarSiguienteToolStripMenuItem.Enabled = encontrado;

            if (encontrado)
            {
                Contenido.HideSelection = false;
                Contenido.Select(indice, _textoBusqueda.Length);
                Contenido.ScrollToCaret();
                Contenido.Focus();
            }
            else if (inicio == 0)
            {
                MessageBox.Show(this, "No se encuentra el texto.", "Buscar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            return encontrado;
        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ConfirmarDescartarCambios())
                CargarContenido(string.Empty, null);
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ConfirmarDescartarCambios()) return;

            using (var dialog = new OpenFileDialog { Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    CargarContenido(File.ReadAllText(dialog.FileName), dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"No se pudo abrir el archivo:{ ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e) => Guardar();

        private void guardarCToolStripMenuItem_Click(object sender, EventArgs e) => GuardarComo();

        private bool Guardar() => string.IsNullOrWhiteSpace(_rutaActual) ? GuardarComo() : EscribirArchivo(_rutaActual);

        private bool GuardarComo()
        {
            using (var dialog = new SaveFileDialog
            {
                Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*",
                DefaultExt = "txt",
                FileName = string.IsNullOrWhiteSpace(_rutaActual) ? "Sin título.txt" : Path.GetFileName(_rutaActual)
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK || !EscribirArchivo(dialog.FileName))
                    return false;

                _rutaActual = dialog.FileName;
                ActualizarTitulo();
                return true;
            }
        }

        private bool EscribirArchivo(string ruta)
        {
            try
            {
                File.WriteAllText(ruta, Contenido.Text, Encoding.UTF8);
                MarcarCambios(false);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"No se pudo guardar el archivo:{ ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void copiarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Contenido.SelectionLength > 0) Contenido.Copy();
        }

        private void pegarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Clipboard.ContainsText()) Contenido.Paste();
        }

        private void cortarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Contenido.SelectionLength > 0) Contenido.Cut();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e) => Close();

        private void fuenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var fontDialog = new FontDialog { Font = Contenido.Font, Color = Contenido.ForeColor, ShowColor = true })
            {
                if (fontDialog.ShowDialog(this) == DialogResult.OK)
                {
                    Contenido.Font = fontDialog.Font;
                    Contenido.ForeColor = fontDialog.Color;
                }
            }
        }
    }
}