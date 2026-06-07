using C__Testing.Stock_Main.UI;
using DevExpress.CodeParser;
using DevExpress.XtraGrid;
using JnP_Library_Management_System.MembersManagement.Controller;
using JnP_Library_Management_System.MembersManagement.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JnP_Library_Management_System.MembersManagement.UI
{
    public partial class MemberManagementForm : DevExpress.XtraEditors.XtraForm
    {
        private MemberManagementController p_MembersManagementCtrl;
        public MemberManagementForm()
        {
            InitializeComponent();
            p_MembersManagementCtrl = new MemberManagementController(gcMembers);
        }
        private void btnRefreshMember_Click(object sender, EventArgs e)
        {
            p_MembersManagementCtrl.LoadMembers();
        }

        private void btnModifyMember_Click(object sender, EventArgs e)
        {
            p_MembersManagementCtrl.OpenEditForm(gcMembers);
        }

        private void MemberManagementForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            p_MembersManagementCtrl.Dispose();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            p_MembersManagementCtrl.OpenViewDetailForm(gcMembers);
        }
        private void MemberManagementForm_Load(object sender, EventArgs e)
        {
            p_MembersManagementCtrl.LoadMembers();
        }
        private void btnAddNewMember_Click(object sender, EventArgs e)
        {
            using (AddOrEditMembersForm membersManagement = new AddOrEditMembersForm())
            {
                var result = membersManagement.ShowDialog();
                if (membersManagement.NewMembersAdded)
                {
                    p_MembersManagementCtrl.LoadMembers();
                }
            }
        }

        private void btnDeleteMember_Click(object sender, EventArgs e)
        {
            using (var verifyForm = new AdminVerificationForm())
            {
                var result = verifyForm.ShowDialog();

                if (result == DialogResult.OK && verifyForm.IsVerified)
                {
                    p_MembersManagementCtrl.DeleteMembers();
                }
                else
                {
                    return;
                }
            }
        }
    }
}
