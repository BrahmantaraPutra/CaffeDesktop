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
    public partial class LoginForm : Form
    {
        private DataConnection _Context;
        public LoginForm()
        {
            InitializeComponent();
            _Context = new DataConnection();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String email = txt_email.Text; 
            String password = txt_pw.Text;

            if (String.IsNullOrEmpty(email) || String.IsNullOrEmpty(password))
            {
                MessageBox.Show("Email dan Password wajib di isi");
                return;
            }

            var User = _Context.Users.Where(u => u.Email == email && u.Password == password).FirstOrDefault();

            if(User != null)
            {
                MessageBox.Show("Selamat datang di EzemKafe "  + User.Nama);
                MainForm mainForm = new MainForm(User);
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Email atau Password salah");
            }
        }

        private void ck_pw_CheckedChanged(object sender, EventArgs e)
        {
            if (ck_pw.Checked)
            {
                txt_pw.UseSystemPasswordChar = false;
            }
            else
            {
                txt_pw.UseSystemPasswordChar = true;
            }
        }
    }
}
