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
    public partial class frmBill : Form
    {
        string str;
        SqlConnection con = new SqlConnection(Class1.constr);
        SqlCommand cmd;
        SqlDataReader dr;
        public frmBill()
        {
            InitializeComponent();
            txtdeleupdate.Visible = false;

        }


        private void frmBill_Load_Load(object sender, EventArgs e)
        {

        }


        private void frmBill_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'mydbDataSet.Bill' table. You can move, or remove it, as needed.
            //this.billTableAdapter.Fill(this.mydbDataSet.Bill);
            // TODO: This line of code loads data into the 'mydbDataSet.Bill' table. You can move, or remove it, as needed.
            //this.billTableAdapter.Fill(this.mydbDataSet.Bill);
            cmbproduct.Select();

            cmbproduct.Items.Clear(); //clear combobox before load form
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
                cmbproduct.Items.Add(dr["item"].ToString());
            }
            con.Close();
            LoadBillNo();
            if (dataGridView1.Columns.Count > 5)
            {
                dataGridView1.Columns[5].Visible = false;
            }
            if (dataGridView1.Columns.Count > 6)
            {
                dataGridView1.Columns[6].Visible = false;
            }

        }

        public void LoadBillNo()
        {
            int a;
            string str = (Class1.constr);
            con = new SqlConnection(Class1.constr);
            con.Open();
            string query = "select Max(billno) from Table1 ";
            cmd = new SqlCommand(query, con);

            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string val = dr[0].ToString();
                if (val == "")
                {
                    txtbill.Text = "1";

                }
                else
                {
                    a = Convert.ToInt32(dr[0].ToString());
                    a = a + 1;
                    txtbill.Text = a.ToString();
                }
                con.Close();
            }
        }

        private void txtbill_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnadd_Click_1(object sender, EventArgs e)
        {

            if (cmbproduct.Text == "")
            {
                MessageBox.Show("Product Name is Empty");

            }
            else if (txtprice.Text == "")
            {
                MessageBox.Show("Product Price is Empty");
            }
            else if (txtqty.Text == "")
            {
                MessageBox.Show("Product Qty is Empty");
            }
            else
            {
                if (txtdeleupdate.Text == "")
                {
                    try
                    {
                        // Add a new row to the DataGridView
                        int row = dataGridView1.Rows.Add();

                        // Set the values for the new row
                        dataGridView1["pname", row].Value = cmbproduct.Text;
                        dataGridView1["price", row].Value = txtprice.Text;  // You may need to validate the text if it's numeric
                        dataGridView1["qty", row].Value = txtqty.Text;      // Validate as needed
                        dataGridView1["amt", row].Value = txtamt.Text;   // Validate as needed
                        dataGridView1["billno", row].Value = txtbill.Text;
                        dataGridView1["date", row].Value = dateTimePicker1.Value.ToString("dd-MM-yyyy");

                        // Refresh the DataGridView to ensure changes are visible
                        dataGridView1.Refresh();

                        // Set focus back to product combo box for convenience
                        cmbproduct.Focus();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error adding row to DataGridView: " + ex.Message);
                    }

                    dataGridView1.Refresh();
                    cmbproduct.Focus();

                    if (dataGridView1.Rows.Count > 0)
                    {
                        dataGridView1.CurrentCell = dataGridView1.Rows[dataGridView1.Rows.Count - 1].Cells[1];
                    }

                }
                else
                {
                    //update rows from gridview to textbox and after edit textbox to gridview
                    int i;
                    i = Convert.ToInt32(txtdeleupdate.Text);
                    DataGridViewRow row = dataGridView1.Rows[i - 1];
                    row.Cells[1].Value = cmbproduct.Text;
                    row.Cells[2].Value = txtprice.Text;
                    row.Cells[3].Value = txtqty.Text;
                    row.Cells[4].Value = txtamt.Text;
                    btnadd.Text = "Add";


                }
                cleartextbox();
                gridtotal();

                calAmount();
                cmbproduct.Text = "";
                txtprice.Text = "";
                txtqty.Text = "";
                txtamt.Text = "";

            }
        }

        private void txtdelete_Click(object sender, EventArgs e)
        {
            if (txtdeleupdate.Text == "")
            {
                MessageBox.Show("Select product is Delete");

            }
            else
            {
                foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    if (!row.IsNewRow) dataGridView1.Rows.Remove(row);
                }
            }
            btnadd.Text = "add";
            gridtotal();
            cleartextbox();
        }

        private void btnclear_Click_1(object sender, EventArgs e)
        {
            string connectionString = Class1.constr; // Ensure this is correctly set
            using (SqlConnection con = new SqlConnection(connectionString))
                cmbproduct.Text = "";
            txtprice.Text = "";
            txtqty.Text = "";
            txtamt.Text = "";
            txtdeleupdate.Text = "";
            txtbillamt.Text = "";
            txtdiscount.Text = "";
            txtnetpay.Text = "";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            this.dataGridView1.Rows[e.RowIndex].Cells[0].Value = (e.RowIndex +1).ToString();
        }
        int i;
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            i = e.RowIndex;
            DataGridViewRow row = dataGridView1.Rows[i];
            cmbproduct.Text = row.Cells[1].Value.ToString();
            txtprice.Text = row.Cells[2].Value.ToString();
            txtqty.Text = row.Cells[3].Value.ToString();
            txtamt.Text = row.Cells[4].Value.ToString();
            txtdeleupdate.Text = row.Cells[0].Value.ToString();

            btnadd.Text = "update";

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (txtdeleupdate.Text == "")
            {
                MessageBox.Show("Select product is Delete");

            }
            else
            {
                foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    if (!row.IsNewRow) dataGridView1.Rows.Remove(row);
                }
            }
            btnadd.Text = "add";
            gridtotal();
            cleartextbox();
        }
        public void cleartextbox()
        {
            cmbproduct.Text = "";
            txtprice.Text = "";
            txtqty.Text = "";
            txtamt.Text = "";
            txtdeleupdate.Text = "";
        }
        public void calAmount()
        {
            double a1, b1, i;
            double.TryParse(txtprice.Text, out a1);
            double.TryParse(txtqty.Text, out b1);
            i = a1 * b1;
            if (i > 0)
            {
                txtamt.Text = i.ToString("c").Remove(0, 1);
            }

        }

        private void txtqty_TextChanged(object sender, EventArgs e)
        {
            calAmount();
        }

        private void cmbproduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbproduct.SelectedItem.ToString() == "Pizza")
            {
                txtprice.Text = "150";
            }
            if (cmbproduct.SelectedItem.ToString() == "Burger")
            {
                txtprice.Text = "70";
            }
            if (cmbproduct.SelectedItem.ToString() == "Sandwitch")
            {
                txtprice.Text = "60";
            }
            if (cmbproduct.SelectedItem.ToString() == "Fries")
            {
                txtprice.Text = "65";
            }
            if (cmbproduct.SelectedItem.ToString() == "Cold coffee")
            {
                txtprice.Text = "50";
            }
            if (cmbproduct.SelectedItem.ToString() == "Hot coffee")
            {
                txtprice.Text = "55";
            }

        }




        private void txtprice_TextChanged(object sender, EventArgs e)
        {
            calAmount();

        }
        public void gridtotal()
        {
            double sum = 0;
            for (int i = 0; i < dataGridView1.Rows.Count; ++i)
            {
                sum += Convert.ToDouble(dataGridView1.Rows[i].Cells[3].Value);
            }
            txtbillamt.Text = sum.ToString();
        }


        public void discal()
        {
            double a2, b2, i;
            double.TryParse(txtbillamt.Text, out a2);
            double.TryParse(txtdiscount.Text, out b2);
            i = a2 - b2;  // totalbillamount-discount
            if (i > 0)
            {
                txtnetpay.Text = i.ToString("C").Remove(0, 1);
            }
        }







        private void txtbillamt_TextChanged(object sender, EventArgs e)
        {
            discal();

        }

        private void txtdiscount_TextChanged(object sender, EventArgs e)
        {
            discal();

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        
        {  

    try
    {
        // Save bill details to Table1
        int billno = Convert.ToInt32(txtbill.Text);
        DateTime billdate = dateTimePicker1.Value;
        decimal billamount = Convert.ToDecimal(txtbillamt.Text);
        decimal disamount = string.IsNullOrEmpty(txtdiscount.Text) ? 0 : Convert.ToDecimal(txtdiscount.Text);
        decimal netpay = Convert.ToDecimal(txtnetpay.Text);

        // SQL query to insert data into Table1 (Bill data)
        string queryTable1 = "INSERT INTO Table1 (billno, billdate, billamount,disamount, netpay) " +
                             "VALUES (@billno, @billdate, @billamount, @disamount, @netpay)";

        using (SqlConnection con = new SqlConnection(Class1.constr))
        {
            using (SqlCommand cmd = new SqlCommand(queryTable1, con))
            {
                // Add parameters for Table1 data
                cmd.Parameters.AddWithValue("@billno", billno);
                cmd.Parameters.AddWithValue("@billdate", billdate);
                cmd.Parameters.AddWithValue("@billamount", billamount);
                cmd.Parameters.AddWithValue("@disamount",disamount);
                cmd.Parameters.AddWithValue("@netpay", netpay);

                // Open the connection and execute the command
                con.Open();
                cmd.ExecuteNonQuery();
            }

            // Save each row from DataGridView to Table2 (Product details)
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    // Get values from the DataGridView row
                   
                    string pname = row.Cells["pname"].Value.ToString();
                    decimal price = Convert.ToDecimal(row.Cells["price"].Value);
                    int qty = Convert.ToInt32(row.Cells["qty"].Value);
                    decimal amt = Convert.ToDecimal(row.Cells["amt"].Value);
                    DateTime date = dateTimePicker1.Value;

                    // SQL query to insert data into Table2 (Product details)
                    string queryTable2 = "INSERT INTO Table2 (billno, pname, price, qty, amt, date) " +
                                         "VALUES (@billno, @pname, @price, @qty, @amt, @date)";

                    using (SqlCommand cmd2 = new SqlCommand(queryTable2, con))
                    {
                        // Add parameters for Table2 data
                        cmd2.Parameters.AddWithValue("@billno", billno);  // Use the same BillNo for both tables
                        cmd2.Parameters.AddWithValue("@pname", pname);
                        cmd2.Parameters.AddWithValue("@price",price);
                        cmd2.Parameters.AddWithValue("@qty", qty);
                        cmd2.Parameters.AddWithValue("@amt", amt);
                        cmd2.Parameters.AddWithValue("@date", date);

                        // Execute the command for Table2
                        cmd2.ExecuteNonQuery();
                    }
                }
            }

            // Close the connection after both Table1 and Table2 operations
            con.Close();
        }

        // Show success message
        MessageBox.Show("Bill and products saved successfully!", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
    catch (Exception ex)
    {
        MessageBox.Show("Error saving data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

        private void Print_Click(object sender, EventArgs e)
        {
            Formreport c = new Formreport();
            c.Show();
        }

        private void billReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Formreport a = new Formreport();
            a.Show();
        }

}


         }

            //private void btnsave_Click(object sender, EventArgs e)

        
    






    

        






















        

        

        

        