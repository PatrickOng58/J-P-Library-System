using DevExpress.CodeParser;
using DevExpress.XtraCharts.Native;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraSplashScreen;
using JnP_Library_Management_System.General.SMTP.Controller;
using JnP_Library_Management_System.IssuesManagement.Entities;
using JnP_Library_Management_System.IssuesManagement.UI;
using JnP_Library_Management_System.MembersManagement.Model;
using JnP_Library_Management_System.MembersManagement.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JnP_Library_Management_System.MembersManagement.Controller
{
    public class MemberManagementController
    {
        private enum ActionMode { Add, Edit, View};
        private ActionMode currentAction;

        public SmtpMailController mailingController { get; set; }
        public MembersCreateEntities MemberCreateEntities { get; set; }
        public Model.Members _memberData { get; set; }

        private GridControl gcMembers;
        private SplashScreenManager splashManager;
        public DialogResult DialogResult { get; set; }

        //int currentYear = DateTime.Now.Year;

        DateTime currentDateTime = DateTime.Now;

        //int startingYear = 1900;

        public MemberManagementController(MembersCreateEntities MemberDbContext, SplashScreenManager splashManager)
        {
            this.MemberCreateEntities=MemberDbContext;
            _memberData = new Model.Members();
            this.splashManager = splashManager;
            mailingController = new SmtpMailController();
            MemberCreateEntities = new MembersCreateEntities();
        }
        public MemberManagementController(GridControl gcMembers)
        {
            this.gcMembers = gcMembers;
            MemberCreateEntities = new MembersCreateEntities();
        }

        public List<Model.Members> MembersFormLoad(string keyword = "")
        {

            var query = MemberCreateEntities._MemberData.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(p => p.FullName.Contains(keyword));
            }
            return query.ToList();

        }

        public void LoadMembers()
        {
            gcMembers.DataSource = MembersFormLoad();
        }

        public string GenerateNewMemberCode()
        {

            // Get latest code
            var lastMember = MemberCreateEntities._MemberData
                               .OrderByDescending(m => m.MemberCode)
                               .FirstOrDefault();

            string newCode = "JNP0001"; // default

            if (lastMember != null && !string.IsNullOrEmpty(lastMember.MemberCode))
            {
                string numericPart = lastMember.MemberCode.Substring(3);
                if (int.TryParse(numericPart, out int num))
                {
                    num++;
                    newCode = "JNP" + num.ToString("D4");
                }
            }

            return newCode;

        }

        public void AddOrEditNewMembers()
        {
            if (currentAction == ActionMode.Add)
            {
                splashManager.ShowWaitForm();
            }
            //if (string.IsNullOrWhiteSpace(_memberData.MemberCode))
            //{
            //    XtraMessageBox.Show("Please enter Member Code.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}

            if (string.IsNullOrWhiteSpace(_memberData.FullName))
            {
                splashManager.CloseWaitForm();
                DevExpress.XtraEditors.XtraMessageBox.Show("Please Enter Members's Full Name.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_memberData.ICNumber) || !IsValidICNumber(_memberData.ICNumber))
            {
                splashManager.CloseWaitForm();
                XtraMessageBox.Show("Please enter a valid Malaysian IC Number. (e.g., 990101-14-5678)", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_memberData.DateOfBirth == null || _memberData.DateOfBirth > DateTime.Now)
            {
                splashManager.CloseWaitForm();
                XtraMessageBox.Show("Please enter a valid Date of Birth (cannot be future date).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_memberData.Gender) || !(_memberData.Gender.Equals("Male", StringComparison.OrdinalIgnoreCase) || _memberData.Gender.Equals("Female", StringComparison.OrdinalIgnoreCase)))
            {
                splashManager.CloseWaitForm();
                XtraMessageBox.Show("Please enter Gender as 'Male' or 'Female'.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_memberData.Email) || !IsValidEmail(_memberData.Email))
            {
                splashManager.CloseWaitForm();
                XtraMessageBox.Show("Please enter a valid Email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_memberData.PhoneNo) || !IsValidPhone(_memberData.PhoneNo))
            {
                splashManager.CloseWaitForm();
                XtraMessageBox.Show("Please enter a valid Malaysian Phone Number. (e.g., 0123456789)", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_memberData.Address))
            {
                splashManager.CloseWaitForm();
                XtraMessageBox.Show("Please enter Address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_memberData.JoinDate == null || _memberData.JoinDate > DateTime.Now)
            {
                splashManager.CloseWaitForm();
                XtraMessageBox.Show("Please enter a valid Join Date (cannot be future date).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _memberData.CreatedAt = currentDateTime;
            string MemberCode = _memberData.MemberCode;
            string MemberFullName = _memberData.FullName;
            string MemberEmail = _memberData.Email;

            if (currentAction == ActionMode.Edit)
            {
                var existingFullName = MemberCreateEntities._MemberData.FirstOrDefault(b => b.FullName == MemberFullName && b.FullName != _memberData.FullName);
                if (existingFullName != null)
                {
                    splashManager.CloseWaitForm();
                    DevExpress.XtraEditors.XtraMessageBox.Show($"'{_memberData.FullName}' Member's Name Already Exists In The System.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                MemberCreateEntities.SaveChanges();
                DialogResult = DialogResult.OK;
            }
            else
            {
                var existingMemberFullName = MemberCreateEntities._MemberData.FirstOrDefault(b => b != null && b.FullName == MemberFullName);
                if (existingMemberFullName != null)
                {
                    splashManager.CloseWaitForm();
                    DevExpress.XtraEditors.XtraMessageBox.Show($"'{_memberData.FullName}' Member's Name Already Exists In The System.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                MemberCreateEntities._MemberData.Add(_memberData);
                MemberCreateEntities.SaveChanges();
                //it will send an welcome email to new member for the first time only!!!
                mailingController.SendWelcomeEmail_OAuth(MemberEmail, MemberFullName, MemberCode);
                splashManager.CloseWaitForm();
                DialogResult = DialogResult.OK;
            }

            //if (currentAction == ActionMode.Edit)
            //{
            //    var existingISBNCode = context._MemberData.FirstOrDefault(b => b.MemberCode == MemberCode &&b.MemberCode != _memberData.MemberCode);
            //    if (existingISBNCode != null)
            //    {
            //        DevExpress.XtraEditors.XtraMessageBox.Show($"'{_memberData.MemberCode}' Member Code Already Exists In The System.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }
            //    MemberDbContext.SaveChanges();
            //    DialogResult = DialogResult.OK;
            //    LoadMembers();
            //}
            //else
            //{
            //    var existingMemberCode = context._MemberData.FirstOrDefault(b => b.MemberCode == MemberCode);
            //    if (existingMemberCode != null)
            //    {
            //        DevExpress.XtraEditors.XtraMessageBox.Show($"'{_memberData.MemberCode}' Member Code Already Exists In The System.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }
            //    context._MemberData.Add(_memberData);
            //    context.SaveChanges();
            //    DialogResult = DialogResult.OK;
            //}


            DevExpress.XtraEditors.XtraMessageBox.Show($"Member '{_memberData.FullName}' successfully added to the library!", "Registered Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Form AddOrEditMembersForm = Application.OpenForms["AddOrEditMembersForm"];
            AddOrEditMembersForm?.Close();
            //// Close the Registration Form
            //Form UserRegistrationForm = Application.OpenForms["UserRegistration"];
            //if (UserRegistrationForm != null)
            //{
            //    UserRegistrationForm.Close();
            //}

        }

        private bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        private bool IsValidPhone(string phone)
        {
            return Regex.IsMatch(phone, @"^01\d{7,9}$");
        }

        public bool IsValidICNumber(string ic)
        {
            // IC pattern check
            var regex = new Regex(@"^\d{6}-\d{2}-\d{4}$");
            if (!regex.IsMatch(ic))
                return false;

            // Extract date part (YYMMDD)
            string datePart = ic.Substring(0, 6);
            string year = datePart.Substring(0, 2);
            string month = datePart.Substring(2, 2);
            string day = datePart.Substring(4, 2);

            //Find full year
            int yy = int.Parse(year);
            int fullYear = yy >= 0 && yy <= DateTime.Now.Year % 100 ? 2000 + yy : 1900 + yy;

            // Validate date
            if (!DateTime.TryParse($"{fullYear}-{month}-{day}", out _))
                return false;

            return true;
        }

        //get book from grid controll
        public Members GetMembers()
        {
            var gridView = gcMembers.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            if (gridView != null && gridView.GetSelectedRows().Length > 0)
            {
                int rowHandle = gridView.GetSelectedRows()[0];
                return gridView.GetRow(rowHandle) as Members;
            }
            return null;
        }

        public void OpenEditForm(GridControl gcMembers)
        {
            var gridView = gcMembers.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            if (gridView == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select a Member to update.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int selectedRow = gridView.GetSelectedRows()[0];
            Members selectedMember = gridView.GetRow(selectedRow) as Members;


            var bookToEdit = MemberCreateEntities._MemberData.FirstOrDefault(u => u.MemberID == selectedMember.MemberID);

            if (bookToEdit == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Member not found in database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //Set before passing this controller to form
            this.MemberCreateEntities = MemberCreateEntities;
            this._memberData = bookToEdit;

            //Open your edit form and pass context + user data
            using (var editForm = new AddOrEditMembersForm(MemberCreateEntities, bookToEdit, this))
            {
                currentAction = ActionMode.Edit;
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Show Edit Form", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }

        public void OpenViewDetailForm(GridControl gcMember)
        {
            var gridView = gcMember.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            if (gridView == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select a Member to View.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int selectedRow = gridView.GetSelectedRows()[0];
            Members selectedMember = gridView.GetRow(selectedRow) as Members;


            var MemberToView = MemberCreateEntities._MemberData.FirstOrDefault(u => u.MemberCode == selectedMember.MemberCode);

            if (MemberToView == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Member not found in database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this.MemberCreateEntities = MemberCreateEntities;
            this._memberData = MemberToView;

            using (var viewForm = new AddOrEditMembersForm(MemberToView, this))
            {
                currentAction = ActionMode.View;
                if (viewForm.ShowDialog() == DialogResult.OK)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Show View Form", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }

        //Delete Members
        public void DeleteMembers()
        {
            var selectedMember = GetMembers();
            if (selectedMember == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select a Member to delete.");
                return;
            }



            var toDeleteMember = MemberCreateEntities._MemberData.FirstOrDefault(p => p.MemberID == selectedMember.MemberID);

            if (toDeleteMember != null)
            {
                var confirm = DevExpress.XtraEditors.XtraMessageBox.Show($"Are you sure you want to delete '{toDeleteMember.FullName}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    MemberCreateEntities._MemberData.Remove(toDeleteMember);
                    MemberCreateEntities.SaveChanges();
                    DevExpress.XtraEditors.XtraMessageBox.Show($"Member '{toDeleteMember.FullName}' has deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMembers();
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Member '{toDeleteMember.FullName}' not found in database.");
            }

        }

        public void Dispose()
        {
            MemberCreateEntities?.Dispose();
        }

        public static void OpenForm<T>() where T : DevExpress.XtraEditors.XtraForm, new()
        {
            // Check form is already open or nott
            Form existingForm = Application.OpenForms.OfType<T>().FirstOrDefault();

            if (existingForm != null)
            {
                // If form exists, bring it to the front
                existingForm.BringToFront();
                existingForm.WindowState = FormWindowState.Normal;
                existingForm.Activate();
            }
            else
            {
                // if not opened create and show new one
                T newForm = new T();
                newForm.Show();
            }
        }
    }
}
