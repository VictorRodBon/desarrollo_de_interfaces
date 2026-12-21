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

        private bool _cargandoContenido;

        public BlocDeNotas()
        {
            InitializeComponent();
            Contenido.TextChanged += (_, __) =>
            {
                if (_cargandoContenido) return;
                MarcarCambios(true);
            };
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
            var respuesta = MessageBox.Show(this, $"¿Guardar los cambios en {nombre}?", "Bloc de notas",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            return respuesta == DialogResult.Yes ? Guardar() : respuesta == DialogResult.No;
        }

        private void CargarContenido(string texto, string ruta)
        {
            _cargandoContenido = true;
            try
            {
                Contenido.Text = texto;
                _rutaActual = ruta;
                _hayCambios = false;
                ActualizarTitulo();
            }
            finally
            {
                _cargandoContenido = false;
            }
        }
        
        public bool BuscarTexto(string textoABuscar, bool desdePosicionActual = true)
        {
            if (string.IsNullOrEmpty(textoABuscar))
            {
                MessageBox.Show(this, "Introduce un texto para buscar.", "Buscar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            _textoBusqueda = textoABuscar;

            int inicio = 0;
            if (desdePosicionActual)
            {
                inicio = Contenido.SelectionStart + Contenido.SelectionLength;
                if (inicio > Contenido.Text.Length)
                {
                    inicio = 0;
                }
            }

            bool encontrado = BuscarDesdeIndice(inicio);
            if (!encontrado && inicio > 0)
            {
                encontrado = BuscarDesdeIndice(0);
            }

            return encontrado;
        }

        public void ReemplazarTexto(string textoBuscar, string textoReemplazo)
        {
            if (string.IsNullOrEmpty(textoBuscar))
            {
                MessageBox.Show(this, "Introduce un texto para buscar.", "Reemplazar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _textoBusqueda = textoBuscar;

            bool seleccionCoincide = Contenido.SelectionLength > 0 &&
                string.Equals(Contenido.SelectedText, textoBuscar, StringComparison.OrdinalIgnoreCase);

            if (!seleccionCoincide && !BuscarTexto(textoBuscar, desdePosicionActual: true))
            {
                return;
            }

            string reemplazoSeguro = textoReemplazo ?? string.Empty;
            int inicioReemplazo = Contenido.SelectionStart;

            Contenido.SelectedText = reemplazoSeguro;
            Contenido.HideSelection = false;
            Contenido.Select(inicioReemplazo, reemplazoSeguro.Length);
            Contenido.ScrollToCaret();
            Contenido.Focus();
            buscarSiguienteToolStripMenuItem.Enabled = true;
        }

        private bool BuscarDesdeIndice(int inicio)
        {
            if (inicio > Contenido.Text.Length) inicio = 0;

            int indice = Contenido.Text.Length > 0
                ? Contenido.Text.IndexOf(_textoBusqueda, inicio, StringComparison.OrdinalIgnoreCase)
                : -1;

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

        private void buscarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var buscar = new Buscar())
            {
                if (buscar.ShowDialog(this) != DialogResult.OK) return;

                BuscarTexto(buscar.DatoDevuelto, desdePosicionActual: false);
            }
        }

        private void reemplazarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Reemplazar formReemplazar = new Reemplazar(this);
            formReemplazar.Show(this);
        }

        private void buscarSiguienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_textoBusqueda)) return;

            BuscarTexto(_textoBusqueda, desdePosicionActual: true);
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
                    MessageBox.Show(this, $"No se pudo abrir el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show(this, $"No se pudo guardar el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Contenido.Text = "";
        }

        private void seleccionarTodoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Contenido.SelectAll();
        }

        private void fechaYHoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InsertarEnCursor(DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
        }

        private void InsertarEnCursor(string textoAInsertar)
        {
            if (string.IsNullOrEmpty(textoAInsertar))
            {
                return;
            }

            Contenido.SelectionLength = 0;

            Contenido.SelectedText = textoAInsertar;
            Contenido.ScrollToCaret();
            Contenido.Focus();
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {

            using (var colorDialog = new ColorDialog { Color = Contenido.ForeColor })
            {
                if (colorDialog.ShowDialog(this) == DialogResult.OK)
                {
                    Contenido.ForeColor = colorDialog.Color;
                }
            }
        }
    }
}