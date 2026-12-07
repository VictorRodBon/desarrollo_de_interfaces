using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MatriculaCheckBox_RadioButton
{
    internal class Alumno
    {
        private string nombre { get; }
        private string padre { get; }
        private string madre { get; }
        private string domicilio { get; }
        private string[] avisos { get; set; }

        public Alumno(string nombre, string padre, string madre, string domicilio, string[] avisos)
        {
            this.nombre = nombre;
            this.padre = padre;
            this.madre = madre;
            this.domicilio = domicilio;
            this.avisos = avisos;
        }

        public string[] getAvisos()
        {
            return avisos;
        }

        public string getNombre()
        {
            return nombre;
        }
    }
}
