using C__Testing.Stock_Main.UI;
using JnP_Library_Management_System.FinesManagemnt.Controller;
using JnP_Library_Management_System.IssuesManagement.Controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JnP_Library_Management_System.FinesManagemnt
{
    public partial class FinesManagementForm : DevExpress.XtraEditors.XtraForm
    {
        public FinesManagementController p_finesManagementController { get; set; }
        public FinesManagementForm()
        {
            InitializeComponent();
            p_finesManagementController = new FinesManagementController(gcFines);
        }

        private void FinesManagementForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            p_finesManagementController.Dispose();
        }

        private void FinesManagementForm_Load(object sender, EventArgs e)
        {
            formLoad();
        }

        private void btnDeleteFines_Click(object sender, EventArgs e)
        {
            using (var verifyForm = new AdminVerificationForm())
            {
                var result = verifyForm.ShowDialog();

                if (result == DialogResult.OK && verifyForm.IsVerified)
                {
                    p_finesManagementController.DeleteFines();
                }
                else
                {
                    return;
                }
            }
        }

        private void formLoad()
        {
            bsFines.DataSource = p_finesManagementController.FinesFormLoad();
            bsFines.EndEdit();
        }
        private void btnRefreshFines_Click(object sender, EventArgs e)
        {
            p_finesManagementController.RefreshFinesForm();
        }

        private void btnViewFines_Click(object sender, EventArgs e)
        {
            p_finesManagementController.OpenViewDetailForm(gcFines);
        }
    }
}
