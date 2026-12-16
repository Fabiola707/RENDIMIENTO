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
            label1 = new Label();
            label2 = new Label();
            txt_username = new TextBox();
            btn_inicio_sesion = new Button();
            pictureBox1 = new PictureBox();
            txt_contraseña = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.RosyBrown;
            label1.Location = new Point(293, 151);
            label1.Name = "label1";
            label1.Size = new Size(120, 15);
            label1.TabIndex = 0;
            label1.Text = "CORREO O USUARIO:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.RosyBrown;
            label2.Location = new Point(293, 220);
            label2.Name = "label2";
            label2.Size = new Size(87, 15);
            label2.TabIndex = 1;
            label2.Text = "CONTRASEÑA:";
            // 
            // txt_username
            // 
            txt_username.Location = new Point(293, 179);
            txt_username.Name = "txt_username";
            txt_username.Size = new Size(192, 23);
            txt_username.TabIndex = 4;
            txt_username.TextChanged += txt_username_TextChanged;
            // 
            // btn_inicio_sesion
            // 
            btn_inicio_sesion.BackColor = SystemColors.ActiveCaptionText;
            btn_inicio_sesion.FlatAppearance.BorderSize = 0;
            btn_inicio_sesion.FlatStyle = FlatStyle.Flat;
            btn_inicio_sesion.ForeColor = SystemColors.ActiveCaption;
            btn_inicio_sesion.Location = new Point(293, 319);
            btn_inicio_sesion.Name = "btn_inicio_sesion";
            btn_inicio_sesion.Size = new Size(192, 43);
            btn_inicio_sesion.TabIndex = 5;
            btn_inicio_sesion.Text = "INCIAR SESIÓN";
            btn_inicio_sesion.UseVisualStyleBackColor = false;
            btn_inicio_sesion.Click += btn_inicio_sesion_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.RosyBrown;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(234, 42);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(315, 370);
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // txt_contraseña
            // 
            txt_contraseña.Location = new Point(293, 256);
            txt_contraseña.Name = "txt_contraseña";
            txt_contraseña.Size = new Size(192, 23);
            txt_contraseña.TabIndex = 7;
            txt_contraseña.TextChanged += txt_contraseña_TextChanged;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Pink;
            ClientSize = new Size(800, 450);
            Controls.Add(txt_contraseña);
            Controls.Add(btn_inicio_sesion);
            Controls.Add(txt_username);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "Login";
            Text = "Form6";
            Load += Form6_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txt_username;
        private Button btn_inicio_sesion;
        private PictureBox pictureBox1;
        private TextBox txt_contraseña;
    }
}