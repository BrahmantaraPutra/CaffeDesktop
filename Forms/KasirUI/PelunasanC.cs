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

namespace EzemKafe.Forms.KasirUI
{
    public partial class PelunasanC : UserControl
    {
        private DataConnection _Context;
        private Transaksi _trans;
        private List<TapMenuOrder> _orderList = new List<TapMenuOrder>();
        public PelunasanC()
        {
            InitializeComponent();
            _Context = new DataConnection();
        }

        public class TapMenuOrder
        {
            public int MenuId { get; set; }
            public string NamaMenu { get; set; }
            public decimal Harga { get; set; }
            public int Jumlah { get; set; }
            public decimal Total => Harga * Jumlah;
        }


        private void PelunasanC_Load(object sender, EventArgs e)
        {

        }

        private void btn_cekkode_Click(object sender, EventArgs e)
        {
            String kode = txt_kode.Text;

            if (String.IsNullOrEmpty(kode))
            {
                MessageBox.Show("Kode tidak boleh kosong");
                return;
            }

            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txt_kode_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_meja_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_tgl_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_dp_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_pdp_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_status_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_total_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_kekurangan_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void txt_bayar_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_metode_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pelunasan_cancel_Click(object sender, EventArgs e)
        {

        }

        private void pelunasan_confirm_Click(object sender, EventArgs e)
        {

        }

        private void txt_namamenu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txt_hargamenu_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_jumlahmenu_ValueChanged(object sender, EventArgs e)
        {

        }

        private void menu_add_Click(object sender, EventArgs e)
        {

        }

        private void btn_deletemenu_Click(object sender, EventArgs e)
        {

        }
    }
}
