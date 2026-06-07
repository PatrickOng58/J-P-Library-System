using DevExpress.XtraCharts.Designer;
using DevExpress.XtraGrid;
using DevExpress.XtraReports.UI;
using JnP_Library_Management_System.BooksManagement.Model;
using JnP_Library_Management_System.BooksManagement.UI;
using JnP_Library_Management_System.IssuesManagement.Entities;
using JnP_Library_Management_System.IssuesManagement.UI;
using JnP_Library_Management_System.LoginHandler.Model;
using JnP_Library_Management_System.LoginHandler.Register;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JnP_Library_Management_System.BooksManagement.Controller
{
    public class BooksManagementController
    {
        private enum ActionMode { Add, Edit, View};
        private ActionMode currentAction;
        public BooksDetailsEntities BooksDbContext { get; set; }
        public BooksDetailsEntities p_bookCreateEntities { get; set; }
        public Book _bookData { get; set; }

        private GridControl gcBooks;
        public DialogResult DialogResult { get; set; }

        int currentYear = DateTime.Now.Year;

        DateTime currentDateTime = DateTime.Now;

        int startingYear = 1900;

        public BooksManagementController(BooksDetailsEntities dbContext)
        {
            this.BooksDbContext=dbContext;
            _bookData = new Book();
            p_bookCreateEntities = new BooksDetailsEntities();
        }
        public BooksManagementController(GridControl gcBooks)
        {
            this.gcBooks = gcBooks;
            p_bookCreateEntities = new BooksDetailsEntities();
        }

        public List<Book> BooksFormLoad(string keyword = "")
        {

            var query = p_bookCreateEntities._Books.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(p => p.Title.Contains(keyword));
            }
            return query.ToList();

        }

        public void LoadBooks()
        {
            gcBooks.DataSource = BooksFormLoad();
        }

        public void AddOrEditNewBooks()
        {

            if (string.IsNullOrWhiteSpace(_bookData.ISBN) || !Regex.IsMatch(_bookData.ISBN, @"^\d{13}$"))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please enter a valid ISBN-13.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!p_ValidateISBNCode(_bookData.ISBN))
            {
                var result = DevExpress.XtraEditors.XtraMessageBox.Show($"'{_bookData.ISBN}' Is Not Valid. Are you sure you want to use this as private Serial Number? ", "Registration Error", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(_bookData.Title))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please Enter Book Title.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_bookData.Author))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please Enter Author.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_bookData.Publisher))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please Enter Publisher.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_bookData.PublishedYear.HasValue)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please Enter Publisher Year.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_bookData.PublishedYear < startingYear || _bookData.PublishedYear > currentYear)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please Enter A Valid Published Year.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_bookData.Category))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please Select Book Category. ", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(_bookData.Language))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please Select Language.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_bookData.TotalCopies < 0)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please Enter The Total Copies Of This Book.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_bookData.AvailableCopies < 0)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please Enter The Available Copies Of This Book.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(_bookData.Location))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please Select Shelf Location Of This Books.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _bookData.CreatedAt = currentDateTime;
            string ISBNCode = _bookData.ISBN;

            if (currentAction == ActionMode.Edit)
            {
                var existingISBNCode = p_bookCreateEntities._Books.FirstOrDefault(b => b.ISBN == ISBNCode &&b.ISBN != _bookData.ISBN);
                if (existingISBNCode != null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show($"'{_bookData.ISBN}' ISBN Already Exists In The System.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                p_bookCreateEntities.SaveChanges();
                DialogResult = DialogResult.OK;
                LoadBooks();
            }
            else
            {
                var existingISBNCode = p_bookCreateEntities._Books.FirstOrDefault(b => b.ISBN == ISBNCode);
                if (existingISBNCode != null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show($"'{_bookData.ISBN}' ISBN Already Exists In The System.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                p_bookCreateEntities._Books.Add(_bookData);
                p_bookCreateEntities.SaveChanges();
                DialogResult = DialogResult.OK;
            }


            DevExpress.XtraEditors.XtraMessageBox.Show($"Book '{_bookData.Title}' successfully added to the library!", "Registered Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Form AddOrEditBooksForm = Application.OpenForms["AddOrEditBooksForm"];
            AddOrEditBooksForm?.Close();
            //// Close the Registration Form
            //Form UserRegistrationForm = Application.OpenForms["UserRegistration"];
            //if (UserRegistrationForm != null)
            //{
            //    UserRegistrationForm.Close();
            //}
        }

        //get book from grid controll
        public Book GetBooks()
        {
            var gridView = gcBooks.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            if (gridView != null && gridView.GetSelectedRows().Length > 0)
            {
                int rowHandle = gridView.GetSelectedRows()[0];
                return gridView.GetRow(rowHandle) as Book;
            }
            return null;
        }

        public void OpenEditForm(GridControl gcBook)
        {
            var gridView = gcBook.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            if (gridView == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select a book to update.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int selectedRow = gridView.GetSelectedRows()[0];
            Book selectedBook = gridView.GetRow(selectedRow) as Book;


            var bookToEdit = p_bookCreateEntities._Books.FirstOrDefault(u => u.BookID == selectedBook.BookID);

            if (bookToEdit == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Book not found in database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Set before passing this controller to form
            this.p_bookCreateEntities = p_bookCreateEntities;
            this._bookData = bookToEdit;

            // Open your edit form and pass context + user data
            using (var editForm = new AddOrEditBooksForm(p_bookCreateEntities, bookToEdit, this))
            {
                currentAction = ActionMode.Edit;
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Show Edit Form", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }

        //View Book only
        public void OpenViewDetailForm(GridControl gcBooks)
        {
            var gridView = gcBooks.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            if (gridView == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select a Book to View.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int selectedRow = gridView.GetSelectedRows()[0];
            Book selectedBook = gridView.GetRow(selectedRow) as Book;


            var bookToView = p_bookCreateEntities._Books.FirstOrDefault(u => u.ISBN == selectedBook.ISBN);
            if (bookToView == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Borrowers not found in database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this.p_bookCreateEntities = p_bookCreateEntities;
            this._bookData = bookToView;

            using (var viewForm = new AddOrEditBooksForm(bookToView, this))
            {
                currentAction = ActionMode.View;
                if (viewForm.ShowDialog() == DialogResult.OK)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Show View Form", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }

        //Delete book
        public void DeleteBooks()
        {
            var selectedBook = GetBooks();
            if (selectedBook == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select a Book to delete.");
                return;
            }



            var toDeleteBook = p_bookCreateEntities._Books.FirstOrDefault(p => p.BookID == selectedBook.BookID);

            if (toDeleteBook != null)
            {
                var confirm = DevExpress.XtraEditors.XtraMessageBox.Show($"Are you sure you want to delete '{toDeleteBook.Title}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    p_bookCreateEntities._Books.Remove(toDeleteBook);
                    p_bookCreateEntities.SaveChanges();
                    DevExpress.XtraEditors.XtraMessageBox.Show("Book record deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBooks();
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Book not found in database.");
            }

        }

        private bool p_ValidateISBNCode(string isbn)
        {
            int sum = 0;
            for (int i = 0; i < 12; i++)
            {
                int digit = int.Parse(isbn[i].ToString());
                sum += (i % 2 == 0) ? digit : digit * 3;
            }
            int checkDigit = (10 - (sum % 10)) % 10;
            return checkDigit == int.Parse(isbn[12].ToString());
        }

        public void showMonthlyReport()
        {
            MonthlyRegisteredBooksReport bookReport = new MonthlyRegisteredBooksReport();

            //show
            ReportPrintTool printTool = new ReportPrintTool(bookReport);
            printTool.ShowPreviewDialog();
        }

        public void Dispose()
        {
            p_bookCreateEntities?.Dispose();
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
