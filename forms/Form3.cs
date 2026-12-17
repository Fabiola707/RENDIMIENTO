
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using core.Data;
using MySql.Data.MySqlClient;

namespace forms
{
    public partial class Form3 : Form
    {
        private ConexionBD _conexionBD = new ConexionBD();
        private int idAsignacionSeleccionada = 0;

        private ComboBox cmbParcial = null!;


        public Form3()
        {
            InitializeComponent();
            PrepararPanelCalificaciones();
        }

        private void PrepararPanelCalificaciones()
        {
            panel2.Controls.Clear();

            Label lblParcial = new Label();
            lblParcial.Text = "Seleccionar parcial:";
            lblParcial.AutoSize = true;
            lblParcial.Location = new Point(20, 20);

            cmbParcial = new ComboBox();
            cmbParcial.Location = new Point(150, 15);
            cmbParcial.Width = 180;
            cmbParcial.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbParcial.Items.AddRange(new object[]
    {
    "Parcial 1",
    "Parcial 2",
    "Parcial 3"
    });
            cmbParcial.SelectedIndex = 0;

            dgvCalificaciones.Location = new Point(20, 65);
            dgvCalificaciones.Size = new Size(
                panel2.Width - 40,
                panel2.Height - 85
            );

            dgvCalificaciones.Anchor =
                AnchorStyles.Top | AnchorStyles.Bottom |
                AnchorStyles.Left | AnchorStyles.Right;

            dgvCalificaciones.AllowUserToAddRows = false;
            dgvCalificaciones.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvCalificaciones.CellValidating +=
                dgvCalificaciones_CellValidating;

            dgvCalificaciones.CellEndEdit +=
                dgvCalificaciones_CellEndEdit;

            cmbParcial.SelectedIndexChanged += (s, e) =>
            {
                if (idAsignacionSeleccionada > 0)
                    CargarCalificaciones();
            };

            panel2.Controls.Add(lblParcial);
            panel2.Controls.Add(cmbParcial);
            panel2.Controls.Add(dgvCalificaciones);
        }

        private void CargarCalificaciones()
        {
            if (idAsignacionSeleccionada <= 0 ||
                cmbParcial.SelectedItem == null)
                return;

            try
            {
                using (MySqlConnection conexion =
                    _conexionBD.ObtenerConexion())
                {
                    conexion.Open();

                    string consulta = @"
                        SELECT
                            i.Id_inscripcion AS IdInscripcion,
                            e.Id_evaluacion AS IdEvaluacion,
                            c.Id_calificacion AS IdCalificacion,
                            CONCAT_WS(' ', a.Nombre,
                                a.Apellido_paterno,
                                a.Apellido_materno) AS NombreAlumno,
                            c.Calificacion AS Calificacion
                       FROM inscripcion i
INNER JOIN alumno a
    ON i.Id_alumno = a.Id_alumno
                        INNER JOIN evaluaciones e
                            ON e.Id_asignacion = i.Id_asignacion
                        LEFT JOIN calificaciones c
                            ON c.Id_inscripcion = i.Id_inscripcion
                            AND c.Id_evaluacion = e.Id_evaluacion
                        WHERE i.Id_asignacion = @asignacion
                            AND e.Nombre_evaluacion = @parcial
                        ORDER BY a.Apellido_paterno, a.Nombre;";

                    using (MySqlCommand comando =
                        new MySqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue(
                            "@asignacion",
                            idAsignacionSeleccionada
                        );

                        comando.Parameters.AddWithValue(
                            "@parcial",
                            cmbParcial.SelectedItem.ToString()
                        );

                        DataTable tabla = new DataTable();

                        using (MySqlDataAdapter adaptador =
                            new MySqlDataAdapter(comando))
                        {
                            adaptador.Fill(tabla);
                            MessageBox.Show("Filas encontradas: " + tabla.Rows.Count);
                        }

                        dgvCalificaciones.DataSource = tabla;

                        dgvCalificaciones.Columns["IdInscripcion"].Visible = false;
                        dgvCalificaciones.Columns["IdEvaluacion"].Visible = false;
                        dgvCalificaciones.Columns["IdCalificacion"].Visible = false;

                        dgvCalificaciones.Columns["NombreAlumno"].HeaderText =
                            "Nombre del alumno";

                        dgvCalificaciones.Columns["NombreAlumno"].ReadOnly = true;

                        dgvCalificaciones.Columns["Calificacion"].HeaderText =
                            "Calificación";

                        dgvCalificaciones.Columns["Calificacion"].ReadOnly = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar las calificaciones: " + ex.Message
                );
            }
        }

        private void dgvCalificaciones_CellValidating(
            object? sender,
            DataGridViewCellValidatingEventArgs e)
        {
            if (dgvCalificaciones.Columns[e.ColumnIndex].Name !=
                "Calificacion")
                return;

            string valor = e.FormattedValue?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(valor))
                return;

            if (!decimal.TryParse(valor, out decimal calificacion) ||
                calificacion < 0 || calificacion > 10)
            {
                MessageBox.Show(
                    "Ingresa una calificación válida entre 0 y 10."
                );

                e.Cancel = true;
            }
        }

        private void dgvCalificaciones_CellEndEdit(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 ||
                dgvCalificaciones.Columns[e.ColumnIndex].Name !=
                "Calificacion")
                return;

            DataGridViewRow fila =
                dgvCalificaciones.Rows[e.RowIndex];

            object valorCelda = fila.Cells["Calificacion"].Value;

            if (valorCelda == DBNull.Value ||
                valorCelda == null ||
                string.IsNullOrWhiteSpace(valorCelda.ToString()))
                return;

            if (!decimal.TryParse(
                valorCelda.ToString(),
                out decimal calificacion))
                return;

            int idInscripcion =
                Convert.ToInt32(fila.Cells["IdInscripcion"].Value);

            int idEvaluacion =
                Convert.ToInt32(fila.Cells["IdEvaluacion"].Value);

            try
            {
                using (MySqlConnection conexion =
                    _conexionBD.ObtenerConexion())
                {
                    conexion.Open();

                    object idExistente =
                        fila.Cells["IdCalificacion"].Value;

                    if (idExistente == DBNull.Value ||
                        idExistente == null)
                    {
                        string insertar = @"
                            INSERT INTO calificaciones
                            (Id_inscripcion, Id_evaluacion, Calificacion)
                            VALUES
                            (@inscripcion, @evaluacion, @calificacion);";

                        using (MySqlCommand comando =
                            new MySqlCommand(insertar, conexion))
                        {
                            comando.Parameters.AddWithValue(
                                "@inscripcion", idInscripcion);

                            comando.Parameters.AddWithValue(
                                "@evaluacion", idEvaluacion);

                            comando.Parameters.AddWithValue(
                                "@calificacion", calificacion);

                            comando.ExecuteNonQuery();
                        }

                        using (MySqlCommand comandoId =
                            new MySqlCommand(
                                "SELECT LAST_INSERT_ID();",
                                conexion))
                        {
                            fila.Cells["IdCalificacion"].Value =
                                comandoId.ExecuteScalar();
                        }
                    }
                    else
                    {
                        string actualizar = @"
                            UPDATE calificaciones
                            SET Calificacion = @calificacion
                            WHERE Id_calificacion = @id;";

                        using (MySqlCommand comando =
                            new MySqlCommand(actualizar, conexion))
                        {
                            comando.Parameters.AddWithValue(
                                "@calificacion", calificacion);

                            comando.Parameters.AddWithValue(
                                "@id", Convert.ToInt32(idExistente));

                            comando.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show(
                        "Calificación guardada correctamente."
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al guardar la calificación: " + ex.Message
                );
            }
        }

        private void btn_regresar1_Click(object sender, EventArgs e)
        {
            Form1 formulario = new Form1();
            formulario.Show();
            this.Close();
        }

        private void btn_biologia_Click(object sender, EventArgs e)
        {
            SeleccionarMateria(1);
        }

        private void btn_espanol_Click(object sender, EventArgs e)
        {
            SeleccionarMateria(2);
        }

        private void btn_geografia_Click(object sender, EventArgs e)
        {
            SeleccionarMateria(3);
        }

        private void btn_historia_Click(object sender, EventArgs e)
        {
            SeleccionarMateria(4);
        }

        private void btn_matematicas_Click(object sender, EventArgs e)
        {
            SeleccionarMateria(5);
        }

        private void btn_quimica_Click(object sender, EventArgs e)
        {
            SeleccionarMateria(6);
        }
        private void SeleccionarMateria(int idAsignacion)
        {
            idAsignacionSeleccionada = idAsignacion;
            CargarCalificaciones();
        }

        private void btn_finalizar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Captura finalizada.");
        }

        private void Form3_Load(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
