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
    public partial class FrmLogin : Form
    {
        string str;
        SqlConnection con= new SqlConnection(Class1.constr);
        SqlCommand cmd;
        SqlDataReader dr;

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void _txtname(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            con.Open();
            str= "select username,password from Login where username='"+ txtUname.Text +" 'and password='"+ txtPasswd.Text + "'" ;
            cmd=new SqlCommand(str,con);
            dr=cmd.ExecuteReader();
            if(dr.Read())
            {
                MessageBox.Show("Login Successfull!");
                MDIParent1 md = new MDIParent1();
                md.ShowDialog();
            }
            else
            {
                MessageBox.Show("Login Failed!");
            }

            con.Close();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }

        private void txtUname_TextChanged(object sender, EventArgs e)
        {
        
        }

        private void txtPasswd_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
