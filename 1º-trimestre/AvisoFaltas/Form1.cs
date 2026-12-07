using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MatriculaCheckBox_RadioButton
{
    public partial class Form1 : Form
    {
        List<Notificacion> notificaciones = new List<Notificacion>();
        List<Alumno> alumnos = new List<Alumno>
            {
                new Alumno(
                    "Lucía Gómez Ruiz",
                    "Carlos Gómez",
                    "Elena Ruiz",
                    "Calle Mayor 12, 3ºB",
                    new string[] { "SMS", "Carta" }
                ),
                new Alumno(
                    "Mateo Fernández López",
                    "Javier Fernández",
                    "Marta López",
                    "Avenida de la Constitución 45",
                    new string[] { "SMS" }
                ),
                new Alumno(
                    "Sofía Navarro Díaz",
                    "Andrés Navarro",
                    "Laura Díaz",
                    "Plaza de España 8, 1ºA",
                    new string[] { "Carta" }
                ),
                new Alumno(
                    "Hugo Martín Serrano",
                    "David Martín",
                    "Patricia Serrano",
                    "Calle del Río 21",
                    Array.Empty<string>()
                )
            };

        public Form1()
        {
            InitializeComponent();
            
        }

        private void buttonSMS_Click(object sender, EventArgs e)
        {
            TextBoxAlumnos.Clear();

            var alumnosConSS = alumnos.Where(a =>
                a.getAvisos() != null &&
                a.getAvisos().Any(aviso => string.Equals(aviso, "SMS", StringComparison.OrdinalIgnoreCase)));

            foreach (Alumno alumno in alumnosConSS)
            {
                TextBoxAlumnos.AppendText(alumno.getNombre() + Environment.NewLine);
            }
        }

        private void buttonCarta_Click(object sender, EventArgs e)
        {
            TextBoxAlumnos.Clear();

            var alumnosConSS = alumnos.Where(a =>
                a.getAvisos() != null &&
                a.getAvisos().Any(aviso => string.Equals(aviso, "Carta", StringComparison.OrdinalIgnoreCase)));

            foreach (Alumno alumno in alumnosConSS)
            {
                TextBoxAlumnos.AppendText(alumno.getNombre() + Environment.NewLine);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            List<string> listaAvisos = new List<string>();

            if (checkBoxSMS.Checked)
            {
                listaAvisos.Add("SMS");
            }
            if (checkBoxCarta.Checked)
            {
                listaAvisos.Add("Carta");
            }
            if (checkBoxAceptoCondiciones.Checked)
            {
                listaAvisos.Add("Acepto condiciones");
            }

            string[] avisos = listaAvisos.ToArray();


            String tutor = "";
            if (radioButtonPadre.Checked)
            {
                tutor = "Padre";
            }
            else if (radioButtonMadre.Checked)
            {
                tutor = "Madre";
            }
            notificaciones.Add(new Notificacion(TextBoxAlumno.Text, tutor, TextBoxDomicilio.Text, avisos));
        }
    }
}
