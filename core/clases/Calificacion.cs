using System;
using System.Collections.Generic;
using System.Text;

namespace core.clases
{
    public class Calificacion
    {
        public int id_calificacion { get; set; }
        public int id_inscripcion { get; set; }
        public int id_evaluacion { get; set; }
        public decimal calificacion { get; set; }
    }
}
