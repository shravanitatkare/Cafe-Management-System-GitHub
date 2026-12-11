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
    public partial class frmOrder : Form
    {
        string str;
        SqlConnection con = new SqlConnection(Class1.constr);
        SqlCommand cmd;
        SqlDataReader dr;
        public frmOrder()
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
                    string query = "select * FROM [Order]";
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
        

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void frmOrder_Load(object sender, EventArgs e)
        {
            textBox4.Select();

            textBox4.Items.Clear(); //clear combobox before load form
            con.Open();
            cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select item from Itable order by item asc ";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                textBox4.Items.Add(dr["item"].ToString());
            }
            con.Close();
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
                        string query = "INSERT INTO [Order] (Order_id,Table_no,Customer_Name,Item_Name,Category,Type,Quantity,Price) VALUES (@Order_id,@Table_no,@Customer_Name,@Item_Name,@Category,@Type,@Quantity,@Price)";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@Order_id", int.Parse(textBox1.Text));
                            cmd.Parameters.AddWithValue("@Table_no", textBox2.Text);
                            cmd.Parameters.AddWithValue("@Customer_Name", textBox3.Text);
                            cmd.Parameters.AddWithValue("@Item_Name", textBox4.Text);
                            cmd.Parameters.AddWithValue("@Category", comboBox1.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@Type", comboBox2.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@Quantity", textBox5.Text);
                            cmd.Parameters.AddWithValue("@Price", textBox6.Text);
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

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox4.Text = string.Empty;
            comboBox2.SelectedIndex = -1;
            comboBox2.Text = string.Empty;  // Clears the text displayed in comboBox2
            comboBox1.SelectedIndex = -1;
            comboBox1.Text = string.Empty;
            textBox5.Text = string.Empty;
            textBox6.Text = string.Empty;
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
                        string query = "UPDATE [Order] SET Order_id = @Order_id,Table_no=@Table_no,Customer_Name = @Customer_Name,Item_Name=@Item_Name,Category = @Category,Type=@Type,Quantity=@Quantity ,Price=@Price WHERE Order_id = @Order_id";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@Order_id", int.Parse(textBox1.Text));
                            cmd.Parameters.AddWithValue("@Table_no", textBox2.Text);
                            cmd.Parameters.AddWithValue("@Customer_Name", textBox3.Text);
                            cmd.Parameters.AddWithValue("@Item_Name", textBox4.Text);
                            cmd.Parameters.AddWithValue("@Category", comboBox1.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@Type", comboBox2.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@Quantity", textBox5.Text);
                            cmd.Parameters.AddWithValue("@Price", textBox6.Text);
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
                        string query = "DELETE FROM [Order] WHERE Order_id = @Order_id";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@Order_id", int.Parse(textBox1.Text));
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
                        string query = "SELECT Order_id,Table_no,Customer_Name,Item_Name,Category,Type,Quantity,Price FROM [Order] WHERE Order_id = @Order_id";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@Order_id", int.Parse(textBox1.Text));
                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    textBox2.Text = dr["Table_no"].ToString();
                                    textBox3.Text = dr["Customer_Name"].ToString();
                                    textBox4.Text = dr["Item_Name"].ToString();
                                    comboBox1.SelectedItem = dr["Category"].ToString();
                                    comboBox2.SelectedItem = dr["Type"].ToString();
                                    textBox5.Text = dr["Quantity"].ToString();
                                    textBox6.Text = dr["Price"].ToString();
                                    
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

        private void label1_Click(object sender, EventArgs e)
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

        private void stockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Stock stc = new Stock();
            stc.Show();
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (textBox4.SelectedItem.ToString() == "Pizza")
            {
                textBox6.Text = "150";
                comboBox1.Text = "Food";
            }
            if (textBox4.SelectedItem.ToString() == "Burger")
            {
                textBox6.Text = "70";
                comboBox1.Text = "Food";
            }
            if (textBox4.SelectedItem.ToString() == "Sandwitch")
            {
                textBox6.Text = "60";
                comboBox1.Text = "Food";
            }
            if (textBox4.SelectedItem.ToString() == "Fries")
            {
                textBox6.Text = "65";
                comboBox1.Text = "Food";
            }
            if (textBox4.SelectedItem.ToString() == "Cold coffee")
            {
                textBox6.Text = "50";
                comboBox1.Text = "Coffee";
            }
            if (textBox4.SelectedItem.ToString() == "Hot coffee")
            {
                textBox6.Text = "55";
                comboBox1.Text = "Coffee";
            }

        }

        
    }
}
