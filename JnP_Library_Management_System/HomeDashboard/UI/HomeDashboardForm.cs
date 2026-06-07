using C__Testing.Stock_Main.UI;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors.Filtering;
using JnP_Library_Management_System.BookReturnManagement.Controller;
using JnP_Library_Management_System.BookReturnManagement.UI;
using JnP_Library_Management_System.BooksManagement.Controller;
using JnP_Library_Management_System.BooksManagement.UI;
using JnP_Library_Management_System.FinesManagemnt;
using JnP_Library_Management_System.FinesManagemnt.Controller;
using JnP_Library_Management_System.FinesManagemnt.UI;
using JnP_Library_Management_System.HomeDashboard.Controller;
using JnP_Library_Management_System.IssuesManagement.Controller;
using JnP_Library_Management_System.IssuesManagement.UI;
using JnP_Library_Management_System.LoginHandler.Controller;
using JnP_Library_Management_System.LoginHandler.Model;
using JnP_Library_Management_System.LoginHandler.UserAccountControl.UI;
using JnP_Library_Management_System.MembersManagement.Controller;
using JnP_Library_Management_System.MembersManagement.UI;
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

namespace JnP_Library_Management_System.BooksManagement
{
    public partial class HomeDashboardForm : DevExpress.XtraEditors.XtraForm
    {
        public UserAccountDetailDbContext dbContext;
        public checkLoginAndOutUserDetails LoginAndOutCtrl { get; set; }
        public UserAccountDetail UsersData { get; set; }
        public HomeDashboardForm()
        {
            InitializeComponent();
            LoginAndOutCtrl = new checkLoginAndOutUserDetails(dbContext);
        }
        bool sideBarExpand = true;
        private void HomeForm_Load(object sender, EventArgs e)
        {
            btnUserAccountControl.Visible = false;
            checkRole();
            showWelcomeMessage();
            switchTheme();
            checkforLateReturnBookMembersAutomatically();
        }

        private void btnUserAccCtrl_Click(object sender, EventArgs e)
        {
            ShowAdminVerification(this);
        }

        private void toggleThemeSwitch_Toggled(object sender, EventArgs e)
        {
            toggleSwitch();
        }

        private void toggleSwitch()
        {
            if (toggleThemeSwitch.IsOn)
            {
                // Dark theme
                UserLookAndFeel.Default.SetSkinStyle("Office 2019 Black");
                Properties.Settings.Default.UserTheme = "Office 2019 Black";
                Root.BackgroundImage = Properties.Resources.dark_theme_background;
                Root.BackgroundImageLayout = ImageLayout.Stretch;
                lblWelcomeUserTitle.ForeColor = Color.White;
                lblHomeTitle.ForeColor = Color.White;

            }
            else
            {
                // Light theme
                UserLookAndFeel.Default.SetSkinStyle("The Bezier");
                Properties.Settings.Default.UserTheme = "The Bezier";
                Root.BackgroundImage = Properties.Resources.white_theme_background;
                Root.BackgroundImageLayout = ImageLayout.Stretch;
                lblWelcomeUserTitle.ForeColor = Color.Black;
                lblHomeTitle.ForeColor = Color.Gray;
            }
            Properties.Settings.Default.Save();
        }

        private void switchTheme()
        {
            // Sync toggle with current theme
            string savedTheme = Properties.Settings.Default.UserTheme;
            toggleThemeSwitch.IsOn = savedTheme == "Office 2019 Black";

            toggleThemeSwitch.Toggled += toggleThemeSwitch_Toggled;
        }

        private void checkRole()
        {
            if (LoggedInAndOutUser.Role?.Equals("Admin", StringComparison.OrdinalIgnoreCase) == true)
            {
                btnUserAccountControl.Visible = true;
            }
        }

        private void btnLogOutt_Click(object sender, EventArgs e)
        {
            LoginAndOutCtrl.handleLogout();
        }

        private void ShowAdminVerification(HomeDashboardForm homeForm)
        {
            AdminVerificationForm adminVerificationForm = new AdminVerificationForm();

            if (adminVerificationForm.ShowDialog() == DialogResult.OK && adminVerificationForm.IsVerified)
            {
                UserControlForm controlForm = new UserControlForm();
                controlForm.Show();
            }
        }

        private void menuTransition_Tick(object sender, EventArgs e)
        {
            if (sideBarExpand)
            {
                homeSidebar.Height -= 10;
                if (homeSidebar.Height <= 0)
                {
                    sideBarExpand = false;
                    sideBarTransition.Stop();
                }
            }
            else
            {
                homeSidebar.Height += 10;
                if (homeSidebar.Height >= 140)
                {
                    sideBarExpand = true;
                    sideBarTransition.Stop();
                }
            }
        }

        private void showWelcomeMessage()
        {
            int currentHour = DateTime.Now.Hour;

            string greeting;

            if (currentHour >= 5 && currentHour < 12)
            {
                greeting = "Good Morning";
            }
            else if (currentHour >= 12 && currentHour < 17)
            {
                greeting = "Good Afternoon";
            }
            else
            {
                greeting = "Good Evening";
            }

            lblWelcomeUserTitle.Text = $"{greeting}, {LoggedInAndOutUser.UserName} !";
        }



        // check Members Late Return
        private void checkforLateReturnBookMembersAutomatically()
        {
            try
            {
                var finesController = new FinesManagementController(null);
                // run automatically on startup
                finesController.CheckAndApplyLateReturn();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Error running overdue check: {ex.Message}", "Run System Check", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBurgerIcon_Click(object sender, EventArgs e)
        {
            sideBarTransition.Start();
        }

        private void btnShowDashboard_Click(object sender, EventArgs e)
        {
            HomeDashboardController.OpenForm<ChartDashboard>();
        }

        private void itemBooksManagement_ItemClick(object sender, DevExpress.XtraEditors.TileItemEventArgs e)
        {
            BooksManagementController.OpenForm<BookManagementForm>();
        }

        private void itemMembers_ItemClick(object sender, DevExpress.XtraEditors.TileItemEventArgs e)
        {
            MemberManagementController.OpenForm<MemberManagementForm>();
        }

        private void itemIssueBooks_ItemClick(object sender, DevExpress.XtraEditors.TileItemEventArgs e)
        {
            IssuesManagementController.OpenForm<IssuesManagementForm>();
        }

        private void itemReturnBooks_ItemClick(object sender, DevExpress.XtraEditors.TileItemEventArgs e)
        {
            BookReturnManagementController.OpenForm<BookReturnManagementForm>();
        }

        private void itemFines_ItemClick(object sender, DevExpress.XtraEditors.TileItemEventArgs e)
        {
            FinesManagementController.OpenForm<FinesManagementForm>();
        }

        private void itemPayFines_ItemClick(object sender, DevExpress.XtraEditors.TileItemEventArgs e)
        {
            FinesManagementController.OpenForm<AddPaymentForm>();

        }
    }
}
