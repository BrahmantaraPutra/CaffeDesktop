namespace EzemKafe.Forms
{
    partial class LoginForm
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
            groupBox1 = new GroupBox();
            btn_login = new Button();
            ck_pw = new CheckBox();
            txt_pw = new TextBox();
            label4 = new Label();
            label3 = new Label();
            txt_email = new TextBox();
            label2 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(100, 52);
            label1.Name = "label1";
            label1.Size = new Size(416, 50);
            label1.TabIndex = 0;
            label1.Text = "Welcome To EzemKafe";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btn_login);
            groupBox1.Controls.Add(ck_pw);
            groupBox1.Controls.Add(txt_pw);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txt_email);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(47, 125);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(524, 539);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // btn_login
            // 
            btn_login.BackColor = Color.MediumSeaGreen;
            btn_login.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_login.Location = new Point(29, 473);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(454, 44);
            btn_login.TabIndex = 6;
            btn_login.Text = "LOGIN";
            btn_login.UseVisualStyleBackColor = false;
            btn_login.Click += button1_Click;
            // 
            // ck_pw
            // 
            ck_pw.AutoSize = true;
            ck_pw.Location = new Point(375, 200);
            ck_pw.Name = "ck_pw";
            ck_pw.Size = new Size(108, 19);
            ck_pw.TabIndex = 5;
            ck_pw.Text = "Show Password";
            ck_pw.UseVisualStyleBackColor = true;
            ck_pw.CheckedChanged += ck_pw_CheckedChanged;
            // 
            // txt_pw
            // 
            txt_pw.Location = new Point(105, 160);
            txt_pw.Name = "txt_pw";
            txt_pw.Size = new Size(378, 23);
            txt_pw.TabIndex = 4;
            txt_pw.UseSystemPasswordChar = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 163);
            label4.Name = "label4";
            label4.Size = new Size(57, 15);
            label4.TabIndex = 3;
            label4.Text = "Password";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(188, 47);
            label3.Name = "label3";
            label3.Size = new Size(105, 37);
            label3.TabIndex = 2;
            label3.Text = "Sign In";
            // 
            // txt_email
            // 
            txt_email.Location = new Point(105, 114);
            txt_email.Name = "txt_email";
            txt_email.Size = new Size(378, 23);
            txt_email.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 117);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 0;
            label2.Text = "Email";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(628, 761);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login - EzemKafe";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Button btn_login;
        private CheckBox ck_pw;
        private TextBox txt_pw;
        private Label label4;
        private Label label3;
        private TextBox txt_email;
        private Label label2;
    }
}