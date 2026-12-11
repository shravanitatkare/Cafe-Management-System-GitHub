using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyProject
{
    public partial class MDIParent1 : Form
    {
        private int childFormNumber = 0;

        public MDIParent1()
        {
            InitializeComponent();
        }

        private void ShowNewForm(object sender, EventArgs e)
        {
            Form childForm = new Form();
            childForm.MdiParent = this;
            childForm.Text = "Window " + childFormNumber++;
            childForm.Show();
        }

        private void OpenFile(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
            }
        }

        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void ToolBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //toolStrip.Visible = toolBarToolStripMenuItem.Checked;
        }

        private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //statusStrip.Visible = statusBarToolStripMenuItem.Checked;
        }

        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }

        private void MDIParent1_Load(object sender, EventArgs e)
        {

        }

        private void customerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCustomer c1 = new frmCustomer();
            c1.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void masterToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void employeeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void employeeToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmEmployee b1 = new frmEmployee();
            b1.Show();
        }

        private void billToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolTip_Popup(object sender, PopupEventArgs e)
        {

        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void orderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOrder n1 = new frmOrder();
            n1.Show();
        }

        private void supplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void calculatorToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void supplierToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmSupplier c1 = new frmSupplier();
            c1.Show();
        }

        private void sToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSupplier c1 = new frmSupplier();
            c1.Show();
        }

        private void saleBillToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBill c1 = new frmBill();
            c1.Show();
        }

        private void billToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmBill c1 = new frmBill();
            c1.Show();

        }

        private void customerToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            
        }

        private void employeeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            
        }

        private void supplierToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmSupplier sup= new frmSupplier();
            sup.Show();
            
        }

        private void stockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Stock stc = new Stock();
            stc.Show();
            
        }

        private void orderToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmOrder ord= new frmOrder();
            ord.Show();
            
        }

        private void billToolStripMenuItem_Click_2(object sender, EventArgs e)
        {
            
                
        }

        private void upadateInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmupdatecustomer b1 = new frmupdatecustomer();
            b1.Show();
            
        }

        private void addCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCustomer c1 = new frmCustomer();
            c1.Show();
        }

        private void addEmployeeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEmployee emp = new frmEmployee();
            emp.Show();
            
        }

        private void updateInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmupdateEmployee e1 = new FrmupdateEmployee();
            e1.Show();
        }

        private void updateBillToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBill bi = new frmBill();
            bi.Show();
            
        }

        private void updateBillToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmupdatebillcs b = new frmupdatebillcs();
            b.Show();
        }

        private void billReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Formreport s = new Formreport();
            s.Show();
        }

        
    }
}
