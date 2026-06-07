using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using JnP_Library_Management_System.LoginHandler.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JnP_Library_Management_System.LoginHandler.Register
{
    public class UserAccCtrlController
    {
        public UserAccountDetailDbContext dbContext { get; set; }
        public UserAccountDetail userRegistrationData { get; set; }

        private GridControl gcUserAccount;
        public DbSet<UserAccountDetail> UserAcc { get; set; }
        public DialogResult DialogResult { get; set; }

        public UserAccCtrlController(GridControl gcUserAccount)
        {
            this.gcUserAccount = gcUserAccount;
        }
        //public UserAccCtrlController(MyDbContext dbContext, UserAccountDetail userCtrlData)
        //{
        //    this.dbContext=dbContext;
        //    userRegistrationData = new UserAccountDetail();
        //    userRegistrationData = userCtrlData;
        //}

        //public UserAccCtrlController()
        //{
        //    this.dbContext=dbContext;
        //    userRegistrationData = new UserAccountDetail();
        //}

        public UserAccCtrlController(UserAccountDetailDbContext dbContext)
        {
            this.dbContext=dbContext;
            userRegistrationData = new UserAccountDetail();
        }

        public List<UserAccountDetail> UserAccountFormLoad(string keyword = "")
        {
            using (var context = new UserAccountDetailDbContext())
            {
                var query = context._UserAccountDetail.AsQueryable();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    query = query.Where(p => p.User_Name.Contains(keyword));
                }
                
                return query.ToList();
            }
        }
        public UserAccountDetail GetSelectedUser()
        {
            var gridView = gcUserAccount.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            if (gridView != null && gridView.GetSelectedRows().Length > 0)
            { 
                int rowHandle = gridView.GetSelectedRows()[0];
                return gridView.GetRow(rowHandle) as UserAccountDetail;
            }
            return null;

        }

        //register user
        public void formLoadCheckUsername(string typedUsername, PictureEdit picError, PictureEdit picValid)
        {
            using (var context = new UserAccountDetailDbContext())
            {
                var user = context._UserAccountDetail.FirstOrDefault(u => u.User_Name == typedUsername && u.User_ID != userRegistrationData.User_ID);
                if (user != null)
                {
                    picError.Visible = true;
                    picValid.Visible = false;
                    return;
                }
                else
                {
                    picValid.Visible = true;
                    return;
                }
            }
        }

        public void AddNewUserAccCtrl()
        {
            using (var context = new UserAccountDetailDbContext())
            {
                if (userRegistrationData == null || string.IsNullOrWhiteSpace(userRegistrationData.User_Name) || string.IsNullOrWhiteSpace(userRegistrationData.Password))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Please enter both username and password.", "Registraetion Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (userRegistrationData.Password != userRegistrationData.Confirm_Password)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Passwords do not match. Please retype.", "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(userRegistrationData.Role))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Please Select User Role !", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string username = userRegistrationData.User_Name;
                string password = userRegistrationData.Password;

                var user = context._UserAccountDetail.FirstOrDefault(u => u.User_Name == username);
                if (user != null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Username Exists! Try another Username.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }   
                context._UserAccountDetail.Add(userRegistrationData);
                context.SaveChanges();
            }

            DevExpress.XtraEditors.XtraMessageBox.Show($"New User Registered ! Please Login Again.", "Registered Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // Close the Registration Form
            Form UserRegistrationForm = Application.OpenForms["UserRegistration"];
            UserRegistrationForm?.Close();
        }

        //public void LoadUserGrid()
        //{
        //    gcUserAccount.DataSource = UserAccountFormLoad();
        //}

        public void OpenEditForm(GridControl gcUserAccount)
        {
            var gridView = gcUserAccount.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            if (gridView == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select an user to update.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int selectedRow = gridView.GetSelectedRows()[0];
            UserAccountDetail selectedUser = gridView.GetRow(selectedRow) as UserAccountDetail;

            using (var context = new UserAccountDetailDbContext())
            {
                var userToEdit = context._UserAccountDetail.FirstOrDefault(u => u.User_ID == selectedUser.User_ID);

                if (userToEdit == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("User not found in database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Set before passing this controller to form
                this.dbContext = context;
                this.userRegistrationData = userToEdit;

                // Open your edit form and pass context + user data
                using (var editForm = new UserRegistration(context, userToEdit, this))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show("Show Edit Form", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        public void checkUserInputUsername(PictureEdit picError, PictureEdit picValid)
        {
            using (var context = new UserAccountDetailDbContext())
            {
                string username = userRegistrationData.User_Name;
                var user = context._UserAccountDetail.FirstOrDefault(u => u.User_Name == username);
                if (user != null)
                {
                    picError.Visible = true;
                    picValid.Visible = false;
                }
                else
                {
                    picError.Visible = false;
                    picValid.Visible = true;
                }
            }
        }

        public void EditUserAccCtrl()
        {
            using (var context = new UserAccountDetailDbContext())
            {
                if (string.IsNullOrWhiteSpace(userRegistrationData.User_Name))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Username field require", "Username Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(userRegistrationData.Password))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Password field require", "Password Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (userRegistrationData.Password != userRegistrationData.Confirm_Password)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Passwords do not match. Please retype.", "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(userRegistrationData.Role) || userRegistrationData.Role == "--Select Role--")
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Please Select User Role !", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string username = userRegistrationData.User_Name;

                var user = context._UserAccountDetail.FirstOrDefault(u => u.User_Name == username && u.User_ID != userRegistrationData.User_ID);
                if (user != null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Username Exists! Try another Username.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                dbContext.SaveChanges();
                DialogResult = DialogResult.OK;
            }
            DevExpress.XtraEditors.XtraMessageBox.Show($"User Details has been updated! Please Login Again.", "Registered Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // Close the Registration Form
            Form UserRegistrationForm = Application.OpenForms["UserRegistration"];
            if (UserRegistrationForm != null)
            {
                UserRegistrationForm.Close();
            }
            RefreshUserAcc();
        }


        public void RefreshUserAcc()
        {
            using (var context = new UserAccountDetailDbContext())
            {
                gcUserAccount.DataSource = UserAccountFormLoad();
            }
        }

        public void DeleteUserAccCtrl()
        {
            var selectedUser = GetSelectedUser();
            if (selectedUser == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select an user to delete.");
                return;
            }

            using (var context = new UserAccountDetailDbContext())
            {

                var toDeleteUserAcc = context._UserAccountDetail.FirstOrDefault(p => p.User_ID == selectedUser.User_ID);

                if (toDeleteUserAcc != null)
                {
                    var confirm = DevExpress.XtraEditors.XtraMessageBox.Show($"Are you sure you want to delete '{toDeleteUserAcc.User_Name}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (confirm == DialogResult.Yes)
                    {
                        context._UserAccountDetail.Remove(toDeleteUserAcc);
                        context.SaveChanges();
                        DevExpress.XtraEditors.XtraMessageBox.Show("User account deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        RefreshUserAcc();
                    }
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("User not found in database.");
                }
            }
        }
    }
}