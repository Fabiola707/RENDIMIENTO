namespace forms
{
    partial class Form5
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel2 = new Panel();
            lblMateriaValor = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            this.txtObservacion = new TextBox();
            label3 = new Label();
            dtpFechaObservacion = new DateTimePicker();
            lblMatriculaValor = new Label();
            label2 = new Label();
            lblAlumnoValor = new Label();
            label1 = new Label();
            dgvAlumnos = new DataGridView();
            btnGuardarObservacion = new Button();
            panel1 = new Panel();
            btnQuimica = new Button();
            btnGeografia = new Button();
            btnHistoria = new Button();
            btnEspanol = new Button();
            btnMatematicas = new Button();
            btnBiologia = new Button();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(lblMateriaValor);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(this.txtObservacion);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(dtpFechaObservacion);
            panel2.Controls.Add(lblMatriculaValor);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(lblAlumnoValor);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(dgvAlumnos);
            panel2.Location = new Point(210, 10);
            panel2.Name = "panel2";
            panel2.Size = new Size(578, 353);
            panel2.TabIndex = 9;
            // 
            // lblMateriaValor
            // 
            lblMateriaValor.AutoSize = true;
            lblMateriaValor.Location = new Point(414, 58);
            lblMateriaValor.Name = "lblMateriaValor";
            lblMateriaValor.Size = new Size(77, 15);
            lblMateriaValor.TabIndex = 17;
            lblMateriaValor.Text = "--------------";
            lblMateriaValor.Click += lblMateriaValor_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(320, 58);
            label6.Name = "label6";
            label6.Size = new Size(50, 15);
            label6.TabIndex = 16;
            label6.Text = "Materia:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(17, 28);
            label5.Name = "label5";
            label5.Size = new Size(207, 15);
            label5.TabIndex = 15;
            label5.Text = "Seleccionar alumno para observacion:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(320, 217);
            label4.Name = "label4";
            label4.Size = new Size(115, 15);
            label4.TabIndex = 14;
            label4.Text = "Escribir observacion:";
            // 
            // txtObservacion
            // 
            this.txtObservacion.Location = new Point(320, 238);
            this.txtObservacion.Multiline = true;
            this.txtObservacion.Name = "txtObservacion";
            this.txtObservacion.Size = new Size(234, 103);
            this.txtObservacion.TabIndex = 13;
            this.txtObservacion.TextChanged += this.txtObservacion_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(320, 156);
            label3.Name = "label3";
            label3.Size = new Size(124, 15);
            label3.TabIndex = 12;
            label3.Text = "Fecha de observacion:";
            // 
            // dtpFechaObservacion
            // 
            dtpFechaObservacion.Location = new Point(320, 174);
            dtpFechaObservacion.Name = "dtpFechaObservacion";
            dtpFechaObservacion.Size = new Size(234, 23);
            dtpFechaObservacion.TabIndex = 11;
            // 
            // lblMatriculaValor
            // 
            lblMatriculaValor.AutoSize = true;
            lblMatriculaValor.Location = new Point(414, 111);
            lblMatriculaValor.Name = "lblMatriculaValor";
            lblMatriculaValor.Size = new Size(72, 15);
            lblMatriculaValor.TabIndex = 10;
            lblMatriculaValor.Text = "-------------";
            lblMatriculaValor.Click += lblMatriculaValor_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(320, 111);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 9;
            label2.Text = "Matricula:";
            // 
            // lblAlumnoValor
            // 
            lblAlumnoValor.AutoSize = true;
            lblAlumnoValor.Location = new Point(414, 85);
            lblAlumnoValor.Name = "lblAlumnoValor";
            lblAlumnoValor.Size = new Size(77, 15);
            lblAlumnoValor.TabIndex = 8;
            lblAlumnoValor.Text = "--------------";
            lblAlumnoValor.Click += lblAlumnoValor_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(320, 85);
            label1.Name = "label1";
            label1.Size = new Size(56, 15);
            label1.TabIndex = 7;
            label1.Text = "Alumno: ";
            // 
            // dgvAlumnos
            // 
            dgvAlumnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlumnos.Location = new Point(17, 54);
            dgvAlumnos.Name = "dgvAlumnos";
            dgvAlumnos.Size = new Size(281, 287);
            dgvAlumnos.TabIndex = 0;
            dgvAlumnos.CellContentClick += dgvAlumnos_CellContentClick;
            // 
            // btnGuardarObservacion
            // 
            btnGuardarObservacion.BackColor = SystemColors.ActiveCaption;
            btnGuardarObservacion.FlatAppearance.BorderSize = 0;
            btnGuardarObservacion.FlatStyle = FlatStyle.Flat;
            btnGuardarObservacion.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardarObservacion.Location = new Point(595, 369);
            btnGuardarObservacion.Name = "btnGuardarObservacion";
            btnGuardarObservacion.Size = new Size(193, 65);
            btnGuardarObservacion.TabIndex = 8;
            btnGuardarObservacion.Text = "Guardar observacion";
            btnGuardarObservacion.UseVisualStyleBackColor = false;
            btnGuardarObservacion.Click += btnGuardarObservacion_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnQuimica);
            panel1.Controls.Add(btnGeografia);
            panel1.Controls.Add(btnHistoria);
            panel1.Controls.Add(btnEspanol);
            panel1.Controls.Add(btnMatematicas);
            panel1.Controls.Add(btnBiologia);
            panel1.Location = new Point(12, 7);
            panel1.Name = "panel1";
            panel1.Size = new Size(185, 436);
            panel1.TabIndex = 7;
            // 
            // btnQuimica
            // 
            btnQuimica.BackColor = SystemColors.ActiveCaption;
            btnQuimica.FlatAppearance.BorderSize = 0;
            btnQuimica.FlatStyle = FlatStyle.Flat;
            btnQuimica.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnQuimica.Location = new Point(-8, 362);
            btnQuimica.Name = "btnQuimica";
            btnQuimica.Size = new Size(193, 65);
            btnQuimica.TabIndex = 4;
            btnQuimica.Text = "Quimica";
            btnQuimica.UseVisualStyleBackColor = false;
            btnQuimica.Click += btn_quimica_Click;
            // 
            // btnGeografia
            // 
            btnGeografia.BackColor = SystemColors.ActiveCaption;
            btnGeografia.FlatAppearance.BorderSize = 0;
            btnGeografia.FlatStyle = FlatStyle.Flat;
            btnGeografia.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGeografia.Location = new Point(-8, 291);
            btnGeografia.Name = "btnGeografia";
            btnGeografia.Size = new Size(193, 65);
            btnGeografia.TabIndex = 4;
            btnGeografia.Text = "Geografia";
            btnGeografia.UseVisualStyleBackColor = false;
            btnGeografia.Click += btnGeografia_Click;
            // 
            // btnHistoria
            // 
            btnHistoria.BackColor = SystemColors.ActiveCaption;
            btnHistoria.FlatAppearance.BorderSize = 0;
            btnHistoria.FlatStyle = FlatStyle.Flat;
            btnHistoria.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHistoria.Location = new Point(-8, 220);
            btnHistoria.Name = "btnHistoria";
            btnHistoria.Size = new Size(193, 65);
            btnHistoria.TabIndex = 4;
            btnHistoria.Text = "Historia";
            btnHistoria.UseVisualStyleBackColor = false;
            btnHistoria.Click += btnHistoria_Click;
            // 
            // btnEspanol
            // 
            btnEspanol.BackColor = SystemColors.ActiveCaption;
            btnEspanol.FlatAppearance.BorderSize = 0;
            btnEspanol.FlatStyle = FlatStyle.Flat;
            btnEspanol.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEspanol.Location = new Point(-8, 78);
            btnEspanol.Name = "btnEspanol";
            btnEspanol.Size = new Size(193, 65);
            btnEspanol.TabIndex = 3;
            btnEspanol.Text = "Español";
            btnEspanol.UseVisualStyleBackColor = false;
            // 
            // btnMatematicas
            // 
            btnMatematicas.BackColor = SystemColors.ActiveCaption;
            btnMatematicas.FlatAppearance.BorderSize = 0;
            btnMatematicas.FlatStyle = FlatStyle.Flat;
            btnMatematicas.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMatematicas.Location = new Point(-8, 7);
            btnMatematicas.Name = "btnMatematicas";
            btnMatematicas.Size = new Size(193, 65);
            btnMatematicas.TabIndex = 3;
            btnMatematicas.Text = "Matematicas";
            btnMatematicas.UseVisualStyleBackColor = false;
            btnMatematicas.Click += btn_matematicas_Click;
            // 
            // btnBiologia
            // 
            btnBiologia.BackColor = SystemColors.ActiveCaption;
            btnBiologia.FlatAppearance.BorderSize = 0;
            btnBiologia.FlatStyle = FlatStyle.Flat;
            btnBiologia.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBiologia.Location = new Point(-8, 149);
            btnBiologia.Name = "btnBiologia";
            btnBiologia.Size = new Size(193, 65);
            btnBiologia.TabIndex = 3;
            btnBiologia.Text = "Biologia";
            btnBiologia.UseVisualStyleBackColor = false;
            btnBiologia.Click += btnBiologia_Click;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel2);
            Controls.Add(btnGuardarObservacion);
            Controls.Add(panel1);
            Name = "Form5";
            Text = "Form5";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private VScrollBar vScrollBar1;
        private Label lblMateriaValor;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox txtObservacion;
        private TextBox txb_observacion;
        private Label label3;
        private DateTimePicker dtpFechaObservacion;
        private Label lblMatriculaValor;
        private Label label2;
        private Label lblAlumnoValor;
        private Label label1;
        private DataGridView dgvAlumnos;
        private Button btnGuardarObservacion;
        private Panel panel1;
        private Button btnQuimica;
        private Button btnGeografia;
        private Button btnHistoria;
        private Button btnEspanol;
        private Button btnMatematicas;
        private Button btnBiologia;
    }
}