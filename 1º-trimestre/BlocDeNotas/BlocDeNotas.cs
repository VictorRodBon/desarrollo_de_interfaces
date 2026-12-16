using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BlocDeNotas
{
    public partial class BlocDeNotas : Form
    {
        private string _currentFilePath = null;
        private bool _hasUnsavedChanges = false;

        private String texto = "";

        public BlocDeNotas()
        {
            InitializeComponent();
            Contenido.TextChanged += Contenido_TextChanged;
            UpdateTitle();
        }

        private void Contenido_TextChanged(object sender, EventArgs e)
        {
            _hasUnsavedChanges = true;
            UpdateTitle();
        }

        private void buscarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Buscar buscar = new Buscar();
            if (buscar.ShowDialog() == DialogResult.OK)
            {
                texto = buscar.DatoDevuelto;
            }

            int indice = Contenido.Text.IndexOf(texto, StringComparison.OrdinalIgnoreCase);
            AplicarResultadoBusqueda(indice, texto.Length, actualizarEstadoSiguiente: false);
        }

        private void AplicarResultadoBusqueda(int indice, int longitud, bool actualizarEstadoSiguiente)
        {
            if (indice != -1)
            {
                if (actualizarEstadoSiguiente)
                {
                    buscarSiguienteToolStripMenuItem.Enabled = true;
                }

                Contenido.HideSelection = false;
                Contenido.SelectionStart = indice;
                Contenido.SelectionLength = longitud;
                Contenido.ScrollToCaret();
                Contenido.Focus();
            }
            else
            {
                if (actualizarEstadoSiguiente)
                {
                    buscarSiguienteToolStripMenuItem.Enabled = false;
                }

                MessageBox.Show("No se encuentra el texto.");
            }
        }

        private void buscarSiguienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(texto))
            {
                MessageBox.Show("Introduce un texto para buscar.");
                return;
            }

            int inicioBusqueda = Contenido.SelectionStart + Contenido.SelectionLength;
            if (inicioBusqueda > Contenido.Text.Length)
            {
                inicioBusqueda = 0;
            }


            int indice = Contenido.Text.IndexOf(texto, inicioBusqueda, StringComparison.OrdinalIgnoreCase);

            if (indice == -1 && inicioBusqueda > 0)
            {
                indice = Contenido.Text.IndexOf(texto, 0, StringComparison.OrdinalIgnoreCase);
            }

            AplicarResultadoBusqueda(indice, texto.Length, actualizarEstadoSiguiente: false);

        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Contenido.Clear();
            _currentFilePath = null;
            _hasUnsavedChanges = false;
            UpdateTitle();
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
                dialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        string rutaArchivo = dialog.FileName;
                        Contenido.Text = File.ReadAllText(rutaArchivo, Encoding.UTF8);
                        _currentFilePath = rutaArchivo;
                        _hasUnsavedChanges = false;
                        UpdateTitle();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"No se pudo abrir el archivo:\n{ex.Message}",
                            "Error al abrir",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Conecta este método al evento Click de tu menú "Guardar"
        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GuardarDocumento();
        }

        // Tu menú "Guardar como"
        private void guardarCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GuardarDocumentoComo();
        }

        private bool GuardarDocumento()
        {
            if (string.IsNullOrWhiteSpace(_currentFilePath))
            {
                return GuardarDocumentoComo();
            }

            return EscribirArchivo(_currentFilePath);
        }

        private bool GuardarDocumentoComo()
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Guardar como";
                dialog.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
                dialog.DefaultExt = "txt";
                dialog.AddExtension = true;
                dialog.OverwritePrompt = true;

                if (!string.IsNullOrWhiteSpace(_currentFilePath))
                {
                    dialog.InitialDirectory = Path.GetDirectoryName(_currentFilePath);
                    dialog.FileName = Path.GetFileName(_currentFilePath);
                }
                else
                {
                    dialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                    dialog.FileName = "Sin título.txt";
                }

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return false;
                }

                if (!EscribirArchivo(dialog.FileName))
                {
                    return false;
                }

                _currentFilePath = dialog.FileName;
                UpdateTitle();
                return true;
            }
        }

        private bool EscribirArchivo(string ruta)
        {
            try
            {
                File.WriteAllText(ruta, Contenido.Text, Encoding.UTF8);
                _hasUnsavedChanges = false;
                UpdateTitle();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"No se pudo guardar el archivo:\n{ex.Message}",
                    "Error al guardar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        private void UpdateTitle()
        {
            string fileName = string.IsNullOrWhiteSpace(_currentFilePath)
                ? "Sin título"
                : Path.GetFileName(_currentFilePath);

            string dirtyMark = _hasUnsavedChanges ? "*" : string.Empty;
            Text = $"{dirtyMark}{fileName} - Bloc de notas";
        }

        private void copiarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Contenido.SelectedText))
            {
                Contenido.Copy();
            }
            else
            {
                MessageBox.Show("Por favor, selecciona primero el texto que deseas copiar.");
            }
        }

        private void pegarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Clipboard.ContainsText())
            {
                Contenido.Paste();
            }
        }

        private void cortarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Contenido.SelectedText))
            {
                Contenido.Cut();
            }
            else
            {
                MessageBox.Show("Por favor, selecciona primero el texto que deseas cortar.");
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fuenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            fontDialog.Font = Contenido.Font;
            fontDialog.ShowColor = true;
            fontDialog.Color = Contenido.ForeColor;
            fontDialog.FontMustExist = true;

            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                Contenido.Font = fontDialog.Font;
                Contenido.ForeColor = fontDialog.Color;
            }
        }
    }
}