namespace EzemKafe.Forms.AdminUI
{
    partial class MenuC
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
            btn_import = new Button();
            groupBox1 = new GroupBox();
            txt_stok = new NumericUpDown();
            txt_harga = new TextBox();
            txt_nama = new TextBox();
            btn_delete = new Button();
            btn_cancel = new Button();
            btn_add = new Button();
            btn_edit = new Button();
            btn_save = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            txt_search = new TextBox();
            label2 = new Label();
            dg_menu = new DataGridView();
            label1 = new Label();
            groupBox2 = new GroupBox();
            txt_pic = new PictureBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txt_stok).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dg_menu).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txt_pic).BeginInit();
            SuspendLayout();
            // 
            // btn_import
            // 
            btn_import.BackColor = Color.MediumAquamarine;
            btn_import.Location = new Point(524, 626);
            btn_import.Name = "btn_import";
            btn_import.Size = new Size(111, 34);
            btn_import.TabIndex = 16;
            btn_import.Text = "IMPORT";
            btn_import.UseVisualStyleBackColor = false;
            btn_import.Click += btn_import_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txt_stok);
            groupBox1.Controls.Add(txt_harga);
            groupBox1.Controls.Add(txt_nama);
            groupBox1.Controls.Add(btn_delete);
            groupBox1.Controls.Add(btn_cancel);
            groupBox1.Controls.Add(btn_add);
            groupBox1.Controls.Add(btn_edit);
            groupBox1.Controls.Add(btn_save);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Location = new Point(13, 412);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(630, 197);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "Keloka Menu";
            // 
            // txt_stok
            // 
            txt_stok.Location = new Point(102, 91);
            txt_stok.Name = "txt_stok";
            txt_stok.Size = new Size(519, 23);
            txt_stok.TabIndex = 13;
            txt_stok.TextAlign = HorizontalAlignment.Center;
            // 
            // txt_harga
            // 
            txt_harga.Location = new Point(102, 59);
            txt_harga.Name = "txt_harga";
            txt_harga.Size = new Size(520, 23);
            txt_harga.TabIndex = 12;
            txt_harga.KeyPress += txt_harga_KeyPress;
            // 
            // txt_nama
            // 
            txt_nama.Location = new Point(101, 31);
            txt_nama.Name = "txt_nama";
            txt_nama.Size = new Size(520, 23);
            txt_nama.TabIndex = 11;
            // 
            // btn_delete
            // 
            btn_delete.BackColor = Color.MediumAquamarine;
            btn_delete.Location = new Point(159, 144);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(111, 34);
            btn_delete.TabIndex = 10;
            btn_delete.Text = "DELETE";
            btn_delete.UseVisualStyleBackColor = false;
            btn_delete.Click += btn_delete_Click;
            // 
            // btn_cancel
            // 
            btn_cancel.BackColor = Color.MediumAquamarine;
            btn_cancel.Location = new Point(42, 144);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(111, 34);
            btn_cancel.TabIndex = 9;
            btn_cancel.Text = "CANCEL";
            btn_cancel.UseVisualStyleBackColor = false;
            btn_cancel.Click += btn_cancel_Click;
            // 
            // btn_add
            // 
            btn_add.BackColor = Color.MediumAquamarine;
            btn_add.Location = new Point(276, 144);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(111, 34);
            btn_add.TabIndex = 9;
            btn_add.Text = "ADD";
            btn_add.UseVisualStyleBackColor = false;
            btn_add.Click += btn_add_Click;
            // 
            // btn_edit
            // 
            btn_edit.BackColor = Color.MediumAquamarine;
            btn_edit.Location = new Point(393, 144);
            btn_edit.Name = "btn_edit";
            btn_edit.Size = new Size(111, 34);
            btn_edit.TabIndex = 7;
            btn_edit.Text = "EDIT";
            btn_edit.UseVisualStyleBackColor = false;
            btn_edit.Click += btn_edit_Click;
            // 
            // btn_save
            // 
            btn_save.BackColor = Color.MediumAquamarine;
            btn_save.Location = new Point(510, 144);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(111, 34);
            btn_save.TabIndex = 6;
            btn_save.Text = "SAVE";
            btn_save.UseVisualStyleBackColor = false;
            btn_save.Click += btn_save_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 93);
            label5.Name = "label5";
            label5.Size = new Size(30, 15);
            label5.TabIndex = 2;
            label5.Text = "Stok";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 62);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 1;
            label4.Text = "Harga";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 34);
            label3.Name = "label3";
            label3.Size = new Size(73, 15);
            label3.TabIndex = 0;
            label3.Text = "Nama Menu";
            // 
            // txt_search
            // 
            txt_search.Location = new Point(692, 24);
            txt_search.Name = "txt_search";
            txt_search.Size = new Size(278, 23);
            txt_search.TabIndex = 14;
            txt_search.TextChanged += txt_search_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(644, 27);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 13;
            label2.Text = "Search";
            // 
            // dg_menu
            // 
            dg_menu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dg_menu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_menu.Location = new Point(13, 60);
            dg_menu.Name = "dg_menu";
            dg_menu.Size = new Size(957, 332);
            dg_menu.TabIndex = 12;
            dg_menu.CellClick += dg_menu_CellClick;
            dg_menu.CellContentClick += dg_menu_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(13, 19);
            label1.Name = "label1";
            label1.Size = new Size(239, 25);
            label1.TabIndex = 11;
            label1.Text = "Form Management Menu";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txt_pic);
            groupBox2.Location = new Point(662, 412);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(283, 248);
            groupBox2.TabIndex = 17;
            groupBox2.TabStop = false;
            groupBox2.Text = "Image";
            // 
            // txt_pic
            // 
            txt_pic.Dock = DockStyle.Fill;
            txt_pic.Image = Properties.Resources.addImage;
            txt_pic.Location = new Point(3, 19);
            txt_pic.Name = "txt_pic";
            txt_pic.Size = new Size(277, 226);
            txt_pic.SizeMode = PictureBoxSizeMode.Zoom;
            txt_pic.TabIndex = 0;
            txt_pic.TabStop = false;
            txt_pic.Click += txt_pic_Click;
            // 
            // MenuC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox2);
            Controls.Add(btn_import);
            Controls.Add(groupBox1);
            Controls.Add(txt_search);
            Controls.Add(label2);
            Controls.Add(dg_menu);
            Controls.Add(label1);
            Name = "MenuC";
            Size = new Size(984, 761);
            Load += MenuC_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txt_stok).EndInit();
            ((System.ComponentModel.ISupportInitialize)dg_menu).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txt_pic).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_import;
        private GroupBox groupBox1;
        private Button btn_delete;
        private Button btn_cancel;
        private Button btn_add;
        private Button btn_edit;
        private Button btn_save;
        private ComboBox txt_status;
        private NumericUpDown txt_kapasitas;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox txt_search;
        private Label label2;
        private DataGridView dg_menu;
        private Label label1;
        private GroupBox groupBox2;
        private TextBox txt_nama;
        private NumericUpDown txt_stok;
        private TextBox txt_harga;
        private PictureBox txt_pic;
    }
}
