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
    public partial class frmEmployee : Form
    {
        string str;
        SqlConnection con = new SqlConnection(Class1.constr);
        SqlCommand cmd;
        SqlDataReader dr;
        public frmEmployee()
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
        public void LoadempNo()
        {
            int a;
            string str = (Class1.constr);
            con = new SqlConnection(Class1.constr);
            con.Open();
            string query = "select Max(empid) from Employee";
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
        
     

        private void bindingNavigator1_RefreshItems(object sender, EventArgs e)
        {

        }

        private void frmEmployee_Load(object sender, EventArgs e)
        {
            LoadempNo();

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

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
                        string query = "INSERT INTO Employee (empid,empname,address,gender,qualification,contactno,joineddate,salary) VALUES (@empid, @empname, @address,@gender,@qualification,@contactno,@joineddate,@salary)";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {

                            cmd.Parameters.AddWithValue("@empid", int.Parse(textBox1.Text));
                            cmd.Parameters.AddWithValue("@empname", textBox2.Text);
                            cmd.Parameters.AddWithValue("@address", textBox3.Text);
                            cmd.Parameters.AddWithValue("@gender", comboBox1.SelectedItem.ToString());
                            
                            cmd.Parameters.AddWithValue("@qualification", textBox5.Text);
                            Int64 contactno;
                            if (!Int64.TryParse(textBox6.Text, out contactno) || textBox6.Text.Length != 10)
                            {
                                MessageBox.Show("Please enter a valid 10-digit contact number.");
                                return;
                            }
                            cmd.Parameters.AddWithValue("@contactno", Int64.Parse(textBox6.Text));
                            cmd.Parameters.AddWithValue("@joineddate", dateTimePicker1.Value.ToString("yyyy-MM-dd"));
                            
                            cmd.Parameters.AddWithValue("@salary", textBox8.Text);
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

        private void pictureBox1_Click(object sender, EventArgs e)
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void customerToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            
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

        private void supplierToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmSupplier sup = new frmSupplier();
            sup.Show();
        }

        private void billToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void addEmployeeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEmployee emp = new frmEmployee();
            emp.Show();
            
        }

        private void updateInnfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmupdateEmployee e1 = new FrmupdateEmployee();
            e1.Show();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void addCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCustomer cst = new frmCustomer();
            cst.Show();
        }

        private void updateInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmupdatecustomer up = new frmupdatecustomer();
            up.Show();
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

        private void billReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Formreport c = new Formreport();
            c.Show();
        }
    } 
}
