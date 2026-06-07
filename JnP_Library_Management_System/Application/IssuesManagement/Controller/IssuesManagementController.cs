using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using JnP_Library_Management_System.BooksManagement.Model;
using JnP_Library_Management_System.BooksManagement.UI;
using JnP_Library_Management_System.IssuesManagement.Entities;
using JnP_Library_Management_System.IssuesManagement.UI;
using JnP_Library_Management_System.MembersManagement.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JnP_Library_Management_System.IssuesManagement.Controller
{
    public class IssuesManagementController
    {
        private enum ActionMode { Add, Edit, View };
        private ActionMode currentAction;

        public BooksDetailsEntities p_bookDetailEntities { get; set; }
        public MembersCreateEntities p_MembersEntities { get; set; }
        public IssuesManagementCreateEntities p_BorrowersDbContext { get; set; }
        public Borrower _borrowerData { get; set; }

        private GridControl gcBorrowers;
        public DialogResult DialogResult { get; set; }

        int currentYear = DateTime.Now.Year;

        DateTime currentDateTime = DateTime.Now;

        int startingYear = 1900;

        public IssuesManagementController(IssuesManagementCreateEntities dbContext)
        {
            this.p_BorrowersDbContext=dbContext;
            _borrowerData = new Borrower();
            p_bookDetailEntities = new BooksDetailsEntities();
            p_MembersEntities = new MembersCreateEntities();
            p_BorrowersDbContext = new IssuesManagementCreateEntities();
        }
        public IssuesManagementController(GridControl gcBorrowers)
        {
            this.gcBorrowers = gcBorrowers;
            p_bookDetailEntities = new BooksDetailsEntities();
            p_MembersEntities = new MembersCreateEntities();
            p_BorrowersDbContext = new IssuesManagementCreateEntities();

        }

        public List<Borrower> IssuesManagementFormLoad(string keyword = "")
        {

            var query = p_BorrowersDbContext._Borrowers.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(p => p.ISBN.Contains(keyword));
            }
            return query.ToList();

        }

        public void LoadBorrowers()
        {
            gcBorrowers.DataSource = IssuesManagementFormLoad();
        }

        private bool P_ValidateMemberExists(string memberCode)
        {
            return p_MembersEntities._MemberData.Any(m => m.MemberCode == memberCode);
        }

        private bool P_ValidateISBNExists(string ISBN)
        {
            return p_bookDetailEntities._Books.Any(m => m.ISBN == ISBN);
        }

        public void AddOrEditBorrowers()
        {

            if (_borrowerData.IssueDate == default)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select an issue date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_borrowerData.MemberCode))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select a valid Member.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!P_ValidateMemberExists(_borrowerData.MemberCode))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Member '{_borrowerData.MemberCode}' does not exist in the system.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            // check user is blocked or not (blacklist)

            var member = p_MembersEntities._MemberData.FirstOrDefault(m => m.MemberCode == _borrowerData.MemberCode);
            if (member != null && member.Status == "NotActive")
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Member '{_borrowerData.MemberCode}' is currently Block Or Not Active. Issue Books are not allowed !", "Borrowing Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning
                );
                return;
            }


            if (string.IsNullOrWhiteSpace(_borrowerData.ISBN))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select a valid Book (ISBN).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!P_ValidateISBNExists(_borrowerData.ISBN))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Book with ISBN '{_borrowerData.ISBN}' does not exist in the system.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_borrowerData.IssueDate > DateTime.Now)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Issue date cannot be in the future.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_borrowerData.DueDate == default)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select a due date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_borrowerData.DueDate <= _borrowerData.IssueDate)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Due date must be later than issue date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_borrowerData.Status != "Returned" && _borrowerData.Status != "Issued" && _borrowerData.Status != "Late")
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please enter valid status. ( Returned / Issued / Late ) ", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_borrowerData.ReturnDate.HasValue && _borrowerData.ReturnDate < _borrowerData.IssueDate)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Return date cannot be before the issue date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_borrowerData.EstimatedDaysBorrowed <= 0)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please enter a valid number of borrowed days.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if the same memberCode borrowed the same book and havent returned
            bool alreadyBorrowed = p_BorrowersDbContext._Borrowers.Any(b =>
                b.MemberCode == _borrowerData.MemberCode &&
                b.ISBN == _borrowerData.ISBN &&
                (b.ReturnDate == null || b.Status != "Returned") &&
                (
                    currentAction != ActionMode.Edit || (currentAction == ActionMode.Edit && b.IssueID != _borrowerData.IssueID) // exclude itself in edit
                )
            );

            if (alreadyBorrowed)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("This book has already been borrowed by this member and not yet returned.",
                    "Duplicate Borrow Detected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            var selectedBook = p_bookDetailEntities._Books.FirstOrDefault(b => b.ISBN == _borrowerData.ISBN);
            if (selectedBook == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("The selected book could not be found.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            int outstandingCount;
            if (currentAction == ActionMode.Edit)
            {
                // exclude the current record was edited
                outstandingCount = p_BorrowersDbContext._Borrowers
                    .Count(b => b.ISBN == _borrowerData.ISBN
                             && (b.ReturnDate == null || b.Status != "Returned")
                             && b.IssueID != _borrowerData.IssueID);
            }
            else
            {
                outstandingCount = p_BorrowersDbContext._Borrowers
                    .Count(b => b.ISBN == _borrowerData.ISBN
                             && (b.ReturnDate == null || b.Status != "Returned"));
            }

            int availableCopies = selectedBook.TotalCopies - selectedBook.AvailableCopies;

            if (availableCopies <= 0)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    $"No available copies for ISBN '{_borrowerData.ISBN}'. All {selectedBook.TotalCopies} copies are currently borrowed.", "Borrow Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            var book = p_bookDetailEntities._Books.FirstOrDefault(b => b.ISBN == selectedBook.ISBN);
            if (book != null)
            {
                book.AvailableCopies -= 1;
                p_bookDetailEntities.SaveChanges();
            }


            _borrowerData.CreatedAt = currentDateTime;

            if (currentAction == ActionMode.Edit)
            {
                var existingBorrowersRecord = p_BorrowersDbContext._Borrowers.FirstOrDefault(b => b.IssueID == _borrowerData.IssueID);
                if (existingBorrowersRecord != null)
                {
                    p_BorrowersDbContext.Entry(existingBorrowersRecord).CurrentValues.SetValues(_borrowerData);
                }
            }
            else
            {
                p_BorrowersDbContext._Borrowers.Add(_borrowerData);
            }
            p_BorrowersDbContext.SaveChanges();


            DevExpress.XtraEditors.XtraMessageBox.Show($"Borrow record for Member '{_borrowerData.MemberCode}' and Book ISBN '{_borrowerData.ISBN}' saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }


        //get borrowers from grid controll
        public Borrower GetBorrowers()
        {
            var gridView = gcBorrowers.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            if (gridView != null && gridView.GetSelectedRows().Length > 0)
            {
                int rowHandle = gridView.GetSelectedRows()[0];
                return gridView.GetRow(rowHandle) as Borrower;
            }
            return null;
        }

        public void OpenEditForm(GridControl gcBorrowers)
        {
            var gridView = gcBorrowers.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            if (gridView == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select a Borrowers to update.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int selectedRow = gridView.GetSelectedRows()[0];
            Borrower selectedBorrower = gridView.GetRow(selectedRow) as Borrower;


            var borrowerToEdit = p_BorrowersDbContext._Borrowers.FirstOrDefault(u => u.IssueID == selectedBorrower.IssueID);

            if (borrowerToEdit == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Borrowers not found in database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Set before passing this controller to form
            this.p_BorrowersDbContext = p_BorrowersDbContext;
            this._borrowerData = borrowerToEdit;

            // Open your edit form and pass context + user data
            using (var editForm = new AddOrEditBorrowers(p_BorrowersDbContext, borrowerToEdit, this))
            {
                currentAction = ActionMode.Edit;
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Show Edit Form", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }

        public void OpenViewDetailForm(GridControl gcBorrowers)
        {
            var gridView = gcBorrowers.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            if (gridView == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select a Borrowers to View.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int selectedRow = gridView.GetSelectedRows()[0];
            Borrower selectedBorrower = gridView.GetRow(selectedRow) as Borrower;


            var borrowerToView = p_BorrowersDbContext._Borrowers.FirstOrDefault(u => u.IssueID == selectedBorrower.IssueID);

            if (borrowerToView == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Borrowers not found in database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this.p_BorrowersDbContext = p_BorrowersDbContext;
            this._borrowerData = borrowerToView;

            using (var viewForm = new AddOrEditBorrowers(borrowerToView, this))
            {
                currentAction = ActionMode.View;
                if (viewForm.ShowDialog() == DialogResult.OK)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Show View Form", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }

        //Delete Borrower
        public void DeleteBorrower()
        {
            var selectedBorrower = GetBorrowers();
            if (selectedBorrower == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select a Borrower to delete.");
                return;
            }


            var toDeleteBorrower = p_BorrowersDbContext._Borrowers.FirstOrDefault(p => p.IssueID == selectedBorrower.IssueID);

            if (toDeleteBorrower != null)
            {
                var confirm = DevExpress.XtraEditors.XtraMessageBox.Show($"Are you sure you want to delete '{toDeleteBorrower.MemberCode}' session record ?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    p_BorrowersDbContext._Borrowers.Remove(toDeleteBorrower);
                    p_BorrowersDbContext.SaveChanges();
                    DevExpress.XtraEditors.XtraMessageBox.Show("Borrower record deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBorrowers();
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Borrower not found in database.");
            }

        }

        public void Dispose()
        {
            p_bookDetailEntities?.Dispose();
            p_MembersEntities?.Dispose();
            p_BorrowersDbContext?.Dispose();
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
