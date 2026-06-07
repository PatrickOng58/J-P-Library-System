using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace C__Testing.Stock_Main.UI
{
    public partial class AdminVerificationForm : DevExpress.XtraEditors.XtraForm
    {
        private bool ifCheck;
        public bool IsVerified { get; private set; } = false;

        public AdminVerificationForm()
        {
            InitializeComponent();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            verifiedPasscode();
        }


        private void verifiedPasscode()
        {
            IsVerified = checkAdminPasscode();

            if (IsVerified)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        public bool checkAdminPasscode()
        {
            var passcode = "haha8888";

            if (txtPasscode.Text == passcode)
            {
                return true;
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Passcode do not match. Please retype.", "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
