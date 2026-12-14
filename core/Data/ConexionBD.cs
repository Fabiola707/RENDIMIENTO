using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace core.Data
{
    public class ConexionBD
    {
        
            public readonly string _cadenaConexion =
                "Server=localhost;Port=3306;Database=rendimiento_escolar;Uid=root;Pwd=19503236;";

            public MySqlConnection ObtenerConexion()
            {
                return new MySqlConnection(_cadenaConexion);
            }
    }
}
