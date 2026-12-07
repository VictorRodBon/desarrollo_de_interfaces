namespace MatriculaCheckBox_RadioButton
{
    internal class Notificacion
    {
        private string alumno { get; }
        private string tutor { get; }
        private string domicilio { get; }
        private string[] metodo { get; }

        public Notificacion(string alumno, string tutor, string domicilio, string[] metodo)
        {
            this.alumno = alumno;
            this.tutor = tutor;
            this.domicilio = domicilio;
            this.metodo = metodo;
        }
    }
}