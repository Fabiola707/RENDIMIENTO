
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using core.Repositorios;

namespace forms
{
    public partial class Form5 : Form
    {
        private readonly ObservacionRepo _repo = new ObservacionRepo();

        private string _materiaSeleccionada = "";
        private int _idInscripcionSeleccionada = 0;
        private int idAsignacionSeleccionada = 0;

        public Form5()
        {
            InitializeComponent();
            ConfigurarEstadoInicial();

            dgvAlumnos.SelectionChanged += dgvAlumnos_SelectionChanged;
        }

        // CONFIGURAR FORMULARIO
        private void ConfigurarEstadoInicial()
        {
            dgvAlumnos.Enabled = false;
            dtpFechaObservacion.Enabled = false;
            txtObservacion.Enabled = false;
            btnGuardarObservacion.Enabled = false;

            dgvAlumnos.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvAlumnos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvAlumnos.MultiSelect = false;
            dgvAlumnos.ReadOnly = true;
            dgvAlumnos.AllowUserToAddRows = false;

            lblMatriculaValor.Text = "[                 ]";
            lblAlumnoValor.Text = "[                 ]";
            lblMateriaValor.Text = "[                 ]";
        }

        // SELECCIONAR MATERIA
        private void SeleccionarMateria(string materia)
        {
            _materiaSeleccionada = materia;

            _idInscripcionSeleccionada = 0;
            idAsignacionSeleccionada = 0;

            lblMateriaValor.Text = materia;
            lblMatriculaValor.Text = "[                 ]";
            lblAlumnoValor.Text = "[                 ]";

            txtObservacion.Clear();

            try
            {
                DataTable tabla =
                    _repo.ObtenerAlumnosPorMateria(materia);

                dgvAlumnos.DataSource = tabla;

                dgvAlumnos.Enabled = true;
                dtpFechaObservacion.Enabled = true;
                txtObservacion.Enabled = true;

                // Ocultar identificadores
                if (dgvAlumnos.Columns.Contains("Id_inscripcion"))
                    dgvAlumnos.Columns["Id_inscripcion"].Visible = false;

                if (dgvAlumnos.Columns.Contains("Id_asignacion"))
                    dgvAlumnos.Columns["Id_asignacion"].Visible = false;

                if (dgvAlumnos.Columns.Contains("Matricula"))
                    dgvAlumnos.Columns["Matricula"].HeaderText = "Matrícula";

                if (dgvAlumnos.Columns.Contains("Alumno"))
                    dgvAlumnos.Columns["Alumno"].HeaderText = "Nombre del alumno";

                if (tabla.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No se encontraron alumnos en esta materia.");

                    btnGuardarObservacion.Enabled = false;
                }
                else
                {
                    dgvAlumnos.ClearSelection();
                    btnGuardarObservacion.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los alumnos: " + ex.Message);
            }
        }

        // SELECCIONAR ALUMNO
        private void dgvAlumnos_SelectionChanged(
            object sender, EventArgs e)
        {
            if (dgvAlumnos.CurrentRow == null ||
                dgvAlumnos.CurrentRow.IsNewRow)
                return;

            try
            {
                DataGridViewRow fila = dgvAlumnos.CurrentRow;

                if (fila.Cells["Id_inscripcion"].Value == null)
                    return;

                _idInscripcionSeleccionada =
                    Convert.ToInt32(
                        fila.Cells["Id_inscripcion"].Value);

                idAsignacionSeleccionada =
                    Convert.ToInt32(
                        fila.Cells["Id_asignacion"].Value);

                lblMatriculaValor.Text =
                    fila.Cells["Matricula"].Value.ToString();

                lblAlumnoValor.Text =
                    fila.Cells["Alumno"].Value.ToString();

                lblMateriaValor.Text = _materiaSeleccionada;

                btnGuardarObservacion.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al seleccionar alumno: " + ex.Message);
            }
        }

        // GUARDAR OBSERVACION
        private void btnGuardarObservacion_Click(
            object sender, EventArgs e)
        {
            if (_idInscripcionSeleccionada == 0)
            {
                MessageBox.Show("Selecciona un alumno primero.");
                return;
            }

            string descripcion = txtObservacion.Text.Trim();

            if (string.IsNullOrWhiteSpace(descripcion))
            {
                MessageBox.Show("Escribe una observación.");
                txtObservacion.Focus();
                return;
            }

            try
            {
                _repo.GuardarObservacion(
                    _idInscripcionSeleccionada,
                    idAsignacionSeleccionada,
                    dtpFechaObservacion.Value.Date,
                    descripcion
                );

                MessageBox.Show(
                    "¡Observación guardada correctamente!");

                txtObservacion.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al guardar la observación: " + ex.Message);
            }
        }

        // BOTONES DE MATERIAS

        private void btn_matematicas_Click(
            object sender, EventArgs e)
        {
            SeleccionarMateria("Matemáticas");
        }

        private void btnEspanol_Click(
            object sender, EventArgs e)
        {
            SeleccionarMateria("Español");
        }

        private void btnBiologia_Click(
            object sender, EventArgs e)
        {
            SeleccionarMateria("Biología");
        }

        private void btnHistoria_Click(
            object sender, EventArgs e)
        {
            SeleccionarMateria("Historia");
        }

        private void btnGeografia_Click(
            object sender, EventArgs e)
        {
            SeleccionarMateria("Geografía");
        }

        private void btn_quimica_Click(
            object sender, EventArgs e)
        {
            SeleccionarMateria("Química");
        }

        // REGRESAR
        private void btn_regresar1_Click(
            object sender, EventArgs e)
        {
            Form1 formulario = new Form1();
            formulario.Show();
            this.Close();
        }

        // EVENTOS NO NECESARIOS
        private void dgvAlumnos_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }

        private void lblMatriculaValor_Click(
            object sender, EventArgs e)
        {
        }

        private void lblAlumnoValor_Click(
            object sender, EventArgs e)
        {
        }

        private void lblMateriaValor_Click(
            object sender, EventArgs e)
        {
        }

        private void txtObservacion_TextChanged(
            object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
