using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EzemKafe.Data;
using EzemKafe.Models;
using EzemKafe.Forms.AdminUI;

namespace EzemKafe.Forms
{
    public partial class AdminControls : UserControl
    {
        private DataConnection _Context;
        private User _user;
        public AdminControls(User user)
        {
            InitializeComponent();
            _Context = new DataConnection();
            _user = user;
            txt_name.Text = _user.Nama;
            txt_st.Text = _user.Status;
        }

        private void setAc(Button aktif)
        {
            btn_meja.BackColor = Color.White;
            btn_meja.ForeColor = Color.Black;
            btn_menu.BackColor = Color.White;
            btn_menu.ForeColor = Color.Black;
            btn_pelanggan.BackColor = Color.White;
            btn_pelanggan.ForeColor = Color.Black;
            btn_laporan.BackColor = Color.White;
            btn_laporan.ForeColor = Color.Black;

            aktif.BackColor = Color.Black;
            aktif.ForeColor = Color.White;
        }

        private void Content(UserControl content)
        {
            if (panel_content.Controls.Count > 0)
            {
                panel_content.Controls[0].Dispose();
                panel_content.Controls.Clear();
            }
            content.Dock = DockStyle.Fill;
            panel_content.Controls.Add(content);
        }

        private void AdminControls_Load(object sender, EventArgs e)
        {

        }

        private void panel_side_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txt_name_Click(object sender, EventArgs e)
        {

        }

        private void btn_log_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Apakah Anda yakin ingin logout?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                FindForm().Close();
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
            }
        }

        private void btn_meja_Click(object sender, EventArgs e)
        {
            setAc(btn_meja);
            Content(new AdminUI.MejaC());
        }

        private void btn_menu_Click(object sender, EventArgs e)
        {
            setAc(btn_menu);
            Content(new AdminUI.MenuC());
        }

        private void btn_pelanggan_Click(object sender, EventArgs e)
        {
            setAc(btn_pelanggan);
            Content(new AdminUI.PelangganC());
        }

        private void btn_laporan_Click(object sender, EventArgs e)
        {
            setAc(btn_laporan);
            Content(new AdminUI.LaporanC());
        }

        private void panel_content_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
