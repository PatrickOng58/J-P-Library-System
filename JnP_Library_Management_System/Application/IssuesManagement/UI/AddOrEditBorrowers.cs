using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using JnP_Library_Management_System.BooksManagement.Model;
using JnP_Library_Management_System.IssuesManagement.Controller;
using JnP_Library_Management_System.IssuesManagement.Entities;
using JnP_Library_Management_System.LoginHandler.SplashScreen.Loading;
using JnP_Library_Management_System.MembersManagement.Controller;
using JnP_Library_Management_System.MembersManagement.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DevExpress.CodeParser.CodeStyle.Formatting.Rules.LineBreaks;

namespace JnP_Library_Management_System.IssuesManagement.UI
{

    public partial class AddOrEditBorrowers : DevExpress.XtraEditors.XtraForm
    {
        public bool NewBorrowersAdded { get; private set; } = false;
        private enum ActionMode { Add, Edit, View}
        private ActionMode currentAction = ActionMode.Add;
        private IssuesManagementController p_issuesManagementController { set; get; }
        public Borrower p_BorrowersData { get; set; }

        public AddOrEditBorrowers()
        {
            InitializeComponent();
            Initialize();
            this.p_issuesManagementController=p_issuesManagementController;
            currentAction = ActionMode.Add;
        }

        public AddOrEditBorrowers(IssuesManagementCreateEntities _BorrowersContext, Borrower _BorrowerToEdit, IssuesManagementController _IssueManagement)
        {
            InitializeComponent();
            this.p_issuesManagementController = _IssueManagement;

            p_issuesManagementController.p_bookDetailEntities = new BooksDetailsEntities();
            p_issuesManagementController.p_MembersEntities = new MembersCreateEntities();

            p_issuesManagementController._borrowerData = _BorrowerToEdit;
            bsBorrowers.DataSource = _BorrowerToEdit;
            currentAction = ActionMode.Edit;
        }

        public AddOrEditBorrowers(Borrower _BorrowerToView, IssuesManagementController _IssueManagement)
        {
            InitializeComponent();
            this.p_issuesManagementController = _IssueManagement;

            p_issuesManagementController.p_bookDetailEntities = new BooksDetailsEntities();
            p_issuesManagementController.p_MembersEntities = new MembersCreateEntities();

            p_issuesManagementController._borrowerData = _BorrowerToView;
            bsBorrowers.DataSource = _BorrowerToView;

            currentAction = ActionMode.View;
        }


        private void Initialize()
        {
            IssuesManagementCreateEntities borrowersDbContext = new IssuesManagementCreateEntities();
            //SplashLoading = new SplashScreenManager(this, typeof(WaitForm3), true, true);
            p_issuesManagementController = new IssuesManagementController(borrowersDbContext);
            bsBorrowers.DataSource = p_issuesManagementController._borrowerData;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            bsBorrowers.EndEdit();
            if (currentAction == ActionMode.Add)
            {
                p_issuesManagementController.AddOrEditBorrowers();
                NewBorrowersAdded = true;
            }
            else if (currentAction == ActionMode.Edit)
            {
                p_issuesManagementController.AddOrEditBorrowers();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AddOrEditBorrowers_Load(object sender, EventArgs e)
        {
            manageControlUI();
            LoadMemberCodes();
            LoadBookISBN();
            setStatus();
        }

        private void dateIssueDate_EditValueChanged(object sender, EventArgs e)
        {
            CalculateDaysBorrowed();
        }

        private void dateDueDate_EditValueChanged(object sender, EventArgs e)
        {
            CalculateDaysBorrowed();
        }


        //my function
        private void CalculateDaysBorrowed()
        {
            if (dateIssueDate.EditValue == null || dateDueDate.EditValue == null)
                return;

            DateTime issueDate = Convert.ToDateTime(dateIssueDate.EditValue);
            DateTime dueDate = Convert.ToDateTime(dateDueDate.EditValue);

            // Skip calculation if default (1/1/0001)
            if (issueDate == DateTime.MinValue || dueDate == DateTime.MinValue)
                return;

            //Prevent -1 days
            if (dueDate < issueDate)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select the correct Due Date", "Date Error");
                return;
            }
            int days = (dueDate - issueDate).Days;

            txtEstimatedDaysBorrowed.EditValue = days;
            bsBorrowers.Current.GetType().GetProperty("EstimatedDaysBorrowed")?.SetValue(bsBorrowers.Current, days);
        }

        private void LoadMemberCodes()
        {
            try
            {
                using (var memberContext = new MembersCreateEntities())
                {
                    var memberCodes = memberContext._MemberData
                        .Select(m => m.MemberCode)
                        .ToList();

                    cmbMemberCode.Properties.Items.Clear();
                    cmbMemberCode.Properties.Items.AddRange(memberCodes);
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Failed to load Member Codes\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBookISBN()
        {
            try
            {
                using (var bookContext = new BooksDetailsEntities())
                {
                    var isbnList = bookContext._Books.Select(b => b.ISBN).ToList();

                    cmbISBN.Properties.Items.Clear();
                    cmbISBN.Properties.Items.AddRange(isbnList);
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Failed to load Book ISBNs\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void setStatus()
        {
            if(currentAction == ActionMode.Add)
            {
                txtStatus.Text = "Issued";
            }
        }

        private void manageControlUI()
        {
            if (currentAction == ActionMode.Edit)
            {
                btnRegister.Text = "Modify";
                lblAddOrEditBorrowerTitle.Text = "Modify Borrowers Details";
                txtStatus.ReadOnly = false;
                lblReturnedDate.Visible = true;
                dateReturnedDate.Visible = true;

                lblIssueID.Visible = true;
                txtIssueID.Visible = true;
            }
            else if (currentAction == ActionMode.Add)
            {
                lblAddOrEditBorrowerTitle.Text = "Add New Borrowers Details";
                lblReturnedDate.Visible = false;
                dateReturnedDate.Visible = false;

                lblIssueID.Visible = false;
                txtIssueID.Visible = false;
            }
            else if (currentAction == ActionMode.View)
            {
                lblAddOrEditBorrowerTitle.Text = "View Borrowers Details";
                txtIssueID.ReadOnly = true;
                cmbMemberCode.ReadOnly = true;
                cmbISBN.ReadOnly = true;
                dateIssueDate.ReadOnly = true;
                dateDueDate.ReadOnly = true;
                txtActualDaysBorrowed.ReadOnly = true;
                txtEstimatedDaysBorrowed.ReadOnly = true;
                memoRemark.ReadOnly = true;
                txtStatus.ReadOnly = true;
                dateReturnedDate.ReadOnly = true;
                btnRegister.Visible = false;
            }
        }

        private void AddOrEditBorrowers_FormClosed(object sender, FormClosedEventArgs e)
        {
        }
    }
}
