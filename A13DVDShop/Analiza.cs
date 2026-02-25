using LiveCharts;
using LiveCharts.WinForms;
using LiveCharts.Wpf;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A13DVDShop
{
    public partial class Analiza : Form
    {
        public Analiza()
        {
            InitializeComponent();
        }


        private void Analiza_Load(object sender, EventArgs e)
        {
            dataGridView2.Rows.Clear();
            string konekcija = "server=localhost;user=root;password=;database=producentskakuca;";

            using (MySqlConnection conn = new MySqlConnection(konekcija))
            {
                conn.Open();
                string select = "SELECT * FROM producent";
                using (MySqlCommand cmd = new MySqlCommand(select, conn))
                {

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            dataGridView2.Rows.Add(dr["Ime"].ToString(), dr["brojfilmova"].ToString());
                        }

                    }


                }
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {

            SeriesCollection piegrafikon = new SeriesCollection();

            string konekcija = "server=localhost;user=root;password=;database=producentskakuca;";

            using (MySqlConnection conn = new MySqlConnection(konekcija))
            {
                conn.Open();
                string select = "SELECT * FROM producent";
                using (MySqlCommand cmd = new MySqlCommand(select, conn))
                {

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            piegrafikon.Add(new PieSeries
                            {
                                Title = dr["Ime"].ToString(),

                                Values = new ChartValues<int>
                                {
                                    Convert.ToInt32(dr["brojfilmova"])
                                },
                                DataLabels = true
                            });
                        }

                    }


                }
                pieChart1.Series = piegrafikon;
            }



        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 forma = new Form1();
            forma.FormClosed += (s, args) => this.Close();
            forma.ShowDialog();
        }
    }
}
