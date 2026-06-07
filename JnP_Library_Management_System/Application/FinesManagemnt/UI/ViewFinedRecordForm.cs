using JnP_Library_Management_System.BooksManagement.Model;
using JnP_Library_Management_System.FinesManagemnt.Controller;
using JnP_Library_Management_System.FinesManagemnt.Entities;
using JnP_Library_Management_System.IssuesManagement.Controller;
using JnP_Library_Management_System.IssuesManagement.Entities;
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

namespace JnP_Library_Management_System.FinesManagemnt.UI
{
    public partial class ViewFinedRecordForm : DevExpress.XtraEditors.XtraForm
    {
        private FinesManagementController p_fineManagementController { set; get; }

        public ViewFinedRecordForm()
        {
            InitializeComponent();
        }

        public ViewFinedRecordForm(Fine _FineToView, FinesManagementController _FinesManagement)
        {
            InitializeComponent();
            this.p_fineManagementController = _FinesManagement;
            p_fineManagementController._fineData = _FineToView;
            bsFine.DataSource = _FineToView;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
