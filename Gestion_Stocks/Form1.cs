using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestion_Stocks
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBegin_Click(object sender, EventArgs e)
        {
            Dashboard_Frm dashboard = new Dashboard_Frm();
            dashboard.Show();
            this.Hide();

            dashboard.FormClosed += (s, args) => this.Close();
            dashboard.Show();
        }
    }
}
