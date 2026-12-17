
using System;
using System.Data;
using System.Windows.Forms;
using core.Repositorios;

namespace forms
{
    public partial class Form4 : Form
    {
        private readonly RendimientoRepo repositorio = new RendimientoRepo();

        public Form4()
        {
            InitializeComponent();

            CargarAlumnos();

            cmb_alumno.SelectedIndexChanged += cmb_alumno_SelectedIndexChanged;
        }

        // Cargar alumnos en el ComboBox
        private void CargarAlumnos()
        {
            try
            {
                cmb_alumno.DataSource = repositorio.ObtenerAlumnos();
                cmb_alumno.DisplayMember = "Alumno";
                cmb_alumno.ValueMember = "Id_alumno";
                cmb_alumno.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar alumnos: " + ex.Message);
            }
        }

        // Mostrar rendimiento del alumno seleccionado
        private void cmb_alumno_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_alumno.SelectedValue == null ||
                cmb_alumno.SelectedValue is DataRowView)
                return;

            try
            {
                int idAlumno = Convert.ToInt32(cmb_alumno.SelectedValue);

                decimal promedio = repositorio.ObtenerPromedio(idAlumno);

                lbl_promedio.Text = promedio.ToString("0.00");

                if (promedio >= 8)
                    lbl_estado.Text = "Buen rendimiento";
                else if (promedio >= 6)
                    lbl_estado.Text = "Rendimiento regular";
                else
                    lbl_estado.Text = "Necesita mejorar";

                dgv_parciales.DataSource =
                    repositorio.ObtenerPorParcial(idAlumno);

                dgv_materias.DataSource =
                    repositorio.ObtenerPorAsignatura(idAlumno);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar rendimiento: " + ex.Message);
            }
        }

        private void btn_regresar1_Click(object sender, EventArgs e)
        {
            Form1 formulario = new Form1();
            formulario.Show();
            this.Close();
        }
    }
}
