using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using DevExpress.XtraWaitForm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using JnP_Library_Management_System.LoginHandler.Model;
using JnP_Library_Management_System.LoginHandler.Controller;
using JnP_Library_Management_System.LoginHandler.Register;
using JnP_Library_Management_System.LoginHandler.SplashScreen.Loading;



namespace JnP_Library_Management_System
{
    public partial class UserLoginPage : DevExpress.XtraEditors.XtraForm
    {
        private checkLoginAndOutUserDetails loginCtrl { get; set; }
        private bool ifCheck = true;
        public SplashScreenManager SplashLoading;

        public UserLoginPage()
        {
            InitializeComponent();
            Initialize();
        }

        public void Initialize()
        {
            UserAccountDetailDbContext dbContext = new UserAccountDetailDbContext();
            SplashLoading = new SplashScreenManager(this, typeof(WaitForm3), true, true);
            loginCtrl = new checkLoginAndOutUserDetails(dbContext, SplashLoading);
            bsLogin.DataSource = loginCtrl.loginData;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            bsLogin.EndEdit();
            loginCtrl.LoginCheckUser(this);
        }

        private void lblRegister_Click(object sender, EventArgs e)
        {
            UserRegistration registerForm = new UserRegistration();
            registerForm.Show();
        }

        private void pbShowPass_Click(object sender, EventArgs e)
        {
            ShowPassword();
        }

        private void pbHidePass_Click(object sender, EventArgs e)
        {
            HidePassword();
        }

        private void ShowPassword()
        {
            string currentPassword = txtPassword.Text; //save current typed pass

            txtPassword.Properties.UseSystemPasswordChar = false;
            txtPassword.Text = currentPassword;
            txtPassword.SelectionStart = txtPassword.Text.Length;
            txtPassword.SelectionLength = 0;
            txtPassword.Focus();

            pbHidePass.Visible = true;
            pbShowPass.Visible = false;
        }
        private void HidePassword()
        {
            string currentPassword = txtPassword.Text; //save current typed pass

            txtPassword.Properties.UseSystemPasswordChar = true;
            txtPassword.Text = currentPassword;
            txtPassword.SelectionStart = txtPassword.Text.Length;
            txtPassword.SelectionLength = 0;
            txtPassword.Focus();

            pbHidePass.Visible = false;
            pbShowPass.Visible = true;
        }
    }
}
