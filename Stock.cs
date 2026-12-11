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
    public partial class Stock : Form
    {
        string str;
        SqlConnection con = new SqlConnection(Class1.constr);
        SqlCommand cmd;
        SqlDataReader dr;
        public Stock()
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
                    string query = "SELECT * FROM Stock";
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
        public void LoadstockNo()
        {
            int a;
            string str = (Class1.constr);
            con = new SqlConnection(Class1.constr);
            con.Open();
            string query = "select Max(Product_id) from Stock ";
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
                        string query = "INSERT INTO Stock (Product_id,Product_Name,Category,Quantity,Date) VALUES (@Product_id, @Product_Name, @Category,@Quantity,@Date)";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@Product_id", int.Parse(textBox1.Text));
                            cmd.Parameters.AddWithValue("@Product_Name", comboBox2.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@Category", comboBox1.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@Quantity", textBox3.Text);
                            cmd.Parameters.AddWithValue("@Date", textBox4.Text);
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
            comboBox2.SelectedIndex = -1;
            comboBox2.Text = string.Empty;  // Clears the text displayed in comboBox2
            comboBox1.SelectedIndex = -1;
            comboBox1.Text = string.Empty;  // Clears the text displayed in comboBox1
            textBox3.Text = string.Empty;
            textBox4.Text = string.Empty;
            textBox1.Focus();
            LoadData();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string connectionString = Class1.constr; // Ensure this is correctly set
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    using (con)
                    {
                        con.Open();
                        string query = "UPDATE Stock SET Product_id = @Product_id, Product_Name = @Product_Name, Category = @Category , Quantity=@Quantity ,Date=@Date WHERE Product_id = @Product_id";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@Product_id", int.Parse(textBox1.Text));
                            cmd.Parameters.AddWithValue("@Product_Name", comboBox2.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@Category", comboBox1.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@Quantity", textBox3.Text);
                            cmd.Parameters.AddWithValue("@Date", textBox4.Text);
                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Record Updated..!");
                        LoadData(); 
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string connectionString = Class1.constr; // Ensure this is correctly set
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    using (con)
                    {
                        con.Open();
                        string query = "DELETE FROM Stock WHERE Product_id = @Product_id";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@Product_id", int.Parse(textBox1.Text));
                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Record Deleted..!");
                        LoadData(); 
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

            string connectionString = Class1.constr; // Ensure this is correctly set
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    using (con)
                    {
                        con.Open();
                        string query = "SELECT Product_id,Product_Name,Category,Quantity,Date FROM Stock WHERE Product_id = @Product_id";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@Product_id", int.Parse(textBox1.Text));
                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    comboBox2.SelectedItem = dr["Product_Name"].ToString();
                                    comboBox1.SelectedItem = dr["Category"].ToString();
                                    
                                    textBox3.Text = dr["Quantity"].ToString();
                                    textBox4.Text = dr["Date"].ToString();
                                    
                                }
                                else
                                {
                                    MessageBox.Show("Record Not Found..!");
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void Stock_Load(object sender, EventArgs e)
        {
            LoadstockNo();

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void employeeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmEmployee emp = new frmEmployee();
            emp.Show();
        }

        private void customerToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmCustomer cst = new frmCustomer();
            cst.Show();
        }

        private void orderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOrder ord = new frmOrder();
            ord.Show();
        }

        private void supplierToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmSupplier sup = new frmSupplier();
            sup.Show();
        }

        private void billToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBill bi = new frmBill();
            bi.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        }

      }
   




        