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
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2016.Drawing.Command;

namespace EzemKafe.Forms.AdminUI
{
    public partial class MenuC : UserControl
    {
        private DataConnection _Context;
        private int _id;
        private string _mode = "";
        public MenuC()
        {
            InitializeComponent();
            _Context = new DataConnection();
        }

        private byte[] imageArray(Image img)
        {
            if (img == null) return null;
            using (var ms = new System.IO.MemoryStream())
            {
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private void loaddata(string seacrh = "")
        {
            var query = _Context.Menus.AsQueryable();
            if (!string.IsNullOrEmpty(seacrh))
            {
                query = query.Where(m => m.NamaMenu.Contains(seacrh) || m.Harga.ToString().Contains(seacrh));
            }

            dg_menu.DataSource = query.Select(m => new
            {
                ID = m.MenuId,
                Stock = m.Stok,
                NamaMenu = m.NamaMenu,
                Harga = m.Harga
            }).ToList();

            if (dg_menu.Columns[0] != null)
            {
                dg_menu.Columns[0].Visible = false;
            }
        }

        private void setMode(bool write)
        {
            txt_nama.ReadOnly = !write;
            txt_harga.ReadOnly = !write;
            txt_stok.Enabled = write;
            txt_pic.Enabled = write;

            btn_cancel.Enabled = write;
            btn_save.Enabled = write;
            btn_edit.Enabled = !write && _id != 0;
            btn_delete.Enabled = !write && _id != 0;
            btn_import.Enabled = !write;
        }

        private void clear()
        {
            txt_nama.Clear();
            txt_harga.Clear();
            txt_stok.Value = 0;
            txt_pic.Image = Properties.Resources.addImage;
        }

        private void MenuC_Load(object sender, EventArgs e)
        {
            loaddata();
            setMode(false);
        }

        private void txt_harga_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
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
            if (_id == 0) return;
            var dr = MessageBox.Show("Apakah Anda yakin ingin menghapus menu ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                _Context.Menus.Remove(_Context.Menus.Find(_id));
                _Context.SaveChanges();
                loaddata();
                clear();
                setMode(false);
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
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
            if (String.IsNullOrEmpty(txt_nama.Text) || String.IsNullOrEmpty(txt_harga.Text) || txt_stok.Value == 0)
            {
                MessageBox.Show("Mohon lengkapi semua data!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_mode == "add")
                {
                    var existMenu = _Context.Menus.FirstOrDefault(m => m.NamaMenu == txt_nama.Text);
                    if (existMenu != null)
                    {
                        MessageBox.Show("Nama menu sudah ada. Silakan gunakan nama lain.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (existMenu == null)
                    {
                        var menu = new Menu
                        {
                            NamaMenu = txt_nama.Text,
                            Harga = decimal.Parse(txt_harga.Text),
                            Stok = (int)txt_stok.Value,
                            Foto = imageArray(txt_pic.Image)
                        };
                        _Context.Menus.Add(menu);
                    }
                }
                else if (_mode == "edit")
                {
                    var menu = _Context.Menus.FirstOrDefault(m => m.MenuId == _id);
                    if (menu != null)
                    {
                        menu.NamaMenu = txt_nama.Text;
                        menu.Harga = decimal.Parse(txt_harga.Text);
                        menu.Stok = (int)txt_stok.Value;
                        menu.Foto = imageArray(txt_pic.Image);
                    }
                }

                _Context.SaveChanges();
                MessageBox.Show("Data berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loaddata();
                clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_import_Click(object sender, EventArgs e)
        {

        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            loaddata(txt_search.Text);
            setMode(false);
        }

        private void dg_menu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dg_menu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dg_menu.Rows[e.RowIndex];
                _id = int.Parse(row.Cells["ID"].Value.ToString());

                var menu = _Context.Menus.FirstOrDefault(m => m.MenuId == _id);
                if (menu != null)
                {
                    txt_nama.Text = menu.NamaMenu;
                    txt_harga.Text = menu.Harga.ToString();
                    txt_stok.Value = menu.Stok;

                    if (menu.Foto != null && menu.Foto.Length > 0)
                    {
                        using (var ms = new System.IO.MemoryStream(menu.Foto))
                        {
                            txt_pic.Image = Image.FromStream(ms);
                        }
                    }
                    else
                    {
                        txt_pic.Image = default;
                    }
                }
                setMode(false);
            }
        }

        private void txt_pic_Click(object sender, EventArgs e)
        {
            if (_mode == "edit" || _mode == "add")
            {
                using (var ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        txt_pic.Image = Image.FromFile(ofd.FileName);
                    }
                }
            }
        }
    }
}
