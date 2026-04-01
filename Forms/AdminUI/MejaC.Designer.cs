namespace EzemKafe.Forms.AdminUI
{
    partial class MejaC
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
            dg_meja = new DataGridView();
            label2 = new Label();
            txt_search = new TextBox();
            groupBox1 = new GroupBox();
            btn_delete = new Button();
            btn_cancel = new Button();
            btn_add = new Button();
            txt_nomeja = new NumericUpDown();
            btn_edit = new Button();
            btn_save = new Button();
            txt_status = new ComboBox();
            txt_kapasitas = new NumericUpDown();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            btn_import = new Button();
            ((System.ComponentModel.ISupportInitialize)dg_meja).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txt_nomeja).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txt_kapasitas).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(230, 25);
            label1.TabIndex = 0;
            label1.Text = "Form Management Meja";
            // 
            // dg_meja
            // 
            dg_meja.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dg_meja.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_meja.Location = new Point(12, 59);
            dg_meja.Name = "dg_meja";
            dg_meja.Size = new Size(957, 395);
            dg_meja.TabIndex = 1;
            dg_meja.CellClick += dg_meja_CellClick;
            dg_meja.CellContentClick += dg_meja_CellContentClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(643, 26);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 2;
            label2.Text = "Search";
            // 
            // txt_search
            // 
            txt_search.Location = new Point(691, 23);
            txt_search.Name = "txt_search";
            txt_search.Size = new Size(278, 23);
            txt_search.TabIndex = 3;
            txt_search.TextChanged += txt_search_TextChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btn_delete);
            groupBox1.Controls.Add(btn_cancel);
            groupBox1.Controls.Add(btn_add);
            groupBox1.Controls.Add(txt_nomeja);
            groupBox1.Controls.Add(btn_edit);
            groupBox1.Controls.Add(btn_save);
            groupBox1.Controls.Add(txt_status);
            groupBox1.Controls.Add(txt_kapasitas);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Location = new Point(12, 476);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(630, 183);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Kelola Meja";
            // 
            // btn_delete
            // 
            btn_delete.BackColor = Color.MediumAquamarine;
            btn_delete.Location = new Point(162, 133);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(111, 34);
            btn_delete.TabIndex = 10;
            btn_delete.Text = "DELETE";
            btn_delete.UseVisualStyleBackColor = false;
            btn_delete.Click += btn_delete_Click_1;
            // 
            // btn_cancel
            // 
            btn_cancel.BackColor = Color.MediumAquamarine;
            btn_cancel.Location = new Point(45, 133);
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
            btn_add.Location = new Point(279, 133);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(111, 34);
            btn_add.TabIndex = 9;
            btn_add.Text = "ADD";
            btn_add.UseVisualStyleBackColor = false;
            btn_add.Click += btn_delete_Click;
            // 
            // txt_nomeja
            // 
            txt_nomeja.Location = new Point(101, 31);
            txt_nomeja.Name = "txt_nomeja";
            txt_nomeja.Size = new Size(523, 23);
            txt_nomeja.TabIndex = 8;
            txt_nomeja.TextAlign = HorizontalAlignment.Center;
            // 
            // btn_edit
            // 
            btn_edit.BackColor = Color.MediumAquamarine;
            btn_edit.Location = new Point(396, 133);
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
            btn_save.Location = new Point(513, 133);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(111, 34);
            btn_save.TabIndex = 6;
            btn_save.Text = "SAVE";
            btn_save.UseVisualStyleBackColor = false;
            btn_save.Click += btn_save_Click;
            // 
            // txt_status
            // 
            txt_status.DropDownStyle = ComboBoxStyle.DropDownList;
            txt_status.FormattingEnabled = true;
            txt_status.Items.AddRange(new object[] { "kosong", "dipesan", "terisi" });
            txt_status.Location = new Point(101, 90);
            txt_status.Name = "txt_status";
            txt_status.Size = new Size(523, 23);
            txt_status.TabIndex = 5;
            // 
            // txt_kapasitas
            // 
            txt_kapasitas.Location = new Point(101, 60);
            txt_kapasitas.Name = "txt_kapasitas";
            txt_kapasitas.Size = new Size(523, 23);
            txt_kapasitas.TabIndex = 4;
            txt_kapasitas.TextAlign = HorizontalAlignment.Center;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 93);
            label5.Name = "label5";
            label5.Size = new Size(39, 15);
            label5.TabIndex = 2;
            label5.Text = "Status";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 62);
            label4.Name = "label4";
            label4.Size = new Size(56, 15);
            label4.TabIndex = 1;
            label4.Text = "Kapasitas";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 34);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 0;
            label3.Text = "No Meja";
            // 
            // btn_import
            // 
            btn_import.BackColor = Color.MediumAquamarine;
            btn_import.Location = new Point(525, 665);
            btn_import.Name = "btn_import";
            btn_import.Size = new Size(111, 34);
            btn_import.TabIndex = 10;
            btn_import.Text = "IMPORT";
            btn_import.UseVisualStyleBackColor = false;
            btn_import.Click += btn_import_Click;
            // 
            // MejaC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btn_import);
            Controls.Add(groupBox1);
            Controls.Add(txt_search);
            Controls.Add(label2);
            Controls.Add(dg_meja);
            Controls.Add(label1);
            Name = "MejaC";
            Size = new Size(984, 761);
            Load += MejaC_Load;
            ((System.ComponentModel.ISupportInitialize)dg_meja).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txt_nomeja).EndInit();
            ((System.ComponentModel.ISupportInitialize)txt_kapasitas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dg_meja;
        private Label label2;
        private TextBox txt_search;
        private GroupBox groupBox1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Button btn_edit;
        private Button btn_save;
        private ComboBox txt_status;
        private NumericUpDown txt_kapasitas;
        private NumericUpDown txt_nomeja;
        private Button btn_add;
        private Button btn_import;
        private Button btn_cancel;
        private Button btn_delete;
    }
}
