using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListBox_SeleccionMultiple
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Copiar1_Click(object sender, EventArgs e)
        {
            foreach (var item in listBox1.SelectedItems)
            {
                listBox2.Items.Add(item);
            }
        }

        private void Copiar2_Click(object sender, EventArgs e)
        {
            foreach (var item in listBox2.SelectedItems)
            {
                listBox1.Items.Add(item);
            }
        }

        private void Mover1_Click(object sender, EventArgs e)
        {
            var seleccionados = listBox1.SelectedItems.Cast<object>().ToList();
            foreach (var item in seleccionados)
            {
                listBox2.Items.Add(item);
            }
            foreach (var item in seleccionados)
            {
                listBox1.Items.Remove(item);
            }
        }

        private void Mover2_Click(object sender, EventArgs e)
        {
            var seleccionados = listBox2.SelectedItems.Cast<object>().ToList();
            foreach (var item in seleccionados)
            {
                listBox1.Items.Add(item);
            }
            foreach (var item in seleccionados)
            {
                listBox2.Items.Remove(item);
            }
        }
    }
}
