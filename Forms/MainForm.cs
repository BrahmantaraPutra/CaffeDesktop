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
    public partial class MainForm : Form
    {
        private DataConnection _Context;
        private User _user;
        public MainForm(User user)
        {
            InitializeComponent();
            _Context = new DataConnection();
            _user = user;
        }

        private void ContentLoad(UserControl content)
        {
            if (panel_content.Controls.Count > 0)
            {
                panel_content.Controls[0].Dispose();
                panel_content.Controls.Clear();
            }

            content.Dock = DockStyle.Fill;
            panel_content.Controls.Add(content);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (_user != null)
            {
                switch(_user.Status.ToLower())
                {
                    case "admin":
                        ContentLoad(new AdminControls(_user));
                        break;
                    case "kasir":
                        ContentLoad(new KasirControls(_user));
                        break;
                    default:
                        MessageBox.Show("Role tidak dikenali");
                        break;
                }
            }
        }

        private void panel_content_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
