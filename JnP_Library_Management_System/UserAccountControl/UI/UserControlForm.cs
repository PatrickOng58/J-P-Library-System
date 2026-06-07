using C__Testing.Stock_Main.UI;
using JnP_Library_Management_System.LoginHandler.Register;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JnP_Library_Management_System.LoginHandler.UserAccountControl.UI
{
    public partial class UserControlForm : DevExpress.XtraEditors.XtraForm
    {
        private UserAccCtrlController p_UserAccCtrl;
        public UserControlForm()
        {
            InitializeComponent();
            p_UserAccCtrl = new UserAccCtrlController(gcUserAccount);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            p_UserAccCtrl.RefreshUserAcc();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            p_UserAccCtrl.OpenEditForm(gcUserAccount);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (var verifyForm = new AdminVerificationForm())
            {
                var result = verifyForm.ShowDialog();

                if (result == DialogResult.OK && verifyForm.IsVerified)
                {
                    p_UserAccCtrl.DeleteUserAccCtrl();
                }
                else
                {
                    return;
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Back();
        }

        private void gcUserAccount_Load(object sender, EventArgs e)
        {
            bsUserAcc.DataSource = p_UserAccCtrl.UserAccountFormLoad();
            bsUserAcc.EndEdit();
        }
        private void Back()
        {
            DialogResult result = DevExpress.XtraEditors.XtraMessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Hide();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using(UserRegistration registerForm = new UserRegistration())
            {
                var result = registerForm.ShowDialog();
                if (registerForm.NewUserAdded)
                {
                    p_UserAccCtrl.RefreshUserAcc();
                }
            }
        }
    }
}
