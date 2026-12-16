using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace forms
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btn_regresar1_Click(object sender, EventArgs e)
        {
            Form1 formulario = new Form1();
            formulario.Show();
            this.Close();
        }
    }
}
