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
            vScrollBar1 = new VScrollBar();
            lbl_materia_seleccionada = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            txb_observacion = new TextBox();
            label3 = new Label();
            dtp_fecha_observacion = new DateTimePicker();
            lbl_matricula_seleccionada = new Label();
            label2 = new Label();
            lbl_alumno_seleccionado = new Label();
            label1 = new Label();
            dgvAlumnos = new DataGridView();
            btn_guardar_observacion = new Button();
            panel1 = new Panel();
            btn_quimica = new Button();
            btn_geografia = new Button();
            btn_historia = new Button();
            btn_espanol = new Button();
            btn_matematicas = new Button();
            btn_biologia = new Button();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(vScrollBar1);
            panel2.Controls.Add(lbl_materia_seleccionada);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(txb_observacion);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(dtp_fecha_observacion);
            panel2.Controls.Add(lbl_matricula_seleccionada);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(lbl_alumno_seleccionado);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(dgvAlumnos);
            panel2.Location = new Point(210, 10);
            panel2.Name = "panel2";
            panel2.Size = new Size(578, 353);
            panel2.TabIndex = 9;
            // 
            // vScrollBar1
            // 
            vScrollBar1.Location = new Point(552, 0);
            vScrollBar1.Name = "vScrollBar1";
            vScrollBar1.Size = new Size(15, 450);
            vScrollBar1.TabIndex = 18;
            // 
            // lbl_materia_seleccionada
            // 
            lbl_materia_seleccionada.AutoSize = true;
            lbl_materia_seleccionada.Location = new Point(398, 54);
            lbl_materia_seleccionada.Name = "lbl_materia_seleccionada";
            lbl_materia_seleccionada.Size = new Size(77, 15);
            lbl_materia_seleccionada.TabIndex = 17;
            lbl_materia_seleccionada.Text = "--------------";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(304, 54);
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
            label4.Location = new Point(304, 211);
            label4.Name = "label4";
            label4.Size = new Size(115, 15);
            label4.TabIndex = 14;
            label4.Text = "Escribir observacion:";
            // 
            // txb_observacion
            // 
            txb_observacion.Location = new Point(304, 253);
            txb_observacion.Multiline = true;
            txb_observacion.Name = "txb_observacion";
            txb_observacion.Size = new Size(234, 119);
            txb_observacion.TabIndex = 13;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(304, 140);
            label3.Name = "label3";
            label3.Size = new Size(124, 15);
            label3.TabIndex = 12;
            label3.Text = "Fecha de observacion:";
            // 
            // dtp_fecha_observacion
            // 
            dtp_fecha_observacion.Location = new Point(304, 174);
            dtp_fecha_observacion.Name = "dtp_fecha_observacion";
            dtp_fecha_observacion.Size = new Size(234, 23);
            dtp_fecha_observacion.TabIndex = 11;
            // 
            // lbl_matricula_seleccionada
            // 
            lbl_matricula_seleccionada.AutoSize = true;
            lbl_matricula_seleccionada.Location = new Point(398, 107);
            lbl_matricula_seleccionada.Name = "lbl_matricula_seleccionada";
            lbl_matricula_seleccionada.Size = new Size(72, 15);
            lbl_matricula_seleccionada.TabIndex = 10;
            lbl_matricula_seleccionada.Text = "-------------";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(304, 107);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 9;
            label2.Text = "Matricula:";
            // 
            // lbl_alumno_seleccionado
            // 
            lbl_alumno_seleccionado.AutoSize = true;
            lbl_alumno_seleccionado.Location = new Point(398, 81);
            lbl_alumno_seleccionado.Name = "lbl_alumno_seleccionado";
            lbl_alumno_seleccionado.Size = new Size(77, 15);
            lbl_alumno_seleccionado.TabIndex = 8;
            lbl_alumno_seleccionado.Text = "--------------";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(304, 81);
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
            dgvAlumnos.Size = new Size(268, 382);
            dgvAlumnos.TabIndex = 0;
            // 
            // btn_guardar_observacion
            // 
            btn_guardar_observacion.BackColor = SystemColors.ActiveCaption;
            btn_guardar_observacion.FlatAppearance.BorderSize = 0;
            btn_guardar_observacion.FlatStyle = FlatStyle.Flat;
            btn_guardar_observacion.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_guardar_observacion.Location = new Point(595, 369);
            btn_guardar_observacion.Name = "btn_guardar_observacion";
            btn_guardar_observacion.Size = new Size(193, 65);
            btn_guardar_observacion.TabIndex = 8;
            btn_guardar_observacion.Text = "Guardar observacion";
            btn_guardar_observacion.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(btn_quimica);
            panel1.Controls.Add(btn_geografia);
            panel1.Controls.Add(btn_historia);
            panel1.Controls.Add(btn_espanol);
            panel1.Controls.Add(btn_matematicas);
            panel1.Controls.Add(btn_biologia);
            panel1.Location = new Point(12, 7);
            panel1.Name = "panel1";
            panel1.Size = new Size(185, 436);
            panel1.TabIndex = 7;
            // 
            // btn_quimica
            // 
            btn_quimica.BackColor = SystemColors.ActiveCaption;
            btn_quimica.FlatAppearance.BorderSize = 0;
            btn_quimica.FlatStyle = FlatStyle.Flat;
            btn_quimica.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_quimica.Location = new Point(-8, 362);
            btn_quimica.Name = "btn_quimica";
            btn_quimica.Size = new Size(193, 65);
            btn_quimica.TabIndex = 4;
            btn_quimica.Text = "Quimica";
            btn_quimica.UseVisualStyleBackColor = false;
            // 
            // btn_geografia
            // 
            btn_geografia.BackColor = SystemColors.ActiveCaption;
            btn_geografia.FlatAppearance.BorderSize = 0;
            btn_geografia.FlatStyle = FlatStyle.Flat;
            btn_geografia.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_geografia.Location = new Point(-8, 291);
            btn_geografia.Name = "btn_geografia";
            btn_geografia.Size = new Size(193, 65);
            btn_geografia.TabIndex = 4;
            btn_geografia.Text = "Geografia";
            btn_geografia.UseVisualStyleBackColor = false;
            // 
            // btn_historia
            // 
            btn_historia.BackColor = SystemColors.ActiveCaption;
            btn_historia.FlatAppearance.BorderSize = 0;
            btn_historia.FlatStyle = FlatStyle.Flat;
            btn_historia.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_historia.Location = new Point(-8, 220);
            btn_historia.Name = "btn_historia";
            btn_historia.Size = new Size(193, 65);
            btn_historia.TabIndex = 4;
            btn_historia.Text = "Historia";
            btn_historia.UseVisualStyleBackColor = false;
            // 
            // btn_espanol
            // 
            btn_espanol.BackColor = SystemColors.ActiveCaption;
            btn_espanol.FlatAppearance.BorderSize = 0;
            btn_espanol.FlatStyle = FlatStyle.Flat;
            btn_espanol.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_espanol.Location = new Point(-8, 78);
            btn_espanol.Name = "btn_espanol";
            btn_espanol.Size = new Size(193, 65);
            btn_espanol.TabIndex = 3;
            btn_espanol.Text = "Español";
            btn_espanol.UseVisualStyleBackColor = false;
            // 
            // btn_matematicas
            // 
            btn_matematicas.BackColor = SystemColors.ActiveCaption;
            btn_matematicas.FlatAppearance.BorderSize = 0;
            btn_matematicas.FlatStyle = FlatStyle.Flat;
            btn_matematicas.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_matematicas.Location = new Point(-8, 7);
            btn_matematicas.Name = "btn_matematicas";
            btn_matematicas.Size = new Size(193, 65);
            btn_matematicas.TabIndex = 3;
            btn_matematicas.Text = "Matematicas";
            btn_matematicas.UseVisualStyleBackColor = false;
            // 
            // btn_biologia
            // 
            btn_biologia.BackColor = SystemColors.ActiveCaption;
            btn_biologia.FlatAppearance.BorderSize = 0;
            btn_biologia.FlatStyle = FlatStyle.Flat;
            btn_biologia.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_biologia.Location = new Point(-8, 149);
            btn_biologia.Name = "btn_biologia";
            btn_biologia.Size = new Size(193, 65);
            btn_biologia.TabIndex = 3;
            btn_biologia.Text = "Biologia";
            btn_biologia.UseVisualStyleBackColor = false;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel2);
            Controls.Add(btn_guardar_observacion);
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
        private Label lbl_materia_seleccionada;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox txb_observacion;
        private Label label3;
        private DateTimePicker dtp_fecha_observacion;
        private Label lbl_matricula_seleccionada;
        private Label label2;
        private Label lbl_alumno_seleccionado;
        private Label label1;
        private DataGridView dgvAlumnos;
        private Button btn_guardar_observacion;
        private Panel panel1;
        private Button btn_quimica;
        private Button btn_geografia;
        private Button btn_historia;
        private Button btn_espanol;
        private Button btn_matematicas;
        private Button btn_biologia;
    }
}