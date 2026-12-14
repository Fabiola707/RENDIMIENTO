using System;
using System.Collections.Generic;
using System.Text;

namespace core.clases
{
    internal class CicloEscolar
    {
        public int id_ciclo { get; set; }
        public string nombre_ciclo { get; set; } = string.Empty;
        public DateTime fecha_inicio { get; set; }
        public DateTime fecha_fin { get; set; }

    }
}
