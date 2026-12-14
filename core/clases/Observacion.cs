using System;
using System.Collections.Generic;
using System.Text;

namespace core.clases
{
    internal class Observacion
    {
        public int id_observacion { get; set; }
        public int id_inscripcion { get; set; }
        public int id_asignacion { get; set; }
        public DateTime fecha { get; set; }
        public string descripcion { get; set; } = string.Empty;
    }
}
