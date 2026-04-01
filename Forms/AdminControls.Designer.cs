namespace EzemKafe.Forms
{
    partial class AdminControls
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
            panel_side = new Panel();
            btn_log = new Button();
            btn_laporan = new Button();
            btn_pelanggan = new Button();
            btn_menu = new Button();
            btn_meja = new Button();
            txt_st = new Label();
            txt_name = new Label();
            label1 = new Label();
            panel_content = new Panel();
            panel_side.SuspendLayout();
            SuspendLayout();
            // 
            // panel_side
            // 
            panel_side.BackColor = Color.MediumSeaGreen;
            panel_side.Controls.Add(btn_log);
            panel_side.Controls.Add(btn_laporan);
            panel_side.Controls.Add(btn_pelanggan);
            panel_side.Controls.Add(btn_menu);
            panel_side.Controls.Add(btn_meja);
            panel_side.Controls.Add(txt_st);
            panel_side.Controls.Add(txt_name);
            panel_side.Controls.Add(label1);
            panel_side.Dock = DockStyle.Left;
            panel_side.Location = new Point(0, 0);
            panel_side.Name = "panel_side";
            panel_side.Size = new Size(200, 761);
            panel_side.TabIndex = 0;
            panel_side.Paint += panel_side_Paint;
            // 
            // btn_log
            // 
            btn_log.Location = new Point(12, 540);
            btn_log.Name = "btn_log";
            btn_log.Size = new Size(174, 37);
            btn_log.TabIndex = 7;
            btn_log.Text = "Logout";
            btn_log.UseVisualStyleBackColor = true;
            btn_log.Click += btn_log_Click;
            // 
            // btn_laporan
            // 
            btn_laporan.Location = new Point(12, 271);
            btn_laporan.Name = "btn_laporan";
            btn_laporan.Size = new Size(174, 37);
            btn_laporan.TabIndex = 6;
            btn_laporan.Text = "Laporan";
            btn_laporan.UseVisualStyleBackColor = true;
            btn_laporan.Click += btn_laporan_Click;
            // 
            // btn_pelanggan
            // 
            btn_pelanggan.Location = new Point(12, 228);
            btn_pelanggan.Name = "btn_pelanggan";
            btn_pelanggan.Size = new Size(174, 37);
            btn_pelanggan.TabIndex = 5;
            btn_pelanggan.Text = "Pelanggan";
            btn_pelanggan.UseVisualStyleBackColor = true;
            btn_pelanggan.Click += btn_pelanggan_Click;
            // 
            // btn_menu
            // 
            btn_menu.Location = new Point(12, 185);
            btn_menu.Name = "btn_menu";
            btn_menu.Size = new Size(174, 37);
            btn_menu.TabIndex = 4;
            btn_menu.Text = "Menu";
            btn_menu.UseVisualStyleBackColor = true;
            btn_menu.Click += btn_menu_Click;
            // 
            // btn_meja
            // 
            btn_meja.Location = new Point(12, 142);
            btn_meja.Name = "btn_meja";
            btn_meja.Size = new Size(174, 37);
            btn_meja.TabIndex = 3;
            btn_meja.Text = "Meja";
            btn_meja.UseVisualStyleBackColor = true;
            btn_meja.Click += btn_meja_Click;
            // 
            // txt_st
            // 
            txt_st.AutoSize = true;
            txt_st.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txt_st.Location = new Point(12, 49);
            txt_st.Name = "txt_st";
            txt_st.Size = new Size(60, 15);
            txt_st.TabIndex = 2;
            txt_st.Text = "Welcome";
            // 
            // txt_name
            // 
            txt_name.AutoSize = true;
            txt_name.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txt_name.Location = new Point(12, 24);
            txt_name.Name = "txt_name";
            txt_name.Size = new Size(93, 25);
            txt_name.TabIndex = 1;
            txt_name.Text = "Welcome";
            txt_name.Click += txt_name_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 0;
            label1.Text = "Welcome";
            // 
            // panel_content
            // 
            panel_content.Dock = DockStyle.Fill;
            panel_content.Location = new Point(200, 0);
            panel_content.Name = "panel_content";
            panel_content.Size = new Size(984, 761);
            panel_content.TabIndex = 1;
            panel_content.Paint += panel_content_Paint;
            // 
            // AdminControls
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel_content);
            Controls.Add(panel_side);
            Name = "AdminControls";
            Size = new Size(1184, 761);
            Load += AdminControls_Load;
            panel_side.ResumeLayout(false);
            panel_side.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel_side;
        private Label label1;
        private Panel panel_content;
        private Label txt_st;
        private Label txt_name;
        private Button btn_meja;
        private Button btn_log;
        private Button btn_laporan;
        private Button btn_pelanggan;
        private Button btn_menu;
    }
}
