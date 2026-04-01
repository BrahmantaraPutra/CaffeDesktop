namespace EzemKafe.Forms
{
    partial class KasirControls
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
            btn_transaksi = new Button();
            btn_log = new Button();
            btn_booking = new Button();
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
            panel_side.Controls.Add(btn_transaksi);
            panel_side.Controls.Add(btn_log);
            panel_side.Controls.Add(btn_booking);
            panel_side.Controls.Add(txt_st);
            panel_side.Controls.Add(txt_name);
            panel_side.Controls.Add(label1);
            panel_side.Dock = DockStyle.Left;
            panel_side.Location = new Point(0, 0);
            panel_side.Name = "panel_side";
            panel_side.Size = new Size(200, 761);
            panel_side.TabIndex = 1;
            panel_side.Paint += panel_side_Paint;
            // 
            // btn_transaksi
            // 
            btn_transaksi.Location = new Point(12, 185);
            btn_transaksi.Name = "btn_transaksi";
            btn_transaksi.Size = new Size(174, 37);
            btn_transaksi.TabIndex = 8;
            btn_transaksi.Text = "Transaksi";
            btn_transaksi.UseVisualStyleBackColor = true;
            btn_transaksi.Click += btn_transaksi_Click;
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
            // btn_booking
            // 
            btn_booking.Location = new Point(12, 142);
            btn_booking.Name = "btn_booking";
            btn_booking.Size = new Size(174, 37);
            btn_booking.TabIndex = 3;
            btn_booking.Text = "Bookings";
            btn_booking.UseVisualStyleBackColor = true;
            btn_booking.Click += btn_booking_Click;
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
            panel_content.TabIndex = 2;
            panel_content.Paint += panel_content_Paint;
            // 
            // KasirControls
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel_content);
            Controls.Add(panel_side);
            Name = "KasirControls";
            Size = new Size(1184, 761);
            Load += KasirControls_Load;
            panel_side.ResumeLayout(false);
            panel_side.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel_side;
        private Button btn_log;
        private Button btn_laporan;
        private Button btn_pelanggan;
        private Button btn_menu;
        private Button btn_booking;
        private Label txt_st;
        private Label txt_name;
        private Label label1;
        private Panel panel_content;
        private Button btn_transaksi;
    }
}
