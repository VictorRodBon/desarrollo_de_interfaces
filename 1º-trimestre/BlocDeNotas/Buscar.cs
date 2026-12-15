using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BlocDeNotas
{
    public partial class Buscar : Form
    {
        public string DatoDevuelto { get; private set; }
        public Buscar()
        {
            InitializeComponent();
        }

        private void ButtonBuscar_Click(object sender, EventArgs e)
        {
            DatoDevuelto = TextoBuscar.Text; // Guardas el dato
            this.DialogResult = DialogResult.OK; // Indicas que todo fue bien
            this.Close();
        }
    }
}
