using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1;

namespace core.Repositorios
{
    internal class AsistenciaRepo
    {
        private readonly MySqlConnection _conexionBD;

        public AsistenciaRepo(MySqlConnection conexionBD)
        {
            _conexionBD = conexionBD;
        }
        public void RegistrarAsistencia(int id_inscripcion, int id_asignacion, DateTime fecha, string estado)
        {
            string sql = @"
                INSERT INTO asistencia (id_inscripcion, id_asignacion, fecha, estado)
                VALUES (@id_inscripcion, @id_asignacion, @fecha, @estado)";
            using var conn = _conexionBD; //+".ObtenerConexion();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id_inscripcion", id_inscripcion);
            cmd.Parameters.AddWithValue("@id_asignacion", id_asignacion);
            cmd.Parameters.AddWithValue("@fecha", fecha);
            cmd.Parameters.AddWithValue("@estado", estado);
            cmd.ExecuteNonQuery();
        }
        public DataTable ObtenerAsistenciasPorInscripcion(int id_inscripcion)
        {
            string sql = @"
                SELECT id_asistetencia, fecha, estadi from asistencia
                WHERE id_inscripcion = @id_inscripcion
order by fecha desc;";
           using var conn = _conexionBD; //+".ObtenerConexion();
           using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id_inscripcion", id_inscripcion);
            using var adapter = new MySqlDataAdapter(cmd);
            var dataTable = new DataTable();
            adapter.Fill(dataTable);
            return dataTable;
        }
    }
}
