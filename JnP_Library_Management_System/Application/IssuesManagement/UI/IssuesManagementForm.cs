using C__Testing.Stock_Main.UI;
using JnP_Library_Management_System.IssuesManagement.Controller;
using JnP_Library_Management_System.MembersManagement.Controller;
using JnP_Library_Management_System.MembersManagement.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JnP_Library_Management_System.IssuesManagement.UI
{
    public partial class IssuesManagementForm : DevExpress.XtraEditors.XtraForm
    {
        public IssuesManagementController p_issuesManagementController { get; set; }
        public IssuesManagementForm()
        {
            InitializeComponent();
            p_issuesManagementController = new IssuesManagementController(gcBorrowers);
        }

        private void btnAddNewBorrowers_Click(object sender, EventArgs e)
        {
            using (AddOrEditBorrowers issuesManagement = new AddOrEditBorrowers())
            {
                var result = issuesManagement.ShowDialog();
                if (issuesManagement.NewBorrowersAdded)
                {
                    p_issuesManagementController.LoadBorrowers();
                }
            }
        }

        private void IssuesManagementForm_Load(object sender, EventArgs e)
        {
            p_issuesManagementController.LoadBorrowers();
        }

        private void btnRefreshBorrowers_Click(object sender, EventArgs e)
        {
            p_issuesManagementController.LoadBorrowers();
        }

        private void btnModifyBorrowers_Click(object sender, EventArgs e)
        {
            p_issuesManagementController.OpenEditForm(gcBorrowers);
        }

        private void btnDeleteBorrowers_Click(object sender, EventArgs e)
        {
            using (var verifyForm = new AdminVerificationForm())
            {
                var result = verifyForm.ShowDialog();

                if (result == DialogResult.OK && verifyForm.IsVerified)
                {
                    p_issuesManagementController.DeleteBorrower();
                }
                else
                {
                    return;
                }
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            p_issuesManagementController.OpenViewDetailForm(gcBorrowers);
        }

        private void IssuesManagementForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            p_issuesManagementController?.Dispose();
        }
    }
}
