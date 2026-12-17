using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using core.Data;
namespace core.Repositorios
{
    public class CalificacionRepo
    {
        private readonly ConexionBD conexionBD = new ConexionBD();

        public void GuardarCalificacion(int id_inscripcion, int id_evaluacion, decimal calificacion)
        {
            string sql = @"INSERT INTO calificaciones
                   (id_inscripcion, id_evaluacion, calificacion)
                   VALUES
                   (@id_inscripcion, @id_evaluacion, @calificacion);";

            using var conn = conexionBD.ObtenerConexion();
            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id_inscripcion", id_inscripcion);
            cmd.Parameters.AddWithValue("@id_evaluacion", id_evaluacion);
            cmd.Parameters.AddWithValue("@calificacion", calificacion);

            cmd.ExecuteNonQuery();
        }

    }
}
