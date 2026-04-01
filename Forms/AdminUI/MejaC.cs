using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
using EzemKafe.Data;
using EzemKafe.Models;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace EzemKafe.Forms.AdminUI
{
    public partial class MejaC : UserControl
    {
        private DataConnection _Context;
        private int _id;
        private string _mode = "";
        public MejaC()
        {
            InitializeComponent();
            _Context = new DataConnection();
        }

        private void loaddata(string search = "")
        {
            var query = _Context.Mejas.AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(m => m.NoMeja.ToString().Contains(search) || m.Status.Contains(search));
            }

            dg_meja.DataSource = query.Select(m => new
            {
                ID = m.MejaId,
                noMeja = m.NoMeja,
                Kapasitas = m.Kapasitas,
                Status = m.Status
            }).ToList();

            if (dg_meja.Columns[0] != null)
            {
                dg_meja.Columns[0].Visible = false;
            }
        }

        private void setMode(bool write)
        {
            txt_nomeja.ReadOnly = !write;
            txt_kapasitas.ReadOnly = !write;
            txt_status.Enabled = write;

            btn_cancel.Enabled = write;
            btn_save.Enabled = write;
            btn_edit.Enabled = !write && _id != 0;
            btn_delete.Enabled = !write && _id != 0;
            btn_import.Enabled = !write;
        }

        private void clear()
        {
            txt_nomeja.Value = 0;
            txt_kapasitas.Value = 0;
            txt_status.SelectedIndex = -1;
        }

        private void MejaC_Load(object sender, EventArgs e)
        {
            loaddata();
            setMode(false);
        }

        private void dg_meja_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            _mode = "";
            _id = 0;
            clear();
            setMode(false);
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            _mode = "add";
            clear();
            setMode(true);
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            if (_id == 0) return;
            _mode = "edit";
            setMode(true);
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (txt_nomeja.Value == 0 || txt_status.SelectedIndex == -1)
            {
                MessageBox.Show("Semua field wajib di sini");
                return;
            }
            

            try
            {
                if (_mode == "add")
                {
                    var existingMeja = _Context.Mejas.FirstOrDefault(m => m.NoMeja == (int)txt_nomeja.Value);

                    if(existingMeja != null)
                    {
                        MessageBox.Show("No Meja sudah ada. Silakan gunakan nomor lain.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if(existingMeja == null)
                    {
                        var newMeja = new Meja
                        {
                            NoMeja = (int)txt_nomeja.Value,
                            Kapasitas = (int)txt_kapasitas.Value,
                            Status = txt_status.Text
                        };

                        _Context.Mejas.Add(newMeja);
                        MessageBox.Show("Meja berhasil di tambahkan");
                    }
                    
                }

                else if (_mode == "edit")
                {
                    var meja = _Context.Mejas.FirstOrDefault(m => m.MejaId == _id);
                    if (meja != null)
                    {
                        meja.NoMeja = (int)txt_nomeja.Value;
                        meja.Kapasitas = (int)txt_kapasitas.Value;
                        meja.Status = txt_status.Text;
                        MessageBox.Show("Meja berhasil di update");
                    }

                    _Context.Mejas.Update(meja);
                    
                }

                _Context.SaveChanges();

                loaddata();
                clear();
                setMode(false);
                _mode = "";

            } catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btn_import_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Files|*.xlsx;*.xls" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var worbook = new XLWorkbook(ofd.FileName))
                        {
                            var worksheet = worbook.Worksheet(1);
                            var rows = worksheet.RangeUsed().RowsUsed().Skip(1);

                            int count = 0;
                            foreach (var row in rows)
                            {
                                var newMeja = new Meja
                                {
                                    NoMeja = row.Cell(1).GetValue<int>(),
                                    Kapasitas = row.Cell(2).GetValue<int>(),
                                    Status = row.Cell(3).GetValue<string>()
                                };

                                _Context.Mejas.Add(newMeja);
                                count++;
                            }

                            _Context.SaveChanges();

                            MessageBox.Show($"{count} data meja berhasil diimport.");
                            loaddata();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Gagal mengimport data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btn_delete_Click_1(object sender, EventArgs e)
        {
            if (_id == 0) return;
            var dr = MessageBox.Show("Apakah Anda yakin ingin menghapus meja ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                var meja = _Context.Mejas.FirstOrDefault(m => m.MejaId == _id);
                if (meja != null)
                {
                    _Context.Mejas.Remove(meja);
                    _Context.SaveChanges();
                    MessageBox.Show("Meja berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loaddata();
                    clear();
                    setMode(false);
                }
            }
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            loaddata(txt_search.Text);
            setMode(false);
        }

        private void dg_meja_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dg_meja.Rows[e.RowIndex];
                _id = int.Parse(row.Cells["ID"].Value.ToString());

                txt_nomeja.Value = int.Parse(row.Cells["NoMeja"].Value.ToString());
                txt_kapasitas.Value = int.Parse(row.Cells["Kapasitas"].Value.ToString());
                txt_status.Text = row.Cells["Status"].Value.ToString();

                _mode = "";
                setMode(false);
            }
        }
    }
}
