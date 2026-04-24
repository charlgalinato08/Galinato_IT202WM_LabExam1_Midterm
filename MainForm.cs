using System;
using System.Windows.Forms;

namespace MDI_POS_App
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void jeePOSIncToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POSCashierForm newMDIChild = new POSCashierForm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void jeePOSOrderingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POSOrderingForm newMDIChild = new POSOrderingForm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void simplePOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SimplePOSForm newMDIChild = new SimplePOSForm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void jeePOSIncAdminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POS_AdminForm posAdmin = new POS_AdminForm();
            posAdmin.MdiParent = this;
            posAdmin.Show();
        }

        private void jeePOSOrderingAdminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OrderingPOS_AdminForm orderAdmin = new OrderingPOS_AdminForm();
            orderAdmin.MdiParent = this;
            orderAdmin.Show();
        }

        private void userAccountPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            User_AccountFrm newMDIChild = new User_AccountFrm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void payrollApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PayrollForm newMDIChild = new PayrollForm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void employeeRegistrationPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmployeeRegistrationForm newMDIChild = new EmployeeRegistrationForm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void salesReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SalesReportForm newMDIChild = new SalesReportForm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void productReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProductReportForm newMDIChild = new ProductReportForm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void employeesReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmployeeReportForm newMDIChild = new EmployeeReportForm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void payrollReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PayrollReportForm newMDIChild = new PayrollReportForm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void userReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserReportForm newMDIChild = new UserReportForm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }
    }
}
