
namespace forms
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnl_contenido = new Panel();
            panel1 = new Panel();
            btn_quimica = new Button();
            btn_geografia = new Button();
            btn_historia = new Button();
            btn_espanol = new Button();
            btn_matematicas = new Button();
            btn_biologia = new Button();
            btn_guardar_asistencia = new Button();
            btn_regresar1 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnl_contenido
            // 
            pnl_contenido.BackColor = SystemColors.ControlDark;
            pnl_contenido.Location = new Point(245, 9);
            pnl_contenido.Margin = new Padding(3, 4, 3, 4);
            pnl_contenido.Name = "pnl_contenido";
            pnl_contenido.Size = new Size(659, 464);
            pnl_contenido.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.Controls.Add(btn_quimica);
            panel1.Controls.Add(btn_geografia);
            panel1.Controls.Add(btn_historia);
            panel1.Controls.Add(btn_espanol);
            panel1.Controls.Add(btn_matematicas);
            panel1.Controls.Add(btn_biologia);
            panel1.Location = new Point(11, 9);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(211, 581);
            panel1.TabIndex = 2;
            // 
            // btn_quimica
            // 
            btn_quimica.BackColor = SystemColors.ActiveCaption;
            btn_quimica.FlatStyle = FlatStyle.Flat;
            btn_quimica.Font = new Font("Perpetua", 12F);
            btn_quimica.Location = new Point(-10, 389);
            btn_quimica.Name = "btn_quimica";
            btn_quimica.Size = new Size(221, 60);
            btn_quimica.TabIndex = 0;
            btn_quimica.Text = "Quimica";
            btn_quimica.UseVisualStyleBackColor = false;
            btn_quimica.Click += btn_quimica_Click;
            // 
            // btn_geografia
            // 
            btn_geografia.BackColor = SystemColors.ActiveCaption;
            btn_geografia.FlatStyle = FlatStyle.Flat;
            btn_geografia.Font = new Font("Perpetua", 12F);
            btn_geografia.Location = new Point(-10, 323);
            btn_geografia.Name = "btn_geografia";
            btn_geografia.Size = new Size(221, 60);
            btn_geografia.TabIndex = 1;
            btn_geografia.Text = "Geografia";
            btn_geografia.UseVisualStyleBackColor = false;
            btn_geografia.Click += btn_geografia_Click;
            // 
            // btn_historia
            // 
            btn_historia.BackColor = SystemColors.ActiveCaption;
            btn_historia.FlatStyle = FlatStyle.Flat;
            btn_historia.Font = new Font("Perpetua", 12F);
            btn_historia.Location = new Point(-10, 257);
            btn_historia.Name = "btn_historia";
            btn_historia.Size = new Size(221, 60);
            btn_historia.TabIndex = 2;
            btn_historia.Text = "Historia";
            btn_historia.UseVisualStyleBackColor = false;
            btn_historia.Click += btn_historia_Click;
            // 
            // btn_espanol
            // 
            btn_espanol.BackColor = SystemColors.ActiveCaption;
            btn_espanol.FlatStyle = FlatStyle.Flat;
            btn_espanol.Font = new Font("Perpetua", 12F);
            btn_espanol.Location = new Point(-10, 125);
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
            btn_matematicas.FlatStyle = FlatStyle.Flat;
            btn_matematicas.Font = new Font("Perpetua", 12F);
            btn_matematicas.Location = new Point(-10, 59);
            btn_matematicas.Name = "btn_matematicas";
            btn_matematicas.Size = new Size(221, 60);
            btn_matematicas.TabIndex = 4;
            btn_matematicas.Text = "Matematicas";
            btn_matematicas.UseVisualStyleBackColor = false;
            btn_matematicas.Click += btn_matematicas_Click;
            // 
            // btn_biologia
            // 
            btn_biologia.BackColor = SystemColors.ActiveCaption;
            btn_biologia.FlatStyle = FlatStyle.Flat;
            btn_biologia.Font = new Font("Perpetua", 12F);
            btn_biologia.Location = new Point(-10, 191);
            btn_biologia.Name = "btn_biologia";
            btn_biologia.Size = new Size(221, 60);
            btn_biologia.TabIndex = 5;
            btn_biologia.Text = "Biologia";
            btn_biologia.UseVisualStyleBackColor = false;
            btn_biologia.Click += btn_biologia_Click;
            // 
            // btn_guardar_asistencia
            // 
            btn_guardar_asistencia.BackColor = SystemColors.ActiveCaption;
            btn_guardar_asistencia.FlatStyle = FlatStyle.Flat;
            btn_guardar_asistencia.Font = new Font("Perpetua", 12F);
            btn_guardar_asistencia.Location = new Point(456, 517);
            btn_guardar_asistencia.Name = "btn_guardar_asistencia";
            btn_guardar_asistencia.Size = new Size(221, 71);
            btn_guardar_asistencia.TabIndex = 1;
            btn_guardar_asistencia.Text = "Guardar asistencia";
            btn_guardar_asistencia.UseVisualStyleBackColor = false;
            btn_guardar_asistencia.Click += btn_guardar_asistencia_Click;
            // 
            // btn_regresar1
            // 
            btn_regresar1.BackColor = SystemColors.ActiveCaption;
            btn_regresar1.FlatStyle = FlatStyle.Flat;
            btn_regresar1.Font = new Font("Perpetua", 12F);
            btn_regresar1.Location = new Point(683, 517);
            btn_regresar1.Name = "btn_regresar1";
            btn_regresar1.Size = new Size(221, 71);
            btn_regresar1.TabIndex = 0;
            btn_regresar1.Text = "Regresar";
            btn_regresar1.UseVisualStyleBackColor = false;
            btn_regresar1.Click += btn_regresar1_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(btn_regresar1);
            Controls.Add(btn_guardar_asistencia);
            Controls.Add(pnl_contenido);
            Controls.Add(panel1);
            Name = "Form2";
            Text = "Form2";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnl_contenido;
        private Panel panel1;

        private Button btn_quimica;
        private Button btn_geografia;
        private Button btn_historia;
        private Button btn_espanol;
        private Button btn_matematicas;
        private Button btn_biologia;

        private Button btn_guardar_asistencia;
        private Button btn_regresar1;
    }
}
