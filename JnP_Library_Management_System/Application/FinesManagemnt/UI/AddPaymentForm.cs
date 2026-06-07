using JnP_Library_Management_System.BooksManagement.Model;
using JnP_Library_Management_System.FinesManagemnt.Controller;
using JnP_Library_Management_System.FinesManagemnt.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JnP_Library_Management_System.FinesManagemnt.UI
{
    public partial class AddPaymentForm : DevExpress.XtraEditors.XtraForm
    {
        private readonly FinesManagementCreateEntities _finesContext;

        private string _selectedMemberCode;

        private FinesManagementController p_FinesManagementcontroller;
        public AddPaymentForm()
        {
            _finesContext = new FinesManagementCreateEntities();
            p_FinesManagementcontroller = new FinesManagementController(null);
            InitializeComponent();
        }
        private void AddPaymentForm_Load(object sender, EventArgs e)
        {
            LoadMemberCode();
        }

        private void cmbMemberCode_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            _selectedMemberCode = cmbMemberCode.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(_selectedMemberCode))
            {
                var totalAmount = p_FinesManagementcontroller.CalculateTotalFine(_selectedMemberCode);
                txtTotalFinesAmount.Text = totalAmount.ToString("0.00");

            }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            p_FinesManagementcontroller.Pay(_selectedMemberCode, this);
        }





        public void LoadMemberCode()
        {
            try
            {
                var memberList = _finesContext.Fines.Where(f => f.IsPaid == "F").Select(f => f.MemberCode).Distinct().ToList();

                cmbMemberCode.Properties.Items.Clear();
                cmbMemberCode.Properties.Items.AddRange(memberList);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Failed to load Member Code \n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AddPaymentForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            p_FinesManagementcontroller.Dispose();
        }
    }
}
