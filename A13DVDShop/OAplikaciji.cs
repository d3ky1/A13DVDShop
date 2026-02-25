using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A13DVDShop
{
    public partial class OAplikaciji : Form
    {
        public OAplikaciji()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 forma = new Form1();
            forma.FormClosed += (s, args) => this.Close();
            forma.ShowDialog();
        }
    }
}
