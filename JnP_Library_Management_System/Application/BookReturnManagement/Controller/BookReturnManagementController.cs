using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using JnP_Library_Management_System.BookReturnManagement.UI;
using JnP_Library_Management_System.BooksManagement.Model;
using JnP_Library_Management_System.FinesManagemnt.Controller;
using JnP_Library_Management_System.IssuesManagement.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JnP_Library_Management_System.BookReturnManagement.Controller
{
    public class BookReturnManagementController
    {
        public GridControl gcBookRetun;

        public GridView gvBorrowers;
        public FinesManagementController p_finesManagement { get; set; }

        public IssuesManagementCreateEntities p_BorrowersCreateEntities { get; set; }
        public BooksDetailsEntities p_BookCreateEntities { get; set; }

        public BookReturnManagementController(GridControl gcBookReturn, GridView gvBorrowers)
        {
            this.gcBookRetun = gcBookReturn;
            this.gvBorrowers = gvBorrowers;
            p_BookCreateEntities = new BooksDetailsEntities();
            p_BorrowersCreateEntities = new IssuesManagementCreateEntities();
        }

        public List<Borrower> BookReturnManagementFormLoad(string keyword = "")
        {

            var query = p_BorrowersCreateEntities._Borrowers.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(p => p.Status.Contains(keyword));
            }
            return query.ToList();

        }

        public void LoadBorrowers()
        {
            gcBookRetun.DataSource = BookReturnManagementFormLoad();
        }

        public void ReturnBooks()
        {
            var gridViewBorrowerRecord = gvBorrowers;
            if (gridViewBorrowerRecord == null || gridViewBorrowerRecord.SelectedRowsCount == 0)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select a record to return book.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get the IssuesID
            int selectedRowHandle = gridViewBorrowerRecord.GetSelectedRows()[0];
            var issuesID = Convert.ToInt32(gridViewBorrowerRecord.GetRowCellValue(selectedRowHandle, "IssueID"));


            // Fetch the borrower record
            var borrowerRecord = p_BorrowersCreateEntities._Borrowers.FirstOrDefault(b => b.IssueID == issuesID);

            if (borrowerRecord == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Unable to find '{borrowerRecord.IssueID}' record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Check if already returned
            if (borrowerRecord.Status == "Returned")
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"'{borrowerRecord.MemberCode}' has returned the book to library.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (borrowerRecord.Status == "Missing" || borrowerRecord.Status == "Damaged" || borrowerRecord.Status == "Sold")
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"'{borrowerRecord.MemberCode}' member has been blocked.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = DevExpress.XtraEditors.XtraMessageBox.Show("Does the borrower return the book in good condition?", "Book Return Condition", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                borrowerRecord.Status = "Returned";
                borrowerRecord.ReturnDate = DateTime.Now;

                //count actual borrowed days
                int actualBorrowDays = 0;
                if (borrowerRecord.ReturnDate != null)
                {
                    actualBorrowDays = (borrowerRecord.ReturnDate.Value - borrowerRecord.IssueDate).Days;
                }
                borrowerRecord.ActualDaysBorrowed = actualBorrowDays;


                var book = p_BookCreateEntities._Books.FirstOrDefault(b => b.ISBN == borrowerRecord.ISBN);
                if (book != null)
                {
                    book.AvailableCopies += 1;
                    p_BookCreateEntities.SaveChanges();
                }

                //// calculate fine if return book late!!!!!
                //if (borrowerRecord.DueDate < DateTime.Now)
                //{
                //    var overdueDays = (DateTime.Now - borrowerRecord.DueDate.Value).Days;
                //    borrowerRecord.FineAmount = overdueDays * 2.00m; // Example RM1 per day
                //}
                DevExpress.XtraEditors.XtraMessageBox.Show($"Book successfully returned from '{borrowerRecord.MemberCode}'.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (result == DialogResult.No)
            {
                DialogResult fineTypeResult = DevExpress.XtraEditors.XtraMessageBox.Show("Is the book missing?\n\nClick 'Yes' for Missing, 'No' for Damaged.", "Select Fine Type", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (fineTypeResult == DialogResult.Yes || fineTypeResult == DialogResult.No)
                {
                    string fineType = fineTypeResult == DialogResult.Yes ? "Missing" : "Damaged";

                    var finesController = new FinesManagementController(null);
                    finesController.ApplyMissingOrDamagedFine(borrowerRecord.IssueID, fineType);
                    p_BorrowersCreateEntities = new IssuesManagementCreateEntities();
                    DevExpress.XtraEditors.XtraMessageBox.Show($"Fine applied for {fineType} book.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            p_BorrowersCreateEntities.SaveChanges();
            LoadBorrowers();
        }

        public void Dispose()
        {
            p_BookCreateEntities?.Dispose();
            p_BorrowersCreateEntities?.Dispose();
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
