using MySql.Data.MySqlClient;

namespace A13DVDShop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            dataGridView1.Rows.Clear();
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
                            dataGridView1.Rows.Add(dr["ProducentID"].ToString(), dr["Ime"].ToString(), dr["Email"].ToString());
                        }

                    }


                }
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            

            int index = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Sifra"].Value);

            string konekcija = "server=localhost;user=root;password=;database=producentskakuca;";

            using (MySqlConnection conn = new MySqlConnection(konekcija))
            {
                conn.Open();
                string select = "SELECT * FROM producent WHERE ProducentID=@ProducentID;";
                using (MySqlCommand cmd = new MySqlCommand(select, conn))
                {


                    cmd.Parameters.AddWithValue("@ProducentID", index);
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            textBox1.Text = (dr["ProducentID"].ToString());
                            textBox2.Text = (dr["Ime"].ToString());
                            textBox3.Text = (dr["Email"].ToString());

                        }

                    }


                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Sifra"].Value);
            string konekcija = "server=localhost;user=root;password=;database=producentskakuca;";

            using (MySqlConnection conn = new MySqlConnection(konekcija))
            {
                conn.Open();
                string select = "UPDATE producent SET Ime=@Ime, Email=@Email WHERE ProducentID=@ProducentID;";

                using (MySqlCommand cmd = new MySqlCommand(select, conn))
                {
                    cmd.Parameters.AddWithValue("@ProducentID", index);
                    cmd.Parameters.AddWithValue("@Ime", textBox2.Text);
                    cmd.Parameters.AddWithValue("@Email", textBox3.Text);
                    int broj = cmd.ExecuteNonQuery();
                    if (broj != 0)
                    {
                        MessageBox.Show("Izmena Uspešna!", "Informacije o Izmeni");
                        Form1_Load(sender, e);
                    }

                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            OAplikaciji forma = new OAplikaciji();
            forma.FormClosed += (s, args) => this.Close();
            forma.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Analiza forma = new Analiza();
            forma.FormClosed += (s, args) => this.Close();
            forma.ShowDialog();
        }
    }
}
