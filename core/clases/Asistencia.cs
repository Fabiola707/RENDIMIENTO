using System;
using System.Collections.Generic;
using System.Text;

namespace core.clases
{
    public class Asistencia
    {
        public int id_asistencia { get; set; }
        public int id_asignacion { get; set; }
        public int id_inscripcion { get; set; }
        public DateTime fecha_clase { get; set; }
    }
}
