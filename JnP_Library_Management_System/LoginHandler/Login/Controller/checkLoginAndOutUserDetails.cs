using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using JnP_Library_Management_System.BooksManagement;
using JnP_Library_Management_System.LoginHandler.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JnP_Library_Management_System.LoginHandler.Controller
{
    public static class LoggedInAndOutUser
    {
        public static string UserName { get; set; }
        public static string Role { get; set; }
    }
    public class checkLoginAndOutUserDetails
    {
        public UserAccountDetailDbContext dbContext { get; set; }
        public UserAccountDetail loginData { get; set; }

        private SplashScreenManager splashManager;

        public checkLoginAndOutUserDetails(UserAccountDetailDbContext dbContext)
        {
            this.dbContext = dbContext;
            loginData = new UserAccountDetail();
        }

        public checkLoginAndOutUserDetails(UserAccountDetailDbContext dbContext, SplashScreenManager splashManager)
        {
            this.dbContext = dbContext;
            this.splashManager = splashManager;
            loginData = new UserAccountDetail();
        }

        public void LoginCheckUser(Form loginForm)
        {
            using (var context = new UserAccountDetailDbContext())
            {
                splashManager.ShowWaitForm();
                try
                {
                    if (loginData == null || string.IsNullOrWhiteSpace(loginData.User_Name) || string.IsNullOrWhiteSpace(loginData.Password))
                    {
                        splashManager.CloseWaitForm();
                        DevExpress.XtraEditors.XtraMessageBox.Show("Please enter both username and password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string username = loginData.User_Name.Trim();
                    string password = loginData.Password.Trim();

                    var user = context._UserAccountDetail.FirstOrDefault(u => u.User_Name == username);
                    if (user == null)
                    {
                        splashManager.CloseWaitForm();
                        DevExpress.XtraEditors.XtraMessageBox.Show("Username not found.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (user.Password != password)
                    {
                        splashManager.CloseWaitForm();
                        DevExpress.XtraEditors.XtraMessageBox.Show("Incorrect password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    splashManager.CloseWaitForm();
                    var user2 = context._UserAccountDetail.FirstOrDefault(u => u.User_Name == username&& u.Password == password);
                    if (user2 != null)
                    {
                        user.Last_Login = DateTime.Now;
                        context.SaveChanges();
                        LoggedInAndOutUser.UserName = user.User_Name;
                        LoggedInAndOutUser.Role = user.Role;

                        DevExpress.XtraEditors.XtraMessageBox.Show($"Welcome, {user.User_Name}!", "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        HomeDashboardForm homeForm = new HomeDashboardForm();
                        homeForm.Show();
                        loginForm.Hide();
                    }
                }
                catch (Exception ex)
                {
                    {
                        splashManager.CloseWaitForm();
                        DevExpress.XtraEditors.XtraMessageBox.Show("An error occurred: " + ex.Message);
                    }
                }
            }
        }

        public void handleLogout()
        {
            DialogResult result = DevExpress.XtraEditors.XtraMessageBox.Show("Are you sure you want to Log Out?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                using (var context = new UserAccountDetailDbContext())
                {
                    var user = context._UserAccountDetail.FirstOrDefault(u => u.User_Name == LoggedInAndOutUser.UserName);
                    if (user != null)
                    {
                        user.Last_LogOut= DateTime.Now;
                        context.SaveChanges();
                    }
                }
                Application.Restart();
                LoggedInAndOutUser.UserName = null;
            }
        }
    }
}
