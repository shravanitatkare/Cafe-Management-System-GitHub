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
    public partial class FrmupdateEmployee : Form
    {
        string str;
        SqlConnection con = new SqlConnection(Class1.constr);
        SqlCommand cmd;
        SqlDataReader dr;
        public FrmupdateEmployee()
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
                    string query = "SELECT * FROM Employee";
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
     


        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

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
                        string query = "DELETE FROM Employee WHERE empid = @empid";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@empid", int.Parse(textBox1.Text));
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
                        string query = "UPDATE Employee SET empname = @empname, address = @address, gender=@gender, qualification=@qualification, contactno = @contactno, joineddate=@joineddate, salary=@salary WHERE empid = @empid";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@empid", int.Parse(textBox1.Text));
                            cmd.Parameters.AddWithValue("@empname", textBox2.Text);
                            cmd.Parameters.AddWithValue("@address", textBox3.Text);
                            cmd.Parameters.AddWithValue("@gender", comboBox1.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@qualification", textBox5.Text);
                            cmd.Parameters.AddWithValue("@contactno", Int64.Parse(textBox6.Text));
                            cmd.Parameters.AddWithValue("@joineddate", dateTimePicker1.Value.ToString("yyyy-MM-dd"));
                            cmd.Parameters.AddWithValue("@salary", textBox8.Text);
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
                        string query = "SELECT empname,address,gender,qualification,contactno,joineddate,salary FROM Employee WHERE empid = @empid";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@empid", int.Parse(textBox1.Text));
                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    textBox2.Text = dr["empname"].ToString();
                                    textBox3.Text = dr["address"].ToString();
                                    comboBox1.SelectedItem = dr["gender"].ToString();
                                    textBox5.Text = dr["qualification"].ToString();
                                    textBox6.Text = dr["contactno"].ToString();
                                    dateTimePicker1.Text = dr["joineddate"].ToString();
                                    textBox8.Text = dr["salary"].ToString();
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
            textBox1.Text = string.Empty; // Assuming textBox1 is for empid
            textBox2.Text = string.Empty; // Assuming textBox2 is for empname
            textBox3.Text = string.Empty; // Assuming textBox3 is for address
            comboBox1.SelectedIndex = -1;
            comboBox1.Text = string.Empty;
            textBox5.Text = string.Empty; // Assuming textBox5 is for qualification
            textBox6.Text = string.Empty; // Assuming textBox6 is for contactno
            dateTimePicker1.Text = string.Empty; // Assuming textBox7 is for joineddate
            textBox8.Text = string.Empty; // Assuming textBox8 is for salary

            // Optionally, you can set focus to the first field
            textBox1.Focus();
            LoadData(); 
        }
       }
   }

