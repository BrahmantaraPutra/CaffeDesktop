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

namespace EzemKafe.Forms
{
    public partial class KasirControls : UserControl
    {
        private DataConnection _Context;
        private User _user;
        public KasirControls(User user)
        {
            InitializeComponent();
            _Context = new DataConnection();
            _user = user;
            txt_name.Text = _user.Nama;
            txt_st.Text = _user.Status;
        }

        private void setActive(Button aktif)
        {
            btn_booking.BackColor = Color.White;
            btn_booking.ForeColor = Color.Black;
            btn_transaksi.BackColor = Color.White;
            btn_transaksi.ForeColor = Color.Black;

            aktif.BackColor = Color.Black;
            aktif.ForeColor = Color.White;
        }

        private void Navigasi(UserControl content)
        {
            if (panel_content.Controls.Count > 0)
            {
                panel_content.Controls[0].Dispose();
                panel_content.Controls.Clear();
            }
            content.Dock = DockStyle.Fill;
            panel_content.Controls.Add(content);
        }

        private void KasirControls_Load(object sender, EventArgs e)
        {

        }

        private void btn_log_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Apakah Anda yakin ingin logout?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                FindForm().Close();
                LoginForm form = new LoginForm();
                form.Show();
            }
        }

        private void panel_content_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_booking_Click(object sender, EventArgs e)
        {
            setActive(btn_booking);
            Navigasi(new KasirUI.BookingC(_user));
        }

        private void btn_transaksi_Click(object sender, EventArgs e)
        {
            setActive(btn_transaksi);
            Navigasi(new KasirUI.PelunasanC());
        }

        private void panel_side_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
