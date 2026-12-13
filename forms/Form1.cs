namespace forms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            //InitializeComponent();
        }

        private void InitializeComponent()
        {
            btn_rendimiento = new Button();
            btn_observaciones = new Button();
            btn_calificar = new Button();
            btn_asistencias = new Button();
            SuspendLayout();
            // 
            // btn_rendimiento
            // 
            btn_rendimiento.BackColor = SystemColors.ActiveCaption;
            btn_rendimiento.FlatAppearance.BorderSize = 0;
            btn_rendimiento.FlatStyle = FlatStyle.Flat;
            btn_rendimiento.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_rendimiento.Location = new Point(46, 157);
            btn_rendimiento.Name = "btn_rendimiento";
            btn_rendimiento.Size = new Size(193, 65);
            btn_rendimiento.TabIndex = 7;
            btn_rendimiento.Text = "RENDIMIENTO";
            btn_rendimiento.UseVisualStyleBackColor = false;
            // 
            // btn_observaciones
            // 
            btn_observaciones.BackColor = SystemColors.ActiveCaption;
            btn_observaciones.FlatAppearance.BorderSize = 0;
            btn_observaciones.FlatStyle = FlatStyle.Flat;
            btn_observaciones.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_observaciones.Location = new Point(46, 238);
            btn_observaciones.Name = "btn_observaciones";
            btn_observaciones.Size = new Size(193, 65);
            btn_observaciones.TabIndex = 6;
            btn_observaciones.Text = "OBSERVACIONES";
            btn_observaciones.UseVisualStyleBackColor = false;
            // 
            // btn_calificar
            // 
            btn_calificar.BackColor = SystemColors.ActiveCaption;
            btn_calificar.FlatAppearance.BorderSize = 0;
            btn_calificar.FlatStyle = FlatStyle.Flat;
            btn_calificar.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_calificar.Location = new Point(46, 319);
            btn_calificar.Name = "btn_calificar";
            btn_calificar.Size = new Size(193, 65);
            btn_calificar.TabIndex = 5;
            btn_calificar.Text = "CALIFICAR";
            btn_calificar.UseVisualStyleBackColor = false;
            // 
            // btn_asistencias
            // 
            btn_asistencias.BackColor = SystemColors.ActiveCaption;
            btn_asistencias.FlatAppearance.BorderSize = 0;
            btn_asistencias.FlatStyle = FlatStyle.Flat;
            btn_asistencias.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_asistencias.Location = new Point(46, 68);
            btn_asistencias.Name = "btn_asistencias";
            btn_asistencias.Size = new Size(193, 65);
            btn_asistencias.TabIndex = 4;
            btn_asistencias.Text = "ASISTENCIA";
            btn_asistencias.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            ClientSize = new Size(823, 457);
            Controls.Add(btn_rendimiento);
            Controls.Add(btn_observaciones);
            Controls.Add(btn_calificar);
            Controls.Add(btn_asistencias);
            Name = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private Button btn_rendimiento;
        private Button btn_observaciones;
        private Button btn_calificar;
        private Button btn_asistencias;
    }
}
