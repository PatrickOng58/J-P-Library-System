using C__Testing.Stock_Main.UI;
using JnP_Library_Management_System.BooksManagement.Controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JnP_Library_Management_System.BooksManagement.UI
{
    public partial class BookManagementForm : DevExpress.XtraEditors.XtraForm
    {
        private BooksManagementController p_BooksManagementCtrl;
        public BookManagementForm()
        {
            InitializeComponent();
            p_BooksManagementCtrl = new BooksManagementController(gcBooks);
        }

        private void btnAddNewBook_Click(object sender, EventArgs e)
        {
            using (AddOrEditBooksForm booksManagement = new AddOrEditBooksForm())
            {
                var result = booksManagement.ShowDialog();
                //BooksManagementController.OpenForm<AddOrEditBooksForm>();
                if (booksManagement.NewBookAdded)
                {
                    p_BooksManagementCtrl.LoadBooks();
                }
            }

        }

        private void BookManagementForm_Load(object sender, EventArgs e)
        {
            bsBooks.DataSource = p_BooksManagementCtrl.BooksFormLoad();
            bsBooks.EndEdit();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            p_BooksManagementCtrl.LoadBooks();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (var verifyForm = new AdminVerificationForm())
            {
                var result = verifyForm.ShowDialog();

                if (result == DialogResult.OK && verifyForm.IsVerified)
                {
                    p_BooksManagementCtrl.DeleteBooks();
                }
                else
                {
                    return;
                }
            }
        }

        private void btnModifyBooks_Click(object sender, EventArgs e)
        {
            p_BooksManagementCtrl.OpenEditForm(gcBooks);
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            p_BooksManagementCtrl.OpenViewDetailForm(gcBooks);
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            p_BooksManagementCtrl.showMonthlyReport();
        }

        private void BookManagementForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            p_BooksManagementCtrl.Dispose();
        }
    }
}
