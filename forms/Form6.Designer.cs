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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form6));
            label1 = new Label();
            label2 = new Label();
            txt_username = new TextBox();
            btn_inicio_sesion = new Button();
            pictureBox1 = new PictureBox();
            txt_contraseña = new TextBox();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.RosyBrown;
            label1.Location = new Point(179, 247);
            label1.Name = "label1";
            label1.Size = new Size(150, 20);
            label1.TabIndex = 0;
            label1.Text = "CORREO O USUARIO:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.RosyBrown;
            label2.Location = new Point(179, 312);
            label2.Name = "label2";
            label2.Size = new Size(107, 20);
            label2.TabIndex = 1;
            label2.Text = "CONTRASEÑA:";
            // 
            // txt_username
            // 
            txt_username.Location = new Point(179, 271);
            txt_username.Margin = new Padding(3, 4, 3, 4);
            txt_username.Name = "txt_username";
            txt_username.Size = new Size(219, 27);
            txt_username.TabIndex = 4;
            txt_username.TextChanged += txt_username_TextChanged;
            // 
            // btn_inicio_sesion
            // 
            btn_inicio_sesion.BackColor = SystemColors.ActiveCaptionText;
            btn_inicio_sesion.FlatAppearance.BorderSize = 0;
            btn_inicio_sesion.FlatStyle = FlatStyle.Flat;
            btn_inicio_sesion.ForeColor = SystemColors.ActiveCaption;
            btn_inicio_sesion.Location = new Point(179, 385);
            btn_inicio_sesion.Margin = new Padding(3, 4, 3, 4);
            btn_inicio_sesion.Name = "btn_inicio_sesion";
            btn_inicio_sesion.Size = new Size(219, 57);
            btn_inicio_sesion.TabIndex = 5;
            btn_inicio_sesion.Text = "INCIAR SESIÓN";
            btn_inicio_sesion.UseVisualStyleBackColor = false;
            btn_inicio_sesion.Click += btn_inicio_sesion_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.RosyBrown;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(111, 53);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(360, 493);
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // txt_contraseña
            // 
            txt_contraseña.Location = new Point(179, 336);
            txt_contraseña.Margin = new Padding(3, 4, 3, 4);
            txt_contraseña.Name = "txt_contraseña";
            txt_contraseña.Size = new Size(219, 27);
            txt_contraseña.TabIndex = 7;
            txt_contraseña.TextChanged += txt_contraseña_TextChanged;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.RosyBrown;
            pictureBox2.ErrorImage = null;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.InitialImage = null;
            pictureBox2.Location = new Point(179, 80);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(219, 148);
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Pink;
            ClientSize = new Size(573, 600);
            Controls.Add(pictureBox2);
            Controls.Add(txt_contraseña);
            Controls.Add(btn_inicio_sesion);
            Controls.Add(txt_username);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form6";
            Text = "Form6";
            Load += Form6_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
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
        private PictureBox pictureBox2;
    }
}