namespace forms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btn_rendimiento = new Button();
            btn_observaciones = new Button();
            btn_calificar = new Button();
            btn_asistencias = new Button();
            lb_titulo = new Label();
            lb_selecciona = new Label();
            SuspendLayout();
            // 
            // btn_rendimiento
            // 
            btn_rendimiento.BackColor = SystemColors.ActiveCaption;
            btn_rendimiento.Cursor = Cursors.Hand;
            btn_rendimiento.FlatAppearance.BorderSize = 0;
            btn_rendimiento.FlatAppearance.MouseOverBackColor = Color.CornflowerBlue;
            btn_rendimiento.FlatStyle = FlatStyle.Flat;
            btn_rendimiento.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_rendimiento.Image = (Image)resources.GetObject("btn_rendimiento.Image");
            btn_rendimiento.ImageAlign = ContentAlignment.TopCenter;
            btn_rendimiento.Location = new Point(424, 190);
            btn_rendimiento.Name = "btn_rendimiento";
            btn_rendimiento.Size = new Size(213, 68);
            btn_rendimiento.TabIndex = 7;
            btn_rendimiento.Text = "RENDIMIENTO";
            btn_rendimiento.TextAlign = ContentAlignment.BottomCenter;
            btn_rendimiento.UseVisualStyleBackColor = false;
            btn_rendimiento.Click += btn_rendimiento_Click;
            // 
            // btn_observaciones
            // 
            btn_observaciones.BackColor = SystemColors.ActiveCaption;
            btn_observaciones.Cursor = Cursors.Hand;
            btn_observaciones.FlatAppearance.BorderSize = 0;
            btn_observaciones.FlatAppearance.MouseOverBackColor = Color.CornflowerBlue;
            btn_observaciones.FlatStyle = FlatStyle.Flat;
            btn_observaciones.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_observaciones.Image = (Image)resources.GetObject("btn_observaciones.Image");
            btn_observaciones.ImageAlign = ContentAlignment.TopCenter;
            btn_observaciones.Location = new Point(147, 292);
            btn_observaciones.Name = "btn_observaciones";
            btn_observaciones.Size = new Size(213, 68);
            btn_observaciones.TabIndex = 6;
            btn_observaciones.Text = "OBSERVACIONES";
            btn_observaciones.TextAlign = ContentAlignment.BottomCenter;
            btn_observaciones.UseVisualStyleBackColor = false;
            btn_observaciones.Click += btn_observaciones_Click;
            // 
            // btn_calificar
            // 
            btn_calificar.BackColor = SystemColors.ActiveCaption;
            btn_calificar.Cursor = Cursors.Hand;
            btn_calificar.FlatAppearance.BorderSize = 0;
            btn_calificar.FlatAppearance.MouseOverBackColor = Color.CornflowerBlue;
            btn_calificar.FlatStyle = FlatStyle.Flat;
            btn_calificar.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_calificar.Image = (Image)resources.GetObject("btn_calificar.Image");
            btn_calificar.ImageAlign = ContentAlignment.TopCenter;
            btn_calificar.Location = new Point(424, 292);
            btn_calificar.Name = "btn_calificar";
            btn_calificar.Size = new Size(213, 68);
            btn_calificar.TabIndex = 5;
            btn_calificar.Text = "CALIFICAR";
            btn_calificar.TextAlign = ContentAlignment.BottomCenter;
            btn_calificar.UseVisualStyleBackColor = false;
            btn_calificar.Click += btn_calificar_Click;
            // 
            // btn_asistencias
            // 
            btn_asistencias.BackColor = SystemColors.ActiveCaption;
            btn_asistencias.Cursor = Cursors.Hand;
            btn_asistencias.FlatAppearance.BorderSize = 0;
            btn_asistencias.FlatAppearance.MouseOverBackColor = Color.CornflowerBlue;
            btn_asistencias.FlatStyle = FlatStyle.Flat;
            btn_asistencias.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_asistencias.Image = (Image)resources.GetObject("btn_asistencias.Image");
            btn_asistencias.ImageAlign = ContentAlignment.TopCenter;
            btn_asistencias.Location = new Point(147, 190);
            btn_asistencias.Name = "btn_asistencias";
            btn_asistencias.Size = new Size(213, 68);
            btn_asistencias.TabIndex = 4;
            btn_asistencias.Text = "ASISTENCIA";
            btn_asistencias.TextAlign = ContentAlignment.BottomCenter;
            btn_asistencias.UseVisualStyleBackColor = false;
            btn_asistencias.Click += btn_asistencias_Click;
            // 
            // lb_titulo
            // 
            lb_titulo.AutoSize = true;
            lb_titulo.Font = new Font("High Tower Text", 22.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lb_titulo.ForeColor = SystemColors.HotTrack;
            lb_titulo.Location = new Point(131, 102);
            lb_titulo.Name = "lb_titulo";
            lb_titulo.Size = new Size(534, 45);
            lb_titulo.TabIndex = 8;
            lb_titulo.Text = "RENDIMIENTO ESCOLAR";
            lb_titulo.Click += lb_titulo_Click;
            // 
            // lb_selecciona
            // 
            lb_selecciona.AutoSize = true;
            lb_selecciona.ForeColor = SystemColors.ControlDarkDark;
            lb_selecciona.Location = new Point(266, 147);
            lb_selecciona.Name = "lb_selecciona";
            lb_selecciona.Size = new Size(258, 20);
            lb_selecciona.TabIndex = 9;
            lb_selecciona.Text = "Selecciona una opción para continuar";
            // 
            // Form1
            // 
            ClientSize = new Size(823, 457);
            Controls.Add(lb_selecciona);
            Controls.Add(lb_titulo);
            Controls.Add(btn_rendimiento);
            Controls.Add(btn_observaciones);
            Controls.Add(btn_calificar);
            Controls.Add(btn_asistencias);
            Name = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        private void btn_asistencias_Click(object? sender, EventArgs e)
        {
            Form2 asistencia = new Form2();
            asistencia.Show();
            this.Hide();
        }

        private void btn_observaciones_Click(object sender, EventArgs e)
        {
            Form5 formulario = new Form5();
            formulario.Show();
            this.Hide();
        }

        private void btn_rendimiento_Click(object sender, EventArgs e)
        {
            Form3 formulario = new Form3();
            formulario.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private Button btn_rendimiento;
        private Button btn_observaciones;
        private Button btn_calificar;
        private Button btn_asistencias;

        private void btn_calificar_Click(object sender, EventArgs e)
        {
            Form4 formulario = new Form4();
            formulario.Show();
            this.Hide();
        }

        private Label lb_titulo;

        private void lb_titulo_Click(object sender, EventArgs e)
        {

        }

        private Label lb_selecciona;
    }
}
