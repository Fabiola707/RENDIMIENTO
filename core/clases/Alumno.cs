using System;
using System.Collections.Generic;
using System.Text;

namespace core.clases ///
{
    public class Alumno
    {
        public int id_alumno { get; set; }
        public string matricula { get; set; }
        public string nombre { get; set; }
        public string apellido_paterno { get; set; }    
        public string apellido_materno { get; set; }
        public DateTime fecha_nacimiento { get; set; }
    }
}
