namespace forms
{
    partial class Form4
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
            btn_regresar1 = new Button();
            label1 = new Label();
            this.cmb_alumno = new ComboBox();
            this.lbl_promedio = new Label();
            lbl_estado = new Label();
            fileSystemWatcher1 = new FileSystemWatcher();
            mySqlDataAdapter1 = new MySql.Data.MySqlClient.MySqlDataAdapter();
            lbl_prom = new Label();
            lbl_estad = new Label();
            lbl_parciales = new Label();
            lbl_promed = new Label();
            label4 = new Label();
            label5 = new Label();
            dgv_parciales = new DataGridView();
            dgv_materias = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgv_parciales).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgv_materias).BeginInit();
            SuspendLayout();
            // 
            // btn_regresar1
            // 
            btn_regresar1.BackColor = SystemColors.ActiveCaption;
            btn_regresar1.FlatAppearance.BorderSize = 0;
            btn_regresar1.FlatStyle = FlatStyle.Flat;
            btn_regresar1.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_regresar1.Location = new Point(632, 565);
            btn_regresar1.Margin = new Padding(3, 4, 3, 4);
            btn_regresar1.Name = "btn_regresar1";
            btn_regresar1.Size = new Size(98, 39);
            btn_regresar1.TabIndex = 13;
            btn_regresar1.Text = "Regresar";
            btn_regresar1.UseVisualStyleBackColor = false;
            btn_regresar1.Click += btn_regresar1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(99, 25);
            label1.Name = "label1";
            label1.Size = new Size(192, 20);
            label1.TabIndex = 14;
            label1.Text = "SEGUIMIENTO ACADEMICO";
            // 
            // cmb_alumno
            // 
            this.cmb_alumno.Cursor = Cursors.Hand;
            this.cmb_alumno.FormattingEnabled = true;
            this.cmb_alumno.Location = new Point(102, 67);
            this.cmb_alumno.Name = "cmb_alumno";
            this.cmb_alumno.Size = new Size(623, 28);
            this.cmb_alumno.TabIndex = 15;
            this.cmb_alumno.Text = "                                                         --Seleccionar alumno--";
            // 
            // lbl_promedio
            // 
            this.lbl_promedio.AutoSize = true;
            this.lbl_promedio.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.lbl_promedio.Location = new Point(102, 158);
            this.lbl_promedio.Name = "lbl_promedio";
            this.lbl_promedio.Size = new Size(39, 38);
            this.lbl_promedio.TabIndex = 16;
            this.lbl_promedio.Text = "--";
            // 
            // lbl_estado
            // 
            lbl_estado.AutoSize = true;
            lbl_estado.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_estado.Location = new Point(671, 158);
            lbl_estado.Name = "lbl_estado";
            lbl_estado.Size = new Size(39, 38);
            lbl_estado.TabIndex = 17;
            lbl_estado.Text = "--";
            // 
            // fileSystemWatcher1
            // 
            fileSystemWatcher1.EnableRaisingEvents = true;
            fileSystemWatcher1.SynchronizingObject = this;
            // 
            // mySqlDataAdapter1
            // 
            mySqlDataAdapter1.DeleteCommand = null;
            mySqlDataAdapter1.InsertCommand = null;
            mySqlDataAdapter1.SelectCommand = null;
            mySqlDataAdapter1.UpdateCommand = null;
            // 
            // lbl_prom
            // 
            lbl_prom.AutoSize = true;
            lbl_prom.Location = new Point(102, 120);
            lbl_prom.Name = "lbl_prom";
            lbl_prom.Size = new Size(74, 20);
            lbl_prom.TabIndex = 18;
            lbl_prom.Text = "Promedio";
            // 
            // lbl_estad
            // 
            lbl_estad.AutoSize = true;
            lbl_estad.Location = new Point(671, 120);
            lbl_estad.Name = "lbl_estad";
            lbl_estad.Size = new Size(54, 20);
            lbl_estad.TabIndex = 19;
            lbl_estad.Text = "Estado";
            // 
            // lbl_parciales
            // 
            lbl_parciales.AutoSize = true;
            lbl_parciales.Location = new Point(102, 215);
            lbl_parciales.Name = "lbl_parciales";
            lbl_parciales.Size = new Size(52, 20);
            lbl_parciales.TabIndex = 20;
            lbl_parciales.Text = "Parcial";
            // 
            // lbl_promed
            // 
            lbl_promed.AutoSize = true;
            lbl_promed.Location = new Point(614, 215);
            lbl_promed.Name = "lbl_promed";
            lbl_promed.Size = new Size(74, 20);
            lbl_promed.TabIndex = 21;
            lbl_promed.Text = "Promedio";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(614, 376);
            label4.Name = "label4";
            label4.Size = new Size(86, 20);
            label4.TabIndex = 23;
            label4.Text = "Calificación";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(102, 376);
            label5.Name = "label5";
            label5.Size = new Size(60, 20);
            label5.TabIndex = 22;
            label5.Text = "Materia";
            // 
            // dgv_parciales
            // 
            dgv_parciales.AllowUserToAddRows = false;
            dgv_parciales.AllowUserToDeleteRows = false;
            dgv_parciales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_parciales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_parciales.Location = new Point(99, 251);
            dgv_parciales.Name = "dgv_parciales";
            dgv_parciales.ReadOnly = true;
            dgv_parciales.RowHeadersVisible = false;
            dgv_parciales.RowHeadersWidth = 51;
            dgv_parciales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_parciales.Size = new Size(626, 110);
            dgv_parciales.TabIndex = 24;
            // 
            // dgv_materias
            // 
            dgv_materias.AllowUserToAddRows = false;
            dgv_materias.AllowUserToDeleteRows = false;
            dgv_materias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_materias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_materias.Location = new Point(99, 416);
            dgv_materias.Name = "dgv_materias";
            dgv_materias.ReadOnly = true;
            dgv_materias.RowHeadersVisible = false;
            dgv_materias.RowHeadersWidth = 51;
            dgv_materias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_materias.Size = new Size(631, 129);
            dgv_materias.TabIndex = 25;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1042, 617);
            Controls.Add(dgv_materias);
            Controls.Add(dgv_parciales);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(lbl_promed);
            Controls.Add(lbl_parciales);
            Controls.Add(lbl_estad);
            Controls.Add(lbl_prom);
            Controls.Add(lbl_estado);
            Controls.Add(this.lbl_promedio);
            Controls.Add(this.cmb_alumno);
            Controls.Add(label1);
            Controls.Add(btn_regresar1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form4";
            Text = "Form4";
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgv_parciales).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgv_materias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btn_regresar1;
        private Label label1;
        private ComboBox cmb_alumno;
        private Label lbl_promedio;
        private ComboBox cmbAlumno;
        private Label lblPromedio;
        private Label lbl_estado;
        private FileSystemWatcher fileSystemWatcher1;
        private Label lbl_prom;
        private MySql.Data.MySqlClient.MySqlDataAdapter mySqlDataAdapter1;
        private Label label4;
        private Label label5;
        private Label label3;
        private Label label2;
        private Label lbl_estad;
        private Label lbl_parciales;
        private Label lbl_promed;
        private DataGridView dataGridView2;
        private DataGridView dgv_parciales;
        private DataGridView dgv_materias;
    }
}