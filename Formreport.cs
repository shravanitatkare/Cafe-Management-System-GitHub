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
    public partial class Formreport : Form
    {
        public Formreport()
        {
            InitializeComponent();
        }

        private void Formreport_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'mydbDataSet6.Table1' table. You can move, or remove it, as needed.
            this.Table1TableAdapter.Fill(this.mydbDataSet6.Table1);
            // TODO: This line of code loads data into the 'mydbDataSet4.Table2' table. You can move, or remove it, as needed.
            this.Table2TableAdapter.Fill(this.mydbDataSet4.Table2);

            this.reportViewer1.RefreshReport();
            this.reportViewer1.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
