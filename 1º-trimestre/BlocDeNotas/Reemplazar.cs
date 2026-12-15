using System;
using System.Windows.Forms;

namespace BlocDeNotas
{
    public partial class Reemplazar : Form
    {
        private readonly BlocDeNotas _editor;

        public Reemplazar(BlocDeNotas editor)
        {
            InitializeComponent();
            _editor = editor ?? throw new ArgumentNullException(nameof(editor));
        }

        private void BuscarBtn_Click(object sender, EventArgs e)
        {
            _editor.BuscarTexto(BuscarText.Text);
        }

        private void RemplazarBtn_Click(object sender, EventArgs e)
        {
            _editor.ReemplazarTexto(BuscarText.Text, ReemplazarText.Text);
        }
    }
}