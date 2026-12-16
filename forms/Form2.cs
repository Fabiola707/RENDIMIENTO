
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace forms
{
    public partial class Form2 : Form
    {
        string cadenaConexion =
        "Server=localhost;Database=rendimiento_academico;Uid=root;Pwd=123456;";

        private DataGridView dgvAsistencias;
        private DateTimePicker dtpFecha;

        public Form2()
        {
            InitializeComponent();
        }

        // PREPARAR PANEL
        private void PrepararPanel()
        {
            pnl_contenido.Controls.Clear();

            Label lblFecha = new Label();
            lblFecha.Text = "Fecha de asistencia:";
            lblFecha.Location = new Point(15, 15);
            lblFecha.AutoSize = true;

            dtpFecha = new DateTimePicker();
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(150, 10);
            dtpFecha.Width = 150;

            dgvAsistencias = new DataGridView();

            dgvAsistencias.Location = new Point(15, 50);
            dgvAsistencias.Size = new Size(
                pnl_contenido.Width - 30,
                pnl_contenido.Height - 65
            );

            dgvAsistencias.Anchor =
                AnchorStyles.Top | AnchorStyles.Bottom |
                AnchorStyles.Left | AnchorStyles.Right;

            dgvAsistencias.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvAsistencias.AllowUserToAddRows = false;
            dgvAsistencias.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvAsistencias.RowHeadersVisible = false;

            pnl_contenido.Controls.Add(lblFecha);
            pnl_contenido.Controls.Add(dtpFecha);
            pnl_contenido.Controls.Add(dgvAsistencias);

            dgvAsistencias.BringToFront();
        }

        // CARGAR ALUMNOS
        private void CargarAsistencias(string materia)
        {
            PrepararPanel();

            string consulta = @"
                SELECT
                    I.Id_inscripcion,
                    I.Id_asignacion,
                    A.Matricula,
                    CONCAT(A.Nombre, ' ', A.Apellido_paterno) AS Alumno,
                    COALESCE(ASI.Estado, 'Presente') AS Estado
                FROM INSCRIPCION I
                INNER JOIN ALUMNO A
                    ON I.Id_alumno = A.Id_alumno
                INNER JOIN ASIGNACION ASG
                    ON I.Id_asignacion = ASG.Id_asignacion
                INNER JOIN ASIGNATURA MAT
                    ON ASG.Id_asignatura = MAT.Id_asignatura
                LEFT JOIN ASISTENCIAS ASI
                    ON ASI.Id_inscripcion = I.Id_inscripcion
                    AND ASI.Fecha = @fecha
                WHERE MAT.Nombre_asignatura = @materia";

            try
            {
                using (MySqlConnection conexion =
                    new MySqlConnection(cadenaConexion))
                {
                    conexion.Open();

                    using (MySqlCommand comando =
                        new MySqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue(
                            "@materia", materia);

                        comando.Parameters.AddWithValue(
                            "@fecha", dtpFecha.Value.Date);

                        DataTable tabla = new DataTable();

                        using (MySqlDataAdapter adaptador =
                            new MySqlDataAdapter(comando))
                        {
                            adaptador.Fill(tabla);
                        }

                        dgvAsistencias.DataSource = tabla;
                    }
                }

                dgvAsistencias.Columns["Id_inscripcion"].Visible = false;
                dgvAsistencias.Columns["Id_asignacion"].Visible = false;

                dgvAsistencias.Columns["Matricula"].HeaderText = "Matrícula";
                dgvAsistencias.Columns["Alumno"].HeaderText = "Nombre del alumno";

                // GUARDAR ESTADOS ANTERIORES
                List<string> estados = new List<string>();

                foreach (DataGridViewRow fila in dgvAsistencias.Rows)
                {
                    estados.Add(
                        fila.Cells["Estado"].Value?.ToString() ?? "Presente"
                    );
                }

                int indice = dgvAsistencias.Columns["Estado"].Index;

                // CREAR LISTA DE ESTADOS
                DataGridViewComboBoxColumn columnaEstado =
                    new DataGridViewComboBoxColumn();

                columnaEstado.Name = "EstadoSeleccionado";
                columnaEstado.HeaderText = "Estado";

                columnaEstado.Items.AddRange(
                    "Presente",
                    "Falta",
                    "Retardo",
                    "Justificada"
                );

                dgvAsistencias.Columns.Remove("Estado");

                dgvAsistencias.Columns.Insert(
                    indice, columnaEstado);

                for (int i = 0; i < dgvAsistencias.Rows.Count; i++)
                {
                    dgvAsistencias.Rows[i]
                        .Cells["EstadoSeleccionado"].Value = estados[i];
                }

                if (dgvAsistencias.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No se encontraron alumnos inscritos en " + materia
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los alumnos:\n" + ex.Message);
            }
        }

        // GUARDAR ASISTENCIAS
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (dgvAsistencias == null ||
                dtpFecha == null)
            {
                MessageBox.Show("Primero selecciona una materia.");
                return;
            }

            dgvAsistencias.EndEdit();

            string consulta = @"
                INSERT INTO ASISTENCIAS
                (Id_inscripcion, Id_asignacion, Fecha, Estado)
                VALUES
                (@inscripcion, @asignacion, @fecha, @estado)
                ON DUPLICATE KEY UPDATE
                Estado = VALUES(Estado),
                Id_asignacion = VALUES(Id_asignacion)";

            try
            {
                using (MySqlConnection conexion =
                    new MySqlConnection(cadenaConexion))
                {
                    conexion.Open();

                    using (MySqlTransaction transaccion =
                        conexion.BeginTransaction())
                    {
                        try
                        {
                            foreach (DataGridViewRow fila
                                in dgvAsistencias.Rows)
                            {
                                if (fila.IsNewRow)
                                    continue;

                                using (MySqlCommand comando =
                                    new MySqlCommand(
                                        consulta, conexion, transaccion))
                                {
                                    comando.Parameters.AddWithValue(
                                        "@inscripcion",
                                        fila.Cells["Id_inscripcion"].Value);

                                    comando.Parameters.AddWithValue(
                                        "@asignacion",
                                        fila.Cells["Id_asignacion"].Value);

                                    comando.Parameters.AddWithValue(
                                        "@fecha",
                                        dtpFecha.Value.Date);

                                    comando.Parameters.AddWithValue(
                                        "@estado",
                                        fila.Cells["EstadoSeleccionado"].Value);

                                    comando.ExecuteNonQuery();
                                }
                            }

                            transaccion.Commit();

                            MessageBox.Show(
                                "¡Asistencias guardadas correctamente!");
                        }
                        catch
                        {
                            transaccion.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al guardar las asistencias:\n" + ex.Message);
            }
        }

        // BOTÓN GUARDAR
        private void btn_guardar_asistencia_Click(object sender, EventArgs e)
        {
            btnGuardar_Click(sender, e);
        }

        // REGRESAR
        private void btn_regresar1_Click(object sender, EventArgs e)
        {
            Form1 formulario = new Form1();
            formulario.Show();
            this.Close();
        }

        // MATERIAS
        private void btn_matematicas_Click(object sender, EventArgs e)
        {
            CargarAsistencias("Matemáticas");
        }

        private void btn_espanol_Click(object sender, EventArgs e)
        {
            CargarAsistencias("Español");
        }

        private void btn_biologia_Click(object sender, EventArgs e)
        {
            CargarAsistencias("Biología");
        }

        private void btn_historia_Click(object sender, EventArgs e)
        {
            CargarAsistencias("Historia");
        }

        private void btn_geografia_Click(object sender, EventArgs e)
        {
            CargarAsistencias("Geografía");
        }

        private void btn_quimica_Click(object sender, EventArgs e)
        {
            CargarAsistencias("Química");
        }
    }
}
