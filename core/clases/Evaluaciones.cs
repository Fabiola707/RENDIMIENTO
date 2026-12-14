using System;
using System.Collections.Generic;
using System.Text;

namespace core.clases
{
    public class Evaluaciones
    {
        public int id_evaluacion { get; set; }
        public int id_asignacion { get; set; }
        public string nombre_evaluacion { get; set; }
        public string tipo_evaluacion { get; set; }
        public DateTime fecha_evaluacion { get; set; }
    }
}
