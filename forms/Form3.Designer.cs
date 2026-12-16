namespace forms
{
    partial class Form3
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
            btn_finalizar = new Button();
            panel2 = new Panel();
            dgvCalificaciones = new DataGridView();
            panel1 = new Panel();
            btn_quimica = new Button();
            btn_geografia = new Button();
            btn_historia = new Button();
            btn_espanol = new Button();
            btn_matematicas = new Button();
            btn_biologia = new Button();
            btn_regresar1 = new Button();
            lb_calificaciones = new Label();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCalificaciones).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btn_finalizar
            // 
            btn_finalizar.BackColor = SystemColors.ActiveCaption;
            btn_finalizar.FlatAppearance.BorderSize = 0;
            btn_finalizar.FlatStyle = FlatStyle.Flat;
            btn_finalizar.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_finalizar.Location = new Point(448, 519);
            btn_finalizar.Margin = new Padding(3, 4, 3, 4);
            btn_finalizar.Name = "btn_finalizar";
            btn_finalizar.Size = new Size(221, 71);
            btn_finalizar.TabIndex = 8;
            btn_finalizar.Text = "Finalizar captura";
            btn_finalizar.UseVisualStyleBackColor = false;
            btn_finalizar.Click += btn_finalizar_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvCalificaciones);
            panel2.Location = new Point(238, 84);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(669, 427);
            panel2.TabIndex = 7;
            // 
            // dgvCalificaciones
            // 
            dgvCalificaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCalificaciones.Location = new Point(16, 13);
            dgvCalificaciones.Name = "dgvCalificaciones";
            dgvCalificaciones.RowHeadersWidth = 51;
            dgvCalificaciones.Size = new Size(653, 415);
            dgvCalificaciones.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(btn_quimica);
            panel1.Controls.Add(btn_geografia);
            panel1.Controls.Add(btn_historia);
            panel1.Controls.Add(btn_espanol);
            panel1.Controls.Add(btn_matematicas);
            panel1.Controls.Add(btn_biologia);
            panel1.Location = new Point(8, 9);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(211, 581);
            panel1.TabIndex = 6;
            panel1.Paint += panel1_Paint;
            // 
            // btn_quimica
            // 
            btn_quimica.BackColor = SystemColors.ActiveCaption;
            btn_quimica.FlatAppearance.BorderSize = 0;
            btn_quimica.FlatStyle = FlatStyle.Flat;
            btn_quimica.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_quimica.Location = new Point(-10, 428);
            btn_quimica.Margin = new Padding(3, 4, 3, 4);
            btn_quimica.Name = "btn_quimica";
            btn_quimica.Size = new Size(221, 60);
            btn_quimica.TabIndex = 4;
            btn_quimica.Text = "Quimica";
            btn_quimica.UseVisualStyleBackColor = false;
            btn_quimica.Click += btn_quimica_Click;
            // 
            // btn_geografia
            // 
            btn_geografia.BackColor = SystemColors.ActiveCaption;
            btn_geografia.FlatAppearance.BorderSize = 0;
            btn_geografia.FlatStyle = FlatStyle.Flat;
            btn_geografia.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_geografia.Location = new Point(-10, 360);
            btn_geografia.Margin = new Padding(3, 4, 3, 4);
            btn_geografia.Name = "btn_geografia";
            btn_geografia.Size = new Size(221, 60);
            btn_geografia.TabIndex = 4;
            btn_geografia.Text = "Geografia";
            btn_geografia.UseVisualStyleBackColor = false;
            btn_geografia.Click += btn_geografia_Click;
            // 
            // btn_historia
            // 
            btn_historia.BackColor = SystemColors.ActiveCaption;
            btn_historia.FlatAppearance.BorderSize = 0;
            btn_historia.FlatStyle = FlatStyle.Flat;
            btn_historia.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_historia.Location = new Point(-10, 292);
            btn_historia.Margin = new Padding(3, 4, 3, 4);
            btn_historia.Name = "btn_historia";
            btn_historia.Size = new Size(221, 60);
            btn_historia.TabIndex = 4;
            btn_historia.Text = "Historia";
            btn_historia.UseVisualStyleBackColor = false;
            btn_historia.Click += btn_historia_Click;
            // 
            // btn_espanol
            // 
            btn_espanol.BackColor = SystemColors.ActiveCaption;
            btn_espanol.FlatAppearance.BorderSize = 0;
            btn_espanol.FlatStyle = FlatStyle.Flat;
            btn_espanol.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_espanol.Location = new Point(-10, 156);
            btn_espanol.Margin = new Padding(3, 4, 3, 4);
            btn_espanol.Name = "btn_espanol";
            btn_espanol.Size = new Size(221, 60);
            btn_espanol.TabIndex = 3;
            btn_espanol.Text = "Español";
            btn_espanol.UseVisualStyleBackColor = false;
            btn_espanol.Click += btn_espanol_Click;
            // 
            // btn_matematicas
            // 
            btn_matematicas.BackColor = SystemColors.ActiveCaption;
            btn_matematicas.FlatAppearance.BorderSize = 0;
            btn_matematicas.FlatStyle = FlatStyle.Flat;
            btn_matematicas.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_matematicas.Location = new Point(-10, 88);
            btn_matematicas.Margin = new Padding(3, 4, 3, 4);
            btn_matematicas.Name = "btn_matematicas";
            btn_matematicas.Size = new Size(221, 60);
            btn_matematicas.TabIndex = 3;
            btn_matematicas.Text = "Matematicas";
            btn_matematicas.UseVisualStyleBackColor = false;
            btn_matematicas.Click += btn_matematicas_Click;
            // 
            // btn_biologia
            // 
            btn_biologia.BackColor = SystemColors.ActiveCaption;
            btn_biologia.FlatAppearance.BorderSize = 0;
            btn_biologia.FlatStyle = FlatStyle.Flat;
            btn_biologia.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_biologia.Location = new Point(-10, 224);
            btn_biologia.Margin = new Padding(3, 4, 3, 4);
            btn_biologia.Name = "btn_biologia";
            btn_biologia.Size = new Size(221, 60);
            btn_biologia.TabIndex = 3;
            btn_biologia.Text = "Biologia";
            btn_biologia.UseVisualStyleBackColor = false;
            btn_biologia.Click += btn_biologia_Click;
            // 
            // btn_regresar1
            // 
            btn_regresar1.BackColor = SystemColors.ActiveCaption;
            btn_regresar1.FlatAppearance.BorderSize = 0;
            btn_regresar1.FlatStyle = FlatStyle.Flat;
            btn_regresar1.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_regresar1.Location = new Point(686, 519);
            btn_regresar1.Margin = new Padding(3, 4, 3, 4);
            btn_regresar1.Name = "btn_regresar1";
            btn_regresar1.Size = new Size(221, 71);
            btn_regresar1.TabIndex = 9;
            btn_regresar1.Text = "Regresar";
            btn_regresar1.UseVisualStyleBackColor = false;
            btn_regresar1.Click += btn_regresar1_Click;
            // 
            // lb_calificaciones
            // 
            lb_calificaciones.AutoSize = true;
            lb_calificaciones.Font = new Font("Segoe UI", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb_calificaciones.Location = new Point(378, 9);
            lb_calificaciones.Name = "lb_calificaciones";
            lb_calificaciones.Size = new Size(376, 62);
            lb_calificaciones.TabIndex = 10;
            lb_calificaciones.Text = "CALIFICACIONES";
            lb_calificaciones.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(lb_calificaciones);
            Controls.Add(btn_regresar1);
            Controls.Add(btn_finalizar);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form3";
            Text = "Form3";
            Load += Form3_Load;
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCalificaciones).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button btn_finalizar;
        private Panel panel2;
        private Panel panel1;
        private Button btn_matematicas;
        private Button btn_espanol;
        private Button btn_biologia;
        private Button btn_quimica;
        private Button btn_geografia;
        private Button btn_historia;
        private Button btn_regresar1;
        private Label lb_calificaciones;
        private DataGridView dgvCalificaciones;
    }
}