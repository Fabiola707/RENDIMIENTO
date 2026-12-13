using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using core.Data;
using System.Data;
namespace core.Repositorios
{
    public class ObservacionRepo
    {
        private readonly MySqlConnection _conexionBD;
        //private readonly ConexionBD _conexionBD = new ConexionBD();
        public DataTable ObtenerAlumnosPorMateria(string nombreMateria)
        {
            string sql = @"
                SELECT DISTINCT
                    ins.Id_inscripcion,
                    asg.Id_asignacion,
                    al.Matricula,
                    CONCAT(al.Nombre, ' ', al.Apellido_paterno, ' ', COALESCE(al.Apellido_materno, '')) AS Alumno,
                    asig.Nombre_asignatura AS Materia,
                    ce.Nombre_ciclo AS Ciclo
                FROM INSCRIPCION ins
                JOIN ALUMNO al ON ins.Id_alumno = al.Id_alumno
                JOIN ASIGNACION asg ON ins.Id_asignacion = asg.Id_asignacion
                JOIN ASIGNATURA asig ON asg.Id_asignatura = asig.Id_asignatura
                JOIN CICLO_ESCOLAR ce ON asg.Id_ciclo = ce.Id_ciclo
                WHERE asig.Nombre_asignatura = @NombreMateria
                ORDER BY ce.Fecha_inicio DESC, Alumno;";
           // using var conn = _conexionBD.ObtenerConexion();
         //   using var cmd = new MySqlCommand(sql, conn);
          //  cmd.Parameters.AddWithValue("@NombreMateria", nombreMateria);

           // using var adapter = new MySqlDataAdapter(cmd);
            var dt = new DataTable();
          //  adapter.Fill(dt);
            return dt;
        }
        public void GuardarObservacion(int idInscripcion, int idAsignacion, DateTime fecha, string observacion)
        {
            string sql = @"
                INSERT INTO OBSERVACION (Id_inscripcion, Id_asignacion, Fecha_observacion, Observacion)
                VALUES (@IdInscripcion, @IdAsignacion, @FechaObservacion, @Observacion);";
            // using var conn = _conexionBD.ObtenerConexion();
            //  using var cmd = new MySqlCommand(sql, conn);
            //  cmd.Parameters.AddWithValue("@IdInscripcion", idInscripcion);
            //  cmd.Parameters.AddWithValue("@IdAsignacion", idAsignacion);
            //  cmd.Parameters.AddWithValue("@FechaObservacion", fecha);
            //  cmd.Parameters.AddWithValue("@Observacion", observacion);
            //  conn.Open();
            //  cmd.ExecuteNonQuery();
        }
        }
    }
