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
    public partial class frmupdatebillcs : Form
    {
        string str;
        SqlConnection con = new SqlConnection(Class1.constr);
        SqlCommand cmd;
        SqlDataReader dr;
        public frmupdatebillcs()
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
                    string query = "SELECT * FROM [Bill]";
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

        private void button5_Click(object sender, EventArgs e)
        {
        string connectionString = Class1.constr; // Ensure this is correctly set
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    using (con)
                    {
                        con.Open();
                        string query = "SELECT billno,pname,price,qty,amt FROM [Table2] WHERE billno = @billno";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@Customer_I", int.Parse(textBox6.Text));
                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                if (dr.Read())
                                {

                                    comboBox1.SelectedItem = dr["Product_Name"].ToString();

                                    textBox3.Text = dr["Price"].ToString();
                                    textBox4.Text = dr["Quantity"].ToString();
                                    textBox5.Text = dr["Total_Amount"].ToString();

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
                        string query = "UPDATE [Bill] SET Customer_Id = @Customer_Id, Product_Name = @Product_Name,Price = @Price , Quantity=@Quantity ,Total_Amount=@Total_Amount WHERE Customer_id = @Customer_id";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@Customer_Id", int.Parse(textBox6.Text));
                            cmd.Parameters.AddWithValue("@Product_Name", comboBox1.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@Price", textBox3.Text);
                            cmd.Parameters.AddWithValue("@Quantity", textBox4.Text);
                            cmd.Parameters.AddWithValue("@Total_Amount", textBox5.Text);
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
            textBox6.Text = string.Empty;
            //textBox2.Text = string.Empty;
            comboBox1.SelectedIndex = -1;  
            textBox3.Text = string.Empty;
            textBox4.Text = string.Empty;
            textBox5.Text = string.Empty;
            //textBox6.Text = string.Empty;
            textBox6.Focus();
            LoadData();
        }

        }

        
    }

