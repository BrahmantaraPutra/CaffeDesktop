using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EzemKafe.Data;
using EzemKafe.Models;

namespace EzemKafe.Forms.KasirUI
{
    public partial class BookingC : UserControl
    {
        private DataConnection _Context;
        private int _mejaId = 0;
        private User _user;
        public BookingC(User _user)
        {
            InitializeComponent();
            _Context = new DataConnection();
            _user = _user;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void BookingC_Load(object sender, EventArgs e)
        {

        }

        private void user_cancel_Click(object sender, EventArgs e)
        {
            user_alamat.ReadOnly = false;
            user_nama.ReadOnly = false;
            user_email.ReadOnly = false;

            user_cancel.Enabled = false;
            user_confirm.Enabled = true;
        }

        private void user_confirm_Click(object sender, EventArgs e)
        {
            String email = user_email.Text;
            String nama = user_nama.Text;
            String alamat = user_alamat.Text;

            if (String.IsNullOrEmpty(email) || String.IsNullOrEmpty(alamat) || String.IsNullOrEmpty(nama))
            {
                MessageBox.Show("Semua field wajib di isi");
                return;
            }

            if (email != null && nama != null && alamat != null)
            {
                user_alamat.ReadOnly = true;
                user_nama.ReadOnly = true;
                user_email.ReadOnly = true;
            }

            user_cancel.Enabled = true;
            user_confirm.Enabled = false;
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            user_alamat.Clear();
            user_nama.Clear();
            user_email.Clear();
            txt_dp.Clear();
            txt_meja.Clear();
            txt_tanggal.Value = DateTime.Now;
            txt_metode.SelectedIndex = -1;
    
            user_alamat.ReadOnly = false;
            user_nama.ReadOnly = false;
            user_email.ReadOnly = false;
    
            btn_cancel.Enabled = false;
        }

        private void btn_confirm_Click(object sender, EventArgs e)
        {
            if (_mejaId == 0 || txt_metode.SelectedItem == null)
            {
                MessageBox.Show("Pilih meja dan metode pembayaran terlebih dahulu");
                return;
            }

            using (var transaction = _Context.Database.BeginTransaction())
            {
                try
                {
                    var userExist = _Context.Users.FirstOrDefault(u => u.Email == user_email.Text);

                    if (userExist == null)
                    {
                        userExist = new User
                        {
                            Email = user_email.Text,
                            Nama = user_nama.Text,
                            Alamat = user_alamat.Text,
                            Password = "0000",
                            Status = "pelanggan"
                        };
                        _Context.Users.Add(userExist);
                        _Context.SaveChanges();
                    }

                        _user = userExist;
                  
                    var booking = new Transaksi
                    {
                        UserId = _user.UserId,
                        MejaId = _mejaId,
                        TanggalReservasi = DateOnly.FromDateTime(txt_tanggal.Value),
                        NominalDp = decimal.Parse(txt_dp.Text),
                        MetodePembayaranDp = txt_metode.SelectedItem?.ToString(),
                        StatusTransaksi = "Reserved",
                        StatusPembayaran = "settlement",
                        Kekurangan = 0,
                        MetodePembayaranTrx = "-",
                        TotalBayar = decimal.Parse(txt_dp.Text),
                        KodeBooking = "BK-" + DateTime.Now.ToString("yyyyMMddHHmm")
                    };

                    _Context.Transaksis.Add(booking);
                    _Context.SaveChanges();

                    transaction.Commit();
                    MessageBox.Show("Booking berhasil dibuat dengan kode booking: " + booking.KodeBooking);

                    txt_selectdate_ValueChanged(null, null);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Gagal membuat booking: " + ex.Message);
                }
            }
        }

        private void txt_meja_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_tanggal_ValueChanged(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void txt_dp_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_metode_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dg_meja_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txt_selectdate_ValueChanged(object sender, EventArgs e)
        {
            DateTime tglPilig = txt_selectdate.Value.Date;
            DateOnly targetDate = DateOnly.FromDateTime(tglPilig);

            txt_tanggal.Text = tglPilig.ToString("yyyy-MM-dd");

            var mejaTersedia = _Context.Mejas
                .Where(m => !_Context.Transaksis
                .Any(t => t.MejaId == m.MejaId &&
                          t.TanggalReservasi == targetDate &&
                          (t.StatusTransaksi.ToLower() == "reserved")))
                .ToList();

            dg_meja.DataSource = mejaTersedia;

            _mejaId = 0;
            txt_meja.Clear();
            txt_dp.Clear();
        }

        private void dg_meja_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                var row = dg_meja.Rows[e.RowIndex];

                _mejaId = int.Parse(row.Cells["MejaId"].Value.ToString());
                txt_meja.Text = row.Cells["NoMeja"].Value.ToString();
                int kapasitas = int.Parse(row.Cells["Kapasitas"].Value.ToString());
                txt_dp.Text = (kapasitas * 5000).ToString();
            }
        }
    }
}
