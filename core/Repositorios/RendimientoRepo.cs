
using System;
using System.Data;
using MySql.Data.MySqlClient;
using core.Data;

namespace core.Repositorios
{
    public class RendimientoRepo
    {
        private readonly ConexionBD conexionBD = new ConexionBD();

        // Obtener alumnos
        public DataTable ObtenerAlumnos()
        {
            string sql = @"
                SELECT 
                    Id_alumno,
                    CONCAT(Nombre, ' ', Apellido_paterno, 
                    ' ', IFNULL(Apellido_materno, '')) AS Alumno
                FROM alumno
                ORDER BY Nombre;";

            using var conn = conexionBD.ObtenerConexion();
            using var da = new MySqlDataAdapter(sql, conn);

            DataTable tabla = new DataTable();
            da.Fill(tabla);

            return tabla;
        }

        // Obtener promedio general
        public decimal ObtenerPromedio(int idAlumno)
        {
            string sql = @"
                SELECT IFNULL(AVG(c.Calificacion), 0)
                FROM inscripcion i
                INNER JOIN calificaciones c 
                    ON i.Id_inscripcion = c.Id_inscripcion
                WHERE i.Id_alumno = @idAlumno;";

            using var conn = conexionBD.ObtenerConexion();
            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@idAlumno", idAlumno);

            return Convert.ToDecimal(cmd.ExecuteScalar());
        }

        // Calificaciones por evaluación o parcial
        public DataTable ObtenerPorParcial(int idAlumno)
        {
            string sql = @"
                SELECT 
                    e.Nombre_evaluacion AS Evaluacion,
                    e.Tipo_evaluacion AS Tipo,
                    ROUND(AVG(c.Calificacion), 2) AS Promedio
                FROM inscripcion i
                INNER JOIN calificaciones c
                    ON i.Id_inscripcion = c.Id_inscripcion
                INNER JOIN evaluaciones e
                    ON c.Id_evaluacion = e.Id_evaluacion
                WHERE i.Id_alumno = @idAlumno
                GROUP BY e.Id_evaluacion, e.Nombre_evaluacion, 
                         e.Tipo_evaluacion, e.Fecha_evaluacion
                ORDER BY e.Fecha_evaluacion;";

            using var conn = conexionBD.ObtenerConexion();
            using var da = new MySqlDataAdapter(sql, conn);

            da.SelectCommand.Parameters.AddWithValue("@idAlumno", idAlumno);

            DataTable tabla = new DataTable();
            da.Fill(tabla);

            return tabla;
        }

        // Calificaciones por asignatura
        public DataTable ObtenerPorAsignatura(int idAlumno)
        {
            string sql = @"
                SELECT 
                    a.Nombre_asignatura AS Asignatura,
                    ROUND(AVG(c.Calificacion), 2) AS Promedio
                FROM inscripcion i
                INNER JOIN calificaciones c
                    ON i.Id_inscripcion = c.Id_inscripcion
                INNER JOIN evaluaciones e
                    ON c.Id_evaluacion = e.Id_evaluacion
                INNER JOIN asignacion ag
                    ON e.Id_asignacion = ag.Id_asignacion
                INNER JOIN asignatura a
                    ON ag.Id_asignatura = a.Id_asignatura
                WHERE i.Id_alumno = @idAlumno
                GROUP BY a.Id_asignatura, a.Nombre_asignatura
                ORDER BY a.Nombre_asignatura;";

            using var conn = conexionBD.ObtenerConexion();
            using var da = new MySqlDataAdapter(sql, conn);

            da.SelectCommand.Parameters.AddWithValue("@idAlumno", idAlumno);

            DataTable tabla = new DataTable();
            da.Fill(tabla);

            return tabla;
        }
    }
}
