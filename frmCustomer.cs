using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace MyProject
{
    public partial class frmCustomer : Form
    {
        string str;
        SqlConnection con = new SqlConnection(Class1.constr);
        SqlCommand cmd;
        SqlDataReader dr;
        public frmCustomer()
        {
            InitializeComponent();
            LoadData();

        }
        private void LoadData()
        {
            string connectionString = Class1.constr; // Ensure this is correctly set
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT * FROM Custinfo";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
        public void Loadcustno()
        {
            int a;
            string str = (Class1.constr);
            con = new SqlConnection(Class1.constr);
            con.Open();
            string query = "select Max(custid) from Custinfo";
            cmd = new SqlCommand(query, con);

            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string val = dr[0].ToString();
                if (val == "")
                {
                    textBox1.Text = "1";

                }
                else
                {
                    a = Convert.ToInt32(dr[0].ToString());
                    a = a + 1;
                    textBox1.Text = a.ToString();
                }
                con.Close();
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = Class1.constr; // Ensure this is correctly set
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    using (con)
                    {
                        con.Open();
                        string query = "INSERT INTO Custinfo (custid,name, address, contactno) VALUES (@custid,@name, @address, @contactno)";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            if (string.IsNullOrWhiteSpace(textBox2.Text) || textBox2.Text.Length < 2)
            {
                MessageBox.Show("Please enter a valid name with at least 2 characters.");
                return;
            }

            // Validate Address (required)
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Please enter a valid address.");
                return;
            }
                            

                            Int64 contactno;
                            if (!Int64.TryParse(textBox4.Text, out contactno) || textBox4.Text.Length != 10)
                            {
                                MessageBox.Show("Please enter a valid 10-digit contact number.");
                                return;
                            }
                            cmd.Parameters.AddWithValue("@custid", int.Parse(textBox1.Text));
                            cmd.Parameters.AddWithValue("@name", textBox2.Text);
                            cmd.Parameters.AddWithValue("@address", textBox3.Text);
                            cmd.Parameters.AddWithValue("@contactno", Int64.Parse(textBox4.Text));
                            cmd.ExecuteNonQuery();

                        }
                        MessageBox.Show("Saved...");
                        LoadData();
                        
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }

            }
        }

       
        

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            

        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty; // Assuming textBox1 is for empid
            textBox2.Text = string.Empty; // Assuming textBox2 is for empname
            textBox3.Text = string.Empty; // Assuming textBox3 is for address
            textBox4.Text = string.Empty; // Assuming textBox4 is for gender
            textBox1.Focus();
            LoadData(); 
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void orderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOrder ord = new frmOrder();
            ord.Show();
            this.Hide();
            
        }

        private void employeeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            
            
        }

        private void stockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Stock stc = new Stock();
            stc.Show();
            this.Hide();
            
        }

        private void supplierToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmSupplier sup = new frmSupplier();
            sup.Show();
            this.Hide();
                
            
        }

        private void billToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void addEmployeeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEmployee e1 = new frmEmployee();
            e1.Show();
        }

        private void addCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmupdatecustomer up = new frmupdatecustomer();
            up.Show();
            
        }

        private void updateInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmupdatecustomer b1 = new frmupdatecustomer();
            b1.Show();
        }

        private void updateInfoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmupdateEmployee e1 = new FrmupdateEmployee();
            e1.Show();
        }

        private void customerToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void addBillToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBill bi = new frmBill();
            bi.Show();
        }

        private void updateBillToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmupdatebillcs b = new frmupdatebillcs();
            b.Show();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

