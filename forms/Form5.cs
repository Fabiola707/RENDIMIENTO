using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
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
        }
        private void ConfigurarEstadoInicial()
        {
            //deshabilitar los controles al iniciar el formulario
            dgvAlumnos.Enabled = false;
            dtpFechaObservacion.Enabled = false;
            txtObservacion.Enabled = false;
            btnGuardarObservacion.Enabled = false;

            // Limpiar los labels y el TextBox
            lblMatriculaValor.Text = "[                 ]";
            lblAlumnoValor.Text = "[                 ]";
            lblMateriaValor.Text = "[                 ]";
        }
        private void SeleccionarMateria(string materia)
        {
            //_materiaSeleccionada = nombreMateria;

            lblMateriaValor.Text = materia;
            dgvAlumnos.Enabled = true;
            dtpFechaObservacion.Enabled = true;
            txtObservacion.Enabled = true;
            btnGuardarObservacion.Enabled = true;
            // Aquí puedes agregar la lógica para cargar los alumnos de la materia seleccionada en el DataGridView
        }
        private void btn_matematicas_Click(object sender, EventArgs e)
        {

        }

        private void btn_quimica_Click(object sender, EventArgs e)
        {

        }

        private void dgvAlumnos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblMatriculaValor_Click(object sender, EventArgs e)
        {

        }

        private void lblAlumnoValor_Click(object sender, EventArgs e)
        {

        }

        private void lblMateriaValor_Click(object sender, EventArgs e)
        {

        }

        private void txtObservacion_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnGuardarObservacion_Click(object sender, EventArgs e)
        {

        }

        private void btnBiologia_Click(object sender, EventArgs e)
        {

        }

        private void btnHistoria_Click(object sender, EventArgs e)
        {

        }

        private void btnGeografia_Click(object sender, EventArgs e)
        {

        }
    }
}
