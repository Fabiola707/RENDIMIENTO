namespace forms
{
    partial class Form6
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
            pictureBox1 = new PictureBox();
            btn_inicio_sesion = new Button();
            txt_username = new TextBox();
            txt_contraseña = new TextBox();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ActiveCaption;
            pictureBox1.Location = new Point(218, 65);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(337, 321);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btn_inicio_sesion
            // 
            btn_inicio_sesion.FlatAppearance.BorderSize = 0;
            btn_inicio_sesion.FlatStyle = FlatStyle.Flat;
            btn_inicio_sesion.Location = new Point(263, 299);
            btn_inicio_sesion.Name = "btn_inicio_sesion";
            btn_inicio_sesion.Size = new Size(248, 70);
            btn_inicio_sesion.TabIndex = 1;
            btn_inicio_sesion.Text = "INICIAR SESIÓN";
            btn_inicio_sesion.UseVisualStyleBackColor = true;
            // 
            // txt_username
            // 
            txt_username.Location = new Point(263, 168);
            txt_username.Name = "txt_username";
            txt_username.Size = new Size(247, 23);
            txt_username.TabIndex = 2;
            // 
            // txt_contraseña
            // 
            txt_contraseña.Location = new Point(263, 242);
            txt_contraseña.Name = "txt_contraseña";
            txt_contraseña.Size = new Size(247, 23);
            txt_contraseña.TabIndex = 3;
            txt_contraseña.TextChanged += textBox2_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(263, 126);
            label1.Name = "label1";
            label1.Size = new Size(189, 15);
            label1.TabIndex = 4;
            label1.Text = "CORREO O NOMBRE DE USUARIO:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(263, 212);
            label2.Name = "label2";
            label2.Size = new Size(87, 15);
            label2.TabIndex = 5;
            label2.Text = "CONTRASEÑA:";
            label2.Click += label2_Click;
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txt_contraseña);
            Controls.Add(txt_username);
            Controls.Add(btn_inicio_sesion);
            Controls.Add(pictureBox1);
            Name = "Form6";
            Text = "Form6";
            Load += Form6_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btn_inicio_sesion;
        private TextBox txt_username;
        private TextBox txt_contraseña;
        private Label label1;
        private Label label2;
    }
}