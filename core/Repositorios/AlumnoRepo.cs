using core.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using MySql.Data.MySqlClient;

namespace core.Repositorios
{
    public class AlumnoRepo
    {
        private readonly ConexionBD conexionBD = new ConexionBD();
        public void InsertarAlumno(string matricula, string nombre, string apelldo_paterno, string apellido_materno, DateTime fecha_nacimiento)
        {
            string sql = @"insert into alumno (matricula, nombre, apellido_paterno, apellido_materno, fecha_nacimiento)
values (@matricula, @nombre, @apellido_paterno, @apellido_materno, @fecha_nacimiento);";
            using var conn = conexionBD.ObtenerConexion();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@matricula", matricula);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@apellido_paterno", apelldo_paterno);
            cmd.Parameters.AddWithValue("@apellido_materno", apellido_materno);
            cmd.Parameters.AddWithValue("@fecha_nacimiento", fecha_nacimiento);
            cmd.ExecuteNonQuery();
        }
        public DataTable ListarAlumnos()
        { 
            string sql = @"select (id_alumnomatricula, nombre, apellido_paterno, apellido_materno, fecha_nacimiento)
from alumno
order by apellido_paterno, nombre;";
            using var conn = conexionBD.ObtenerConexion();
            using var cmd = new MySqlCommand(sql, conn);
            using var adapter = new MySqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
    }
}
