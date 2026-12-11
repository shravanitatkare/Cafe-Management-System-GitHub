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
    public partial class frmupdatecustomer : Form
    {
        string str;
        SqlConnection con = new SqlConnection(Class1.constr);
        SqlCommand cmd;
        SqlDataReader dr;
        
        public frmupdatecustomer()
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


        private void frmupdatecustomer_Load(object sender, EventArgs e)
        {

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
                        string query = "UPDATE Custinfo SET name = @name, address = @address, contactno = @contactno WHERE custid = @custid";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@custid", int.Parse(textBox5.Text));
                            cmd.Parameters.AddWithValue("@name", textBox2.Text);
                            cmd.Parameters.AddWithValue("@address", textBox3.Text);
                            cmd.Parameters.AddWithValue("@contactno", Int64.Parse(textBox4.Text));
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
                        string query = "SELECT name, address, contactno FROM Custinfo WHERE custid = @custid";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@custid", int.Parse(textBox5.Text));
                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    textBox2.Text = dr["name"].ToString();
                                    textBox3.Text = dr["address"].ToString();
                                    textBox4.Text = dr["contactno"].ToString();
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

        private void button5_Click(object sender, EventArgs e)
        {
            textBox5.Text = string.Empty; // Assuming textBox1 is for empid
            textBox2.Text = string.Empty; // Assuming textBox2 is for empname
            textBox3.Text = string.Empty; // Assuming textBox3 is for address
            textBox4.Text = string.Empty; // Assuming textBox4 is for gender
            textBox5.Focus();
            LoadData(); 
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
                        string query = "DELETE FROM Custinfo WHERE custid = @custid";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@custid", int.Parse(textBox5.Text));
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
