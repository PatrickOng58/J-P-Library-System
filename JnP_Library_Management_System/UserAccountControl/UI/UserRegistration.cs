using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using JnP_Library_Management_System.LoginHandler.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JnP_Library_Management_System.LoginHandler.Register
{
    public partial class UserRegistration : DevExpress.XtraEditors.XtraForm
    {
        private enum ActionMode { Add, Edit }
        private ActionMode currentAction = ActionMode.Add;

        private UserAccCtrlController userAccCtrlController { set; get; }
        public UserAccountDetail userRegistrationData { get; set; }
        public UserAccountDetailDbContext dbContext { get; set; }
        public bool NewUserAdded { get; private set; } = false;

        public UserRegistration()
        {
            InitializeComponent();
            Initialize();
            this.userAccCtrlController=userAccCtrlController;
            currentAction = ActionMode.Add;
        }

        public UserRegistration(UserAccountDetailDbContext context, UserAccountDetail userToEdit, UserAccCtrlController _UserRegistration)
        {
            InitializeComponent();
            this.userAccCtrlController=_UserRegistration;
            userAccCtrlController.userRegistrationData = userToEdit;
            bsRegisterUser.DataSource = userToEdit;
            btnRegister.Text = "Edit";
            lblUserRegisterFormTitle.Text = "Modify Your Account Details";
            currentAction = ActionMode.Edit;
        }

        private void Initialize()
        {
            UserAccountDetailDbContext dbContext = new UserAccountDetailDbContext();
            userAccCtrlController = new UserAccCtrlController(dbContext);
            bsRegisterUser.DataSource = userAccCtrlController.userRegistrationData;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            bsRegisterUser.EndEdit();
            
            if (currentAction == ActionMode.Add)
            {
                userAccCtrlController.AddNewUserAccCtrl();// register new user
                NewUserAdded = true;
            }
            else if (currentAction == ActionMode.Edit)
            {
                userAccCtrlController.EditUserAccCtrl(); // Update user
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtRegisterUsername_TextChanged(object sender, EventArgs e)
        {
            string currentUsername = txtRegisterUsername.Text.Trim();
            userAccCtrlController.formLoadCheckUsername(txtRegisterUsername.Text, picError, picValid);
        }

        private void pbHidePass_Click(object sender, EventArgs e)
        {
            HidePass();
        }

        private void pbShowPass_Click(object sender, EventArgs e)
        {
            ShowPass();
        }

        private void pbHideConfirmPass_Click(object sender, EventArgs e)
        {
            HideConfirmPass();
        }

        private void pbShowConfirmPass_Click(object sender, EventArgs e)
        {
            ShowConfirmPass();
        }


        private void ShowPass()
        {
            string currentPassword = txtRegisterPassword.Text; //save current typed pass

            txtRegisterPassword.Properties.UseSystemPasswordChar = false;
            txtRegisterPassword.Text = currentPassword;
            txtRegisterPassword.SelectionStart = txtRegisterPassword.Text.Length;
            txtRegisterPassword.SelectionLength = 0;
            txtRegisterPassword.Focus();

            pbHidePass.Visible = true;
            pbShowPass.Visible = false;
        }


        private void HidePass()
        {
            string currentPassword = txtRegisterPassword.Text; //save current typed pass

            txtRegisterPassword.Properties.UseSystemPasswordChar = true;
            txtRegisterPassword.Text = currentPassword;
            txtRegisterPassword.SelectionStart = txtRegisterPassword.Text.Length;
            txtRegisterPassword.SelectionLength = 0;
            txtRegisterPassword.Focus();

            pbHidePass.Visible = false;
            pbShowPass.Visible = true;
        }

        private void ShowConfirmPass()
        {
            string currentPassword = txtRegisterConfirmPassword.Text; //save current typed pass

            txtRegisterConfirmPassword.Properties.UseSystemPasswordChar = false;
            txtRegisterConfirmPassword.Text = currentPassword;
            txtRegisterConfirmPassword.SelectionStart = txtRegisterConfirmPassword.Text.Length;
            txtRegisterConfirmPassword.SelectionLength = 0;
            txtRegisterConfirmPassword.Focus();

            pbHideConfirmPass.Visible = true;
            pbShowConfirmPass.Visible = false;
        }

        private void HideConfirmPass()
        {
            string currentPassword = txtRegisterConfirmPassword.Text; //save current typed pass

            txtRegisterConfirmPassword.Properties.UseSystemPasswordChar = true;
            txtRegisterConfirmPassword.Text = currentPassword;
            txtRegisterConfirmPassword.SelectionStart = txtRegisterConfirmPassword.Text.Length;
            txtRegisterConfirmPassword.SelectionLength = 0;
            txtRegisterConfirmPassword.Focus();

            pbHideConfirmPass.Visible = false;
            pbShowConfirmPass.Visible = true;
        }

        private void UserRegistration_Load(object sender, EventArgs e)
        {
            cmbRole.Properties.Items.AddRange(new string[]
            {
                "Admin",
                "Supervisor",
                "Manager",
                "Librarian",
            });
        }
    }
}
