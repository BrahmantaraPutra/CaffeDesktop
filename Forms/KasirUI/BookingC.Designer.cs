namespace EzemKafe.Forms.KasirUI
{
    partial class BookingC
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txt_selectdate = new DateTimePicker();
            label4 = new Label();
            dg_meja = new DataGridView();
            groupBox2 = new GroupBox();
            txt_metode = new ComboBox();
            label8 = new Label();
            txt_dp = new TextBox();
            label7 = new Label();
            txt_tanggal = new DateTimePicker();
            label6 = new Label();
            txt_meja = new TextBox();
            label5 = new Label();
            btn_cancel = new Button();
            btn_confirm = new Button();
            groupBox1 = new GroupBox();
            user_alamat = new TextBox();
            user_cancel = new Button();
            user_confirm = new Button();
            label9 = new Label();
            user_nama = new TextBox();
            label3 = new Label();
            user_email = new TextBox();
            label2 = new Label();
            label1 = new Label();
            label10 = new Label();
            ((System.ComponentModel.ISupportInitialize)dg_meja).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txt_selectdate
            // 
            txt_selectdate.Location = new Point(540, 80);
            txt_selectdate.Name = "txt_selectdate";
            txt_selectdate.Size = new Size(214, 23);
            txt_selectdate.TabIndex = 17;
            txt_selectdate.ValueChanged += txt_selectdate_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(540, 55);
            label4.Name = "label4";
            label4.Size = new Size(126, 17);
            label4.TabIndex = 16;
            label4.Text = "Data Meja Tersedia";
            // 
            // dg_meja
            // 
            dg_meja.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_meja.Location = new Point(540, 115);
            dg_meja.Name = "dg_meja";
            dg_meja.Size = new Size(426, 516);
            dg_meja.TabIndex = 15;
            dg_meja.CellClick += dg_meja_CellClick;
            dg_meja.CellContentClick += dg_meja_CellContentClick;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txt_metode);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(txt_dp);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txt_tanggal);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(txt_meja);
            groupBox2.Controls.Add(label5);
            groupBox2.Location = new Point(15, 273);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(482, 164);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            groupBox2.Text = "Form Booking";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // txt_metode
            // 
            txt_metode.DropDownStyle = ComboBoxStyle.DropDownList;
            txt_metode.FormattingEnabled = true;
            txt_metode.Items.AddRange(new object[] { "Qris", "Cash", "Transfer Bank" });
            txt_metode.Location = new Point(119, 115);
            txt_metode.Name = "txt_metode";
            txt_metode.Size = new Size(344, 23);
            txt_metode.TabIndex = 16;
            txt_metode.SelectedIndexChanged += txt_metode_SelectedIndexChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(13, 118);
            label8.Name = "label8";
            label8.Size = new Size(48, 15);
            label8.TabIndex = 15;
            label8.Text = "Metode";
            // 
            // txt_dp
            // 
            txt_dp.Location = new Point(119, 83);
            txt_dp.Name = "txt_dp";
            txt_dp.Size = new Size(344, 23);
            txt_dp.TabIndex = 14;
            txt_dp.TextChanged += txt_dp_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(13, 86);
            label7.Name = "label7";
            label7.Size = new Size(71, 15);
            label7.TabIndex = 13;
            label7.Text = "Nominal DP";
            // 
            // txt_tanggal
            // 
            txt_tanggal.Location = new Point(119, 55);
            txt_tanggal.Name = "txt_tanggal";
            txt_tanggal.Size = new Size(344, 23);
            txt_tanggal.TabIndex = 12;
            txt_tanggal.ValueChanged += txt_tanggal_ValueChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(13, 58);
            label6.Name = "label6";
            label6.Size = new Size(100, 15);
            label6.TabIndex = 2;
            label6.Text = "Tanggal Reservasi";
            // 
            // txt_meja
            // 
            txt_meja.Location = new Point(119, 26);
            txt_meja.Name = "txt_meja";
            txt_meja.Size = new Size(344, 23);
            txt_meja.TabIndex = 1;
            txt_meja.TextChanged += txt_meja_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(13, 29);
            label5.Name = "label5";
            label5.Size = new Size(33, 15);
            label5.TabIndex = 0;
            label5.Text = "Meja";
            // 
            // btn_cancel
            // 
            btn_cancel.BackColor = Color.MediumAquamarine;
            btn_cancel.Location = new Point(15, 546);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(123, 47);
            btn_cancel.TabIndex = 18;
            btn_cancel.Text = "CANCEL";
            btn_cancel.UseVisualStyleBackColor = false;
            btn_cancel.Click += btn_cancel_Click;
            // 
            // btn_confirm
            // 
            btn_confirm.BackColor = Color.MediumAquamarine;
            btn_confirm.Location = new Point(144, 546);
            btn_confirm.Name = "btn_confirm";
            btn_confirm.Size = new Size(123, 47);
            btn_confirm.TabIndex = 17;
            btn_confirm.Text = "CONFIRM";
            btn_confirm.UseVisualStyleBackColor = false;
            btn_confirm.Click += btn_confirm_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(user_alamat);
            groupBox1.Controls.Add(user_cancel);
            groupBox1.Controls.Add(user_confirm);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(user_nama);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(user_email);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(15, 55);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(482, 199);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            groupBox1.Text = "Data Pengguna";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // user_alamat
            // 
            user_alamat.Location = new Point(57, 97);
            user_alamat.Name = "user_alamat";
            user_alamat.Size = new Size(406, 23);
            user_alamat.TabIndex = 21;
            // 
            // user_cancel
            // 
            user_cancel.BackColor = Color.MediumAquamarine;
            user_cancel.Enabled = false;
            user_cancel.Location = new Point(211, 135);
            user_cancel.Name = "user_cancel";
            user_cancel.Size = new Size(123, 47);
            user_cancel.TabIndex = 20;
            user_cancel.Text = "CANCEL";
            user_cancel.UseVisualStyleBackColor = false;
            user_cancel.Click += user_cancel_Click;
            // 
            // user_confirm
            // 
            user_confirm.BackColor = Color.MediumAquamarine;
            user_confirm.Location = new Point(340, 135);
            user_confirm.Name = "user_confirm";
            user_confirm.Size = new Size(123, 47);
            user_confirm.TabIndex = 19;
            user_confirm.Text = "CONFIRM";
            user_confirm.UseVisualStyleBackColor = false;
            user_confirm.Click += user_confirm_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 100);
            label9.Name = "label9";
            label9.Size = new Size(45, 15);
            label9.TabIndex = 4;
            label9.Text = "Alamat";
            // 
            // user_nama
            // 
            user_nama.Location = new Point(57, 60);
            user_nama.Name = "user_nama";
            user_nama.Size = new Size(406, 23);
            user_nama.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 63);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 2;
            label3.Text = "Nama";
            // 
            // user_email
            // 
            user_email.Location = new Point(57, 25);
            user_email.Name = "user_email";
            user_email.Size = new Size(406, 23);
            user_email.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 28);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 0;
            label2.Text = "Email";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(15, 15);
            label1.Name = "label1";
            label1.Size = new Size(140, 25);
            label1.TabIndex = 12;
            label1.Text = "From Booking";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(15, 526);
            label10.Name = "label10";
            label10.Size = new Size(161, 17);
            label10.TabIndex = 19;
            label10.Text = "Konfirmasi data booking";
            // 
            // BookingC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label10);
            Controls.Add(btn_cancel);
            Controls.Add(txt_selectdate);
            Controls.Add(btn_confirm);
            Controls.Add(label4);
            Controls.Add(dg_meja);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "BookingC";
            Size = new Size(984, 761);
            Load += BookingC_Load;
            ((System.ComponentModel.ISupportInitialize)dg_meja).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker txt_selectdate;
        private Label label4;
        private DataGridView dg_meja;
        private GroupBox groupBox2;
        private Button btn_cancel;
        private Button btn_confirm;
        private ComboBox txt_metode;
        private Label label8;
        private TextBox txt_dp;
        private Label label7;
        private DateTimePicker txt_tanggal;
        private Label label6;
        private TextBox txt_meja;
        private Label label5;
        private GroupBox groupBox1;
        private Button user_cancel;
        private Button user_confirm;
        private Label label9;
        private TextBox user_nama;
        private Label label3;
        private TextBox user_email;
        private Label label2;
        private Label label1;
        private TextBox user_alamat;
        private Label label10;
    }
}
