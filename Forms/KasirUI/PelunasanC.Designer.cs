namespace EzemKafe.Forms.KasirUI
{
    partial class PelunasanC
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
            label1 = new Label();
            groupBox1 = new GroupBox();
            btn_cekkode = new Button();
            txt_kode = new TextBox();
            label2 = new Label();
            groupBox2 = new GroupBox();
            txt_status = new TextBox();
            label7 = new Label();
            txt_pdp = new TextBox();
            label6 = new Label();
            txt_dp = new TextBox();
            label5 = new Label();
            txt_tgl = new TextBox();
            txt_meja = new TextBox();
            label4 = new Label();
            label3 = new Label();
            groupBox3 = new GroupBox();
            pelunasan_cancel = new Button();
            pelunasan_confirm = new Button();
            label13 = new Label();
            txt_metode = new ComboBox();
            txt_bayar = new TextBox();
            label8 = new Label();
            txt_kekurangan = new TextBox();
            txt_total = new TextBox();
            label11 = new Label();
            label12 = new Label();
            dg_dipesan = new DataGridView();
            label10 = new Label();
            btn_deletemenu = new Button();
            groupBox5 = new GroupBox();
            menu_add = new Button();
            txt_jumlahmenu = new NumericUpDown();
            label18 = new Label();
            txt_hargamenu = new TextBox();
            label17 = new Label();
            txt_namamenu = new ComboBox();
            label16 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dg_dipesan).BeginInit();
            groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txt_jumlahmenu).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(17, 16);
            label1.Name = "label1";
            label1.Size = new Size(140, 25);
            label1.TabIndex = 13;
            label1.Text = "From Booking";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btn_cekkode);
            groupBox1.Controls.Add(txt_kode);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(17, 58);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(482, 111);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            groupBox1.Text = "Kode Booking";
            // 
            // btn_cekkode
            // 
            btn_cekkode.BackColor = Color.MediumAquamarine;
            btn_cekkode.Location = new Point(340, 54);
            btn_cekkode.Name = "btn_cekkode";
            btn_cekkode.Size = new Size(123, 47);
            btn_cekkode.TabIndex = 19;
            btn_cekkode.Text = "CONFIRM";
            btn_cekkode.UseVisualStyleBackColor = false;
            btn_cekkode.Click += btn_cekkode_Click;
            // 
            // txt_kode
            // 
            txt_kode.Location = new Point(93, 25);
            txt_kode.Name = "txt_kode";
            txt_kode.Size = new Size(370, 23);
            txt_kode.TabIndex = 1;
            txt_kode.TextChanged += txt_kode_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 28);
            label2.Name = "label2";
            label2.Size = new Size(81, 15);
            label2.TabIndex = 0;
            label2.Text = "Kode Booking";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txt_status);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txt_pdp);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(txt_dp);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(txt_tgl);
            groupBox2.Controls.Add(txt_meja);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Location = new Point(17, 175);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(482, 191);
            groupBox2.TabIndex = 15;
            groupBox2.TabStop = false;
            groupBox2.Text = "Data Transaksi";
            // 
            // txt_status
            // 
            txt_status.Location = new Point(120, 153);
            txt_status.Name = "txt_status";
            txt_status.ReadOnly = true;
            txt_status.Size = new Size(343, 23);
            txt_status.TabIndex = 9;
            txt_status.TextChanged += txt_status_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 156);
            label7.Name = "label7";
            label7.Size = new Size(108, 15);
            label7.TabIndex = 8;
            label7.Text = "Status Pembayaran";
            // 
            // txt_pdp
            // 
            txt_pdp.Location = new Point(120, 120);
            txt_pdp.Name = "txt_pdp";
            txt_pdp.ReadOnly = true;
            txt_pdp.Size = new Size(343, 23);
            txt_pdp.TabIndex = 7;
            txt_pdp.TextChanged += txt_pdp_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 123);
            label6.Name = "label6";
            label6.Size = new Size(91, 15);
            label6.TabIndex = 6;
            label6.Text = "Pembayaran DP";
            // 
            // txt_dp
            // 
            txt_dp.Location = new Point(120, 87);
            txt_dp.Name = "txt_dp";
            txt_dp.ReadOnly = true;
            txt_dp.Size = new Size(343, 23);
            txt_dp.TabIndex = 5;
            txt_dp.TextChanged += txt_dp_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 90);
            label5.Name = "label5";
            label5.Size = new Size(71, 15);
            label5.TabIndex = 4;
            label5.Text = "Nominal DP";
            // 
            // txt_tgl
            // 
            txt_tgl.Location = new Point(120, 56);
            txt_tgl.Name = "txt_tgl";
            txt_tgl.ReadOnly = true;
            txt_tgl.Size = new Size(343, 23);
            txt_tgl.TabIndex = 3;
            txt_tgl.TextChanged += txt_tgl_TextChanged;
            // 
            // txt_meja
            // 
            txt_meja.Location = new Point(120, 26);
            txt_meja.Name = "txt_meja";
            txt_meja.ReadOnly = true;
            txt_meja.Size = new Size(343, 23);
            txt_meja.TabIndex = 2;
            txt_meja.TextChanged += txt_meja_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 59);
            label4.Name = "label4";
            label4.Size = new Size(100, 15);
            label4.TabIndex = 1;
            label4.Text = "Tanggal Reservasi";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 29);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 0;
            label3.Text = "Meja ";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(pelunasan_cancel);
            groupBox3.Controls.Add(pelunasan_confirm);
            groupBox3.Controls.Add(label13);
            groupBox3.Controls.Add(txt_metode);
            groupBox3.Controls.Add(txt_bayar);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(txt_kekurangan);
            groupBox3.Controls.Add(txt_total);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(label12);
            groupBox3.Location = new Point(17, 382);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(482, 222);
            groupBox3.TabIndex = 16;
            groupBox3.TabStop = false;
            groupBox3.Text = "Pelunasan";
            groupBox3.Enter += groupBox3_Enter;
            // 
            // pelunasan_cancel
            // 
            pelunasan_cancel.BackColor = Color.MediumAquamarine;
            pelunasan_cancel.Location = new Point(212, 158);
            pelunasan_cancel.Name = "pelunasan_cancel";
            pelunasan_cancel.Size = new Size(123, 47);
            pelunasan_cancel.TabIndex = 25;
            pelunasan_cancel.Text = "CANCEL";
            pelunasan_cancel.UseVisualStyleBackColor = false;
            pelunasan_cancel.Click += pelunasan_cancel_Click;
            // 
            // pelunasan_confirm
            // 
            pelunasan_confirm.BackColor = Color.MediumAquamarine;
            pelunasan_confirm.Location = new Point(341, 158);
            pelunasan_confirm.Name = "pelunasan_confirm";
            pelunasan_confirm.Size = new Size(123, 47);
            pelunasan_confirm.TabIndex = 20;
            pelunasan_confirm.Text = "CONFIRM";
            pelunasan_confirm.UseVisualStyleBackColor = false;
            pelunasan_confirm.Click += pelunasan_confirm_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(7, 120);
            label13.Name = "label13";
            label13.Size = new Size(105, 15);
            label13.TabIndex = 24;
            label13.Text = "Metode Pelunasan";
            // 
            // txt_metode
            // 
            txt_metode.DropDownStyle = ComboBoxStyle.DropDownList;
            txt_metode.FormattingEnabled = true;
            txt_metode.Location = new Point(135, 117);
            txt_metode.Name = "txt_metode";
            txt_metode.Size = new Size(328, 23);
            txt_metode.TabIndex = 23;
            txt_metode.SelectedIndexChanged += txt_metode_SelectedIndexChanged;
            // 
            // txt_bayar
            // 
            txt_bayar.Location = new Point(136, 86);
            txt_bayar.Name = "txt_bayar";
            txt_bayar.Size = new Size(328, 23);
            txt_bayar.TabIndex = 5;
            txt_bayar.TextChanged += txt_bayar_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(7, 89);
            label8.Name = "label8";
            label8.Size = new Size(39, 15);
            label8.TabIndex = 4;
            label8.Text = "Bayar ";
            // 
            // txt_kekurangan
            // 
            txt_kekurangan.Location = new Point(136, 56);
            txt_kekurangan.Name = "txt_kekurangan";
            txt_kekurangan.ReadOnly = true;
            txt_kekurangan.Size = new Size(327, 23);
            txt_kekurangan.TabIndex = 3;
            txt_kekurangan.TextChanged += txt_kekurangan_TextChanged;
            // 
            // txt_total
            // 
            txt_total.Location = new Point(136, 26);
            txt_total.Name = "txt_total";
            txt_total.ReadOnly = true;
            txt_total.Size = new Size(327, 23);
            txt_total.TabIndex = 2;
            txt_total.TextChanged += txt_total_TextChanged;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(6, 59);
            label11.Name = "label11";
            label11.Size = new Size(70, 15);
            label11.TabIndex = 1;
            label11.Text = "Kekurangan";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(6, 29);
            label12.Name = "label12";
            label12.Size = new Size(65, 15);
            label12.TabIndex = 0;
            label12.Text = "Total Bayar";
            // 
            // dg_dipesan
            // 
            dg_dipesan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_dipesan.Location = new Point(522, 278);
            dg_dipesan.Name = "dg_dipesan";
            dg_dipesan.Size = new Size(424, 409);
            dg_dipesan.TabIndex = 23;
            dg_dipesan.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(522, 252);
            label10.Name = "label10";
            label10.Size = new Size(87, 15);
            label10.TabIndex = 24;
            label10.Text = "Menu di pesan";
            // 
            // btn_deletemenu
            // 
            btn_deletemenu.BackColor = Color.MediumAquamarine;
            btn_deletemenu.Location = new Point(823, 693);
            btn_deletemenu.Name = "btn_deletemenu";
            btn_deletemenu.Size = new Size(123, 47);
            btn_deletemenu.TabIndex = 22;
            btn_deletemenu.Text = "DELETE";
            btn_deletemenu.UseVisualStyleBackColor = false;
            btn_deletemenu.Click += btn_deletemenu_Click;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(menu_add);
            groupBox5.Controls.Add(txt_jumlahmenu);
            groupBox5.Controls.Add(label18);
            groupBox5.Controls.Add(txt_hargamenu);
            groupBox5.Controls.Add(label17);
            groupBox5.Controls.Add(txt_namamenu);
            groupBox5.Controls.Add(label16);
            groupBox5.Location = new Point(522, 58);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(424, 178);
            groupBox5.TabIndex = 25;
            groupBox5.TabStop = false;
            groupBox5.Text = "Masukan Menu";
            // 
            // menu_add
            // 
            menu_add.BackColor = Color.MediumAquamarine;
            menu_add.Location = new Point(319, 120);
            menu_add.Name = "menu_add";
            menu_add.Size = new Size(99, 40);
            menu_add.TabIndex = 26;
            menu_add.Text = "ADD";
            menu_add.UseVisualStyleBackColor = false;
            menu_add.Click += menu_add_Click;
            // 
            // txt_jumlahmenu
            // 
            txt_jumlahmenu.Location = new Point(102, 91);
            txt_jumlahmenu.Name = "txt_jumlahmenu";
            txt_jumlahmenu.Size = new Size(316, 23);
            txt_jumlahmenu.TabIndex = 6;
            txt_jumlahmenu.TextAlign = HorizontalAlignment.Center;
            txt_jumlahmenu.ValueChanged += txt_jumlahmenu_ValueChanged;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(14, 96);
            label18.Name = "label18";
            label18.Size = new Size(45, 15);
            label18.TabIndex = 5;
            label18.Text = "Jumlah";
            // 
            // txt_hargamenu
            // 
            txt_hargamenu.Location = new Point(102, 62);
            txt_hargamenu.Name = "txt_hargamenu";
            txt_hargamenu.ReadOnly = true;
            txt_hargamenu.Size = new Size(316, 23);
            txt_hargamenu.TabIndex = 4;
            txt_hargamenu.TextChanged += txt_hargamenu_TextChanged;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(14, 65);
            label17.Name = "label17";
            label17.Size = new Size(39, 15);
            label17.TabIndex = 3;
            label17.Text = "Harga";
            // 
            // txt_namamenu
            // 
            txt_namamenu.FormattingEnabled = true;
            txt_namamenu.Location = new Point(102, 30);
            txt_namamenu.Name = "txt_namamenu";
            txt_namamenu.Size = new Size(316, 23);
            txt_namamenu.TabIndex = 2;
            txt_namamenu.SelectedIndexChanged += txt_namamenu_SelectedIndexChanged;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(14, 33);
            label16.Name = "label16";
            label16.Size = new Size(73, 15);
            label16.TabIndex = 1;
            label16.Text = "Nama Menu";
            // 
            // PelunasanC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox5);
            Controls.Add(btn_deletemenu);
            Controls.Add(label10);
            Controls.Add(dg_dipesan);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "PelunasanC";
            Size = new Size(984, 761);
            Load += PelunasanC_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dg_dipesan).EndInit();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txt_jumlahmenu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Button btn_cekkode;
        private TextBox txt_kode;
        private Label label2;
        private GroupBox groupBox2;
        private TextBox txt_meja;
        private Label label4;
        private Label label3;
        private TextBox txt_status;
        private Label label7;
        private TextBox txt_pdp;
        private Label label6;
        private TextBox txt_dp;
        private Label label5;
        private TextBox txt_tgl;
        private GroupBox groupBox3;
        private TextBox txt_bayar;
        private Label label8;
        private TextBox txt_kekurangan;
        private TextBox txt_total;
        private Label label11;
        private Label label12;
        private TextBox metode;
        private Label label9;
        private Button button1;
        private Button button2;
        private GroupBox groupBox4;
        private ComboBox comboBox1;
        private Button button4;
        private TextBox textBox12;
        private Label label14;
        private Label label15;
        private DataGridView dg_dipesan;
        private Label label10;
        private Button btn_deletemenu;
        private ComboBox txt_metode;
        private Button pelunasan_cancel;
        private Button pelunasan_confirm;
        private Label label13;
        private GroupBox groupBox5;
        private Button menu_add;
        private NumericUpDown txt_jumlahmenu;
        private Label label18;
        private TextBox txt_hargamenu;
        private Label label17;
        private ComboBox txt_namamenu;
        private Label label16;
    }
}
