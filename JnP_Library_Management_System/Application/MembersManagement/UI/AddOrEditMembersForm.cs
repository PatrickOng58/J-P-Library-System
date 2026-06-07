using DevExpress.XtraSplashScreen;
using JnP_Library_Management_System.BooksManagement.Controller;
using JnP_Library_Management_System.BooksManagement.Model;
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

namespace JnP_Library_Management_System.MembersManagement.UI
{
    public partial class AddOrEditMembersForm : DevExpress.XtraEditors.XtraForm
    {
        private enum ActionMode { Add, Edit, View }
        private ActionMode currentAction = ActionMode.Add;

        private MemberManagementController memberManagementController { set; get; }
        public Members p_MembersData { get; set; }
        public SplashScreenManager SplashLoading;

        public bool NewMembersAdded { get; private set; } = false;


        public AddOrEditMembersForm()
        {
            InitializeComponent();
            Initialize();
            this.memberManagementController=memberManagementController;
            currentAction = ActionMode.Add;
        }

        public AddOrEditMembersForm(MembersCreateEntities _MembersContext, Members _MemberToEdit, MemberManagementController _MemberManagement)
        {
            InitializeComponent();
            this.memberManagementController = _MemberManagement;
            memberManagementController._memberData = _MemberToEdit;
            bsMembers.DataSource = _MemberToEdit;
            btnRegister.Text = "Modify";
            currentAction = ActionMode.Edit;

        }

        public AddOrEditMembersForm(Members _MemberToEdit, MemberManagementController _MemberManagement)
        {
            InitializeComponent();
            this.memberManagementController = _MemberManagement;
            memberManagementController._memberData = _MemberToEdit;
            bsMembers.DataSource = _MemberToEdit;
            btnRegister.Text = "View";
            currentAction = ActionMode.View;

        }

        private void Initialize()
        {
            MembersCreateEntities memberDbContext = new MembersCreateEntities();
            SplashLoading = new SplashScreenManager(this, typeof(WaitForm3), true, true);
            memberManagementController = new MemberManagementController(memberDbContext, SplashLoading);
            bsMembers.DataSource = memberManagementController._memberData;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            bsMembers.EndEdit();
            if (currentAction == ActionMode.Add)
            {
                memberManagementController.AddOrEditNewMembers();
                NewMembersAdded = true;
            }
            else if (currentAction == ActionMode.Edit)
            {
                memberManagementController.AddOrEditNewMembers();
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AddOrEditMembersForm_Load(object sender, EventArgs e)
        {
            controlUI();
            LoadComboBoxValue();
        }

        private void LoadComboBoxValue()
        {
            cmbGender.Properties.Items.AddRange(new String[]
            {
                "Male",
                "Female"
            });
        }

        private void controlUI()
        {
            if (currentAction == ActionMode.Add)
            {
                txtMemberCode.Text = memberManagementController.GenerateNewMemberCode();
            }
            else if (currentAction == ActionMode.View)
            {
                txtMemberCode.ReadOnly = true;
                txtMemberFullName.ReadOnly = true;
                txtICNo.ReadOnly = true;
                cmbGender.ReadOnly = true;
                dateDateOfBirth.ReadOnly = true;
                txtEmail.ReadOnly = true;
                txtPhoneNo.ReadOnly = true;
                memoAddress.ReadOnly = true;
                dateJoinDate.ReadOnly = true;
            }
        }
        private void AddOrEditMembersForm_FormClosed(object sender, FormClosedEventArgs e)
        {
        }
    }

}
