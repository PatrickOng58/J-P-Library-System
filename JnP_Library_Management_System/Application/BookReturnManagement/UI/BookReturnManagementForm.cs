using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using JnP_Library_Management_System.BookReturnManagement.Controller;


namespace JnP_Library_Management_System.BookReturnManagement.UI
{
    public partial class BookReturnManagementForm : DevExpress.XtraEditors.XtraForm
    {
        public BookReturnManagementController p_bookReturnManagementController { get; set; }
        public BookReturnManagementForm()
        {
            InitializeComponent();
            p_bookReturnManagementController = new BookReturnManagementController(gcBookReturn, gvBorrowers);
        }

        private void ReturnManagementFormcs_Load(object sender, EventArgs e)
        {
            p_bookReturnManagementController.LoadBorrowers();
        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            p_bookReturnManagementController.ReturnBooks();
        }

        private void BookReturnManagementForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            p_bookReturnManagementController?.Dispose();
        }
    }
}
