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
    public partial class frmSupplier : Form
    {
        string str;
        SqlConnection con = new SqlConnection(Class1.constr);
        SqlCommand cmd;
        SqlDataReader dr;
        public frmSupplier()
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
                    string query = "SELECT * FROM Supplier";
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
        public void LoadsupNo()
        {
            int a;
            string str = (Class1.constr);
            con = new SqlConnection(Class1.constr);
            con.Open();
            string query = "select Max(SupplierId) from Supplier ";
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

        private void frmOrder1_Load(object sender, EventArgs e)
        {
            LoadsupNo();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtitemname_TextChanged(object sender, EventArgs e)
        {

        }

        

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void cvitemcategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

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
                        string query = "INSERT INTO Supplier (SupplierId,Supplier_Name,Supplier_Address,Emailid,Supplier_Mobno) VALUES (@SupplierId, @Supplier_Name, @Supplier_Address,@Emailid,@Supplier_Mobno)";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@SupplierId", int.Parse(textBox1.Text));
                            cmd.Parameters.AddWithValue("@Supplier_Name", textBox2.Text);
                            cmd.Parameters.AddWithValue("@Supplier_Address", textBox3.Text);
                            cmd.Parameters.AddWithValue("@Emailid", textBox4.Text);
                            cmd.Parameters.AddWithValue("@Supplier_Mobno", textBox5.Text);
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
            textBox1.Text = string.Empty; // Assuming textBox1 is for empid
            textBox2.Text = string.Empty; // Assuming textBox2 is for empname
            textBox3.Text = string.Empty; // Assuming textBox3 is for address
            textBox4.Text = string.Empty; // Assuming textBox4 is for gender
            textBox5.Text = string.Empty; // Assuming textBox5 is for qualification
            // Optionally, you can set focus to the first field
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
                        string query = "UPDATE Supplier SET SupplierId = @SupplierId, Supplier_Name= @Supplier_Name, Supplier_Address=@Supplier_Address, Emailid=@Emailid, Supplier_Mobno = @Supplier_Mobno";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@SupplierId", int.Parse(textBox1.Text));
                            cmd.Parameters.AddWithValue("@Supplier_Name", textBox2.Text);
                            cmd.Parameters.AddWithValue("@Supplier_Address", textBox3.Text);
                            cmd.Parameters.AddWithValue("@Emailid", textBox4.Text);
                            cmd.Parameters.AddWithValue("@Supplier_Mobno", textBox5.Text);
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
                        string query = "DELETE FROM Supplier WHERE SupplierId = @SupplierId";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@SupplierId", int.Parse(textBox1.Text));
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
                        string query = "SELECT SupplierId,Supplier_Name,Supplier_Address,Emailid,Supplier_Mobno FROM Supplier WHERE SupplierId = @SupplierId";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@SupplierId", int.Parse(textBox1.Text));
                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    textBox2.Text = dr["Supplier_Name"].ToString();
                                    textBox3.Text = dr["Supplier_Address"].ToString();
                                    textBox4.Text = dr["Emailid"].ToString();
                                    textBox5.Text = dr["Supplier_Mobno"].ToString();
                                    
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

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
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

        private void stockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Stock stc = new Stock();
            stc.Show();
        }

        private void billToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBill bi = new frmBill();
            bi.Show();
        }
    }
}
