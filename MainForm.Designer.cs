namespace MDI_POS_App
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.mainMenuStrip = new System.Windows.Forms.MenuStrip();
            this.posCashierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.jeePOSIncToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.jeePOSOrderingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.simplePOSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.posAdministratorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.jeePOSIncAdminToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.jeePOSOrderingAdminToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userAccountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userAccountPageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.payrollToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.payrollApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.employeeInformationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.employeeRegistrationPageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salesReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.productReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.employeesReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.payrollReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.windowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileVerticalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileHorizontalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cascadeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mainToolStrip = new System.Windows.Forms.ToolStrip();
            this.toolStripButtonPOS = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButtonSave = new System.Windows.Forms.ToolStripButton();
            this.mainContextMenuStrip = new System.Windows.Forms.ContextMenuStrip();
            this.contextTileVerticalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextTileHorizontalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextCascadeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();

            this.mainMenuStrip.SuspendLayout();
            this.mainToolStrip.SuspendLayout();
            this.SuspendLayout();

            this.mainMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.posCashierToolStripMenuItem,
                this.posAdministratorToolStripMenuItem,
                this.userAccountToolStripMenuItem,
                this.payrollToolStripMenuItem,
                this.employeeInformationToolStripMenuItem,
                this.reportsToolStripMenuItem,
                this.windowToolStripMenuItem
            });
            this.mainMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.mainMenuStrip.Name = "mainMenuStrip";
            this.mainMenuStrip.Size = new System.Drawing.Size(984, 24);
            this.mainMenuStrip.TabIndex = 0;
            this.mainMenuStrip.Text = "mainMenuStrip";

            this.posCashierToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.jeePOSIncToolStripMenuItem,
                this.jeePOSOrderingToolStripMenuItem,
                this.simplePOSToolStripMenuItem,
                this.logoutToolStripMenuItem
            });
            this.posCashierToolStripMenuItem.Name = "posCashierToolStripMenuItem";
            this.posCashierToolStripMenuItem.Text = "POS Cashier";

            this.jeePOSIncToolStripMenuItem.Name = "jeePOSIncToolStripMenuItem";
            this.jeePOSIncToolStripMenuItem.Text = "4Jee POS Inc.";
            this.jeePOSIncToolStripMenuItem.Click += new System.EventHandler(this.jeePOSIncToolStripMenuItem_Click);

            this.jeePOSOrderingToolStripMenuItem.Name = "jeePOSOrderingToolStripMenuItem";
            this.jeePOSOrderingToolStripMenuItem.Text = "4Jee POS Ordering";
            this.jeePOSOrderingToolStripMenuItem.Click += new System.EventHandler(this.jeePOSOrderingToolStripMenuItem_Click);

            this.simplePOSToolStripMenuItem.Name = "simplePOSToolStripMenuItem";
            this.simplePOSToolStripMenuItem.Text = "Simple POS";
            this.simplePOSToolStripMenuItem.Click += new System.EventHandler(this.simplePOSToolStripMenuItem_Click);

            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);

            this.posAdministratorToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.jeePOSIncAdminToolStripMenuItem,
                this.jeePOSOrderingAdminToolStripMenuItem
            });
            this.posAdministratorToolStripMenuItem.Name = "posAdministratorToolStripMenuItem";
            this.posAdministratorToolStripMenuItem.Text = "POS Administrator";

            this.jeePOSIncAdminToolStripMenuItem.Name = "jeePOSIncAdminToolStripMenuItem";
            this.jeePOSIncAdminToolStripMenuItem.Text = "4Jee POS Inc.";
            this.jeePOSIncAdminToolStripMenuItem.Click += new System.EventHandler(this.jeePOSIncAdminToolStripMenuItem_Click);

            this.jeePOSOrderingAdminToolStripMenuItem.Name = "jeePOSOrderingAdminToolStripMenuItem";
            this.jeePOSOrderingAdminToolStripMenuItem.Text = "4Jee POS Ordering";
            this.jeePOSOrderingAdminToolStripMenuItem.Click += new System.EventHandler(this.jeePOSOrderingAdminToolStripMenuItem_Click);

            this.userAccountToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.userAccountPageToolStripMenuItem
            });
            this.userAccountToolStripMenuItem.Name = "userAccountToolStripMenuItem";
            this.userAccountToolStripMenuItem.Text = "User Account";

            this.userAccountPageToolStripMenuItem.Name = "userAccountPageToolStripMenuItem";
            this.userAccountPageToolStripMenuItem.Text = "User Account Page";
            this.userAccountPageToolStripMenuItem.Click += new System.EventHandler(this.userAccountPageToolStripMenuItem_Click);

            this.payrollToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.payrollApplicationToolStripMenuItem
            });
            this.payrollToolStripMenuItem.Name = "payrollToolStripMenuItem";
            this.payrollToolStripMenuItem.Text = "Payroll";

            this.payrollApplicationToolStripMenuItem.Name = "payrollApplicationToolStripMenuItem";
            this.payrollApplicationToolStripMenuItem.Text = "Payroll Application";
            this.payrollApplicationToolStripMenuItem.Click += new System.EventHandler(this.payrollApplicationToolStripMenuItem_Click);

            this.employeeInformationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.employeeRegistrationPageToolStripMenuItem
            });
            this.employeeInformationToolStripMenuItem.Name = "employeeInformationToolStripMenuItem";
            this.employeeInformationToolStripMenuItem.Text = "Employee Information";

            this.employeeRegistrationPageToolStripMenuItem.Name = "employeeRegistrationPageToolStripMenuItem";
            this.employeeRegistrationPageToolStripMenuItem.Text = "Employee Registration Page";
            this.employeeRegistrationPageToolStripMenuItem.Click += new System.EventHandler(this.employeeRegistrationPageToolStripMenuItem_Click);

            this.reportsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.salesReportsToolStripMenuItem,
                this.productReportsToolStripMenuItem,
                this.employeesReportsToolStripMenuItem,
                this.payrollReportsToolStripMenuItem,
                this.userReportsToolStripMenuItem
            });
            this.reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            this.reportsToolStripMenuItem.Text = "Reports";

            this.salesReportsToolStripMenuItem.Name = "salesReportsToolStripMenuItem";
            this.salesReportsToolStripMenuItem.Text = "Sales Reports";
            this.salesReportsToolStripMenuItem.Click += new System.EventHandler(this.salesReportsToolStripMenuItem_Click);

            this.productReportsToolStripMenuItem.Name = "productReportsToolStripMenuItem";
            this.productReportsToolStripMenuItem.Text = "Product Reports";
            this.productReportsToolStripMenuItem.Click += new System.EventHandler(this.productReportsToolStripMenuItem_Click);

            this.employeesReportsToolStripMenuItem.Name = "employeesReportsToolStripMenuItem";
            this.employeesReportsToolStripMenuItem.Text = "Employees Reports";
            this.employeesReportsToolStripMenuItem.Click += new System.EventHandler(this.employeesReportsToolStripMenuItem_Click);

            this.payrollReportsToolStripMenuItem.Name = "payrollReportsToolStripMenuItem";
            this.payrollReportsToolStripMenuItem.Text = "Payroll Reports";
            this.payrollReportsToolStripMenuItem.Click += new System.EventHandler(this.payrollReportsToolStripMenuItem_Click);

            this.userReportsToolStripMenuItem.Name = "userReportsToolStripMenuItem";
            this.userReportsToolStripMenuItem.Text = "User Reports";
            this.userReportsToolStripMenuItem.Click += new System.EventHandler(this.userReportsToolStripMenuItem_Click);

            this.windowToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tileVerticalToolStripMenuItem,
                this.tileHorizontalToolStripMenuItem,
                this.cascadeToolStripMenuItem
            });
            this.windowToolStripMenuItem.Name = "windowToolStripMenuItem";
            this.windowToolStripMenuItem.Text = "Window";

            this.tileVerticalToolStripMenuItem.Name = "tileVerticalToolStripMenuItem";
            this.tileVerticalToolStripMenuItem.Text = "Tile Vertical";
            this.tileVerticalToolStripMenuItem.Click += new System.EventHandler(this.tileVerticalToolStripMenuItem_Click);

            this.tileHorizontalToolStripMenuItem.Name = "tileHorizontalToolStripMenuItem";
            this.tileHorizontalToolStripMenuItem.Text = "Tile Horizontal";
            this.tileHorizontalToolStripMenuItem.Click += new System.EventHandler(this.tileHorizontalToolStripMenuItem_Click);

            this.cascadeToolStripMenuItem.Name = "cascadeToolStripMenuItem";
            this.cascadeToolStripMenuItem.Text = "Cascade";
            this.cascadeToolStripMenuItem.Click += new System.EventHandler(this.cascadeToolStripMenuItem_Click);

            this.mainToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.toolStripButtonPOS,
                this.toolStripSeparator1,
                this.toolStripButtonSave
            });
            this.mainToolStrip.Location = new System.Drawing.Point(0, 24);
            this.mainToolStrip.Name = "mainToolStrip";
            this.mainToolStrip.Size = new System.Drawing.Size(984, 25);
            this.mainToolStrip.TabIndex = 1;
            this.mainToolStrip.Text = "mainToolStrip";

            this.toolStripButtonPOS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonPOS.Name = "toolStripButtonPOS";
            this.toolStripButtonPOS.Text = "POS";
            this.toolStripButtonPOS.Click += new System.EventHandler(this.jeePOSIncToolStripMenuItem_Click);

            this.toolStripSeparator1.Name = "toolStripSeparator1";

            this.toolStripButtonSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButtonSave.Image = System.Drawing.SystemIcons.Application.ToBitmap();
            this.toolStripButtonSave.Name = "toolStripButtonSave";
            this.toolStripButtonSave.Text = "Save";

            this.mainContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.contextTileVerticalToolStripMenuItem,
                this.contextTileHorizontalToolStripMenuItem,
                this.contextCascadeToolStripMenuItem
            });
            this.mainContextMenuStrip.Name = "mainContextMenuStrip";

            this.contextTileVerticalToolStripMenuItem.Name = "contextTileVerticalToolStripMenuItem";
            this.contextTileVerticalToolStripMenuItem.Text = "Tile Vertical";
            this.contextTileVerticalToolStripMenuItem.Click += new System.EventHandler(this.tileVerticalToolStripMenuItem_Click);

            this.contextTileHorizontalToolStripMenuItem.Name = "contextTileHorizontalToolStripMenuItem";
            this.contextTileHorizontalToolStripMenuItem.Text = "Tile Horizontal";
            this.contextTileHorizontalToolStripMenuItem.Click += new System.EventHandler(this.tileHorizontalToolStripMenuItem_Click);

            this.contextCascadeToolStripMenuItem.Name = "contextCascadeToolStripMenuItem";
            this.contextCascadeToolStripMenuItem.Text = "Cascade";
            this.contextCascadeToolStripMenuItem.Click += new System.EventHandler(this.cascadeToolStripMenuItem_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.mainToolStrip);
            this.Controls.Add(this.mainMenuStrip);
            this.ContextMenuStrip = this.mainContextMenuStrip;
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.mainMenuStrip;
            this.Name = "MainForm";
            this.Text = "POINT OF SALE - Main";

            this.mainMenuStrip.ResumeLayout(false);
            this.mainMenuStrip.PerformLayout();
            this.mainToolStrip.ResumeLayout(false);
            this.mainToolStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip mainMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem posCashierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem jeePOSIncToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem jeePOSOrderingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem simplePOSToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem posAdministratorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem jeePOSIncAdminToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem jeePOSOrderingAdminToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userAccountToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userAccountPageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem payrollToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem payrollApplicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem employeeInformationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem employeeRegistrationPageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salesReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem productReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem employeesReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem payrollReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem windowToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileVerticalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileHorizontalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cascadeToolStripMenuItem;
        private System.Windows.Forms.ToolStrip mainToolStrip;
        private System.Windows.Forms.ToolStripButton toolStripButtonPOS;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton toolStripButtonSave;
        private System.Windows.Forms.ContextMenuStrip mainContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem contextTileVerticalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem contextTileHorizontalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem contextCascadeToolStripMenuItem;
    }
}
