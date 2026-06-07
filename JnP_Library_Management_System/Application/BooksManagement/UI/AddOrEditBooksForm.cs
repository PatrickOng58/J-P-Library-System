using JnP_Library_Management_System.BooksManagement.Controller;
using JnP_Library_Management_System.BooksManagement.Model;
using JnP_Library_Management_System.LoginHandler.Model;
using JnP_Library_Management_System.LoginHandler.Register;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JnP_Library_Management_System.BooksManagement.UI
{
    public partial class AddOrEditBooksForm : DevExpress.XtraEditors.XtraForm
    {
        private enum ActionMode { Add, Edit, View}
        private ActionMode currentAction = ActionMode.Add;

        private BooksManagementController booksManagementController { set; get; }
        public Book p_bookData { get; set; }
        public bool NewBookAdded { get; private set; } = false;


        public AddOrEditBooksForm()
        {
            InitializeComponent();
            Initialize();
            this.booksManagementController=booksManagementController;
            currentAction = ActionMode.Add;
        }

        public AddOrEditBooksForm(BooksDetailsEntities context, Book bookToEdit, BooksManagementController _BookManagement)
        {
            InitializeComponent();
            this.booksManagementController = _BookManagement;
            booksManagementController._bookData = bookToEdit;
            bsBooks.DataSource = bookToEdit;
            btnRegister.Text = "Modify";
            currentAction = ActionMode.Edit;

        }

        public AddOrEditBooksForm(Book bookToView, BooksManagementController _BookManagement)
        {
            InitializeComponent();
            this.booksManagementController = _BookManagement;
            booksManagementController._bookData = bookToView;
            bsBooks.DataSource = bookToView;
            btnRegister.Text = "View";
            currentAction = ActionMode.View;

        }

        private void Initialize()
        {
            BooksDetailsEntities dbContext = new BooksDetailsEntities();
            booksManagementController = new BooksManagementController(dbContext);
            bsBooks.DataSource = booksManagementController._bookData;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            bsBooks.EndEdit();
            if (currentAction == ActionMode.Add)
            {
                booksManagementController.AddOrEditNewBooks();
                NewBookAdded = true;
            }
            else if (currentAction == ActionMode.Edit)
            {
                booksManagementController.AddOrEditNewBooks();
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AddNewBooksForm_Load(object sender, EventArgs e)
        {
            LoadComboBox();
            ControlUI();
        }

        private void ControlUI()
        {
            if (currentAction == ActionMode.View)
            {
                txtISBNCode.ReadOnly = true;
                txtBookTitle.ReadOnly = true;
                txtAuthor.ReadOnly = true;
                txtPublisher.ReadOnly = true;
                txtPublishedYear.ReadOnly = true;
                cmbCategory.ReadOnly = true;
                cmbLanguage.ReadOnly = true;
                cmbShelfLocation.ReadOnly = true;
                txtTotalCopies.ReadOnly = true;
                txtAvailableCopies.ReadOnly = true;
            }
        }

        private void LoadComboBox()
        {
            cmbCategory.Properties.Items.AddRange(new String[]
            {
                "General Knowledge",
                "General Works",
                "Reference & Encyclopedias",
                "Dictionaries",
                "Fiction & Literature",
                "Classic Literature",
                "Modern Fiction",
                "Historical Fiction",
                "Science Fiction",
                "Fantasy",
                "Mystery & Thriller",
                "Romance",
                "Horror",
                "Poetry",
                "Drama & Plays",
                "Non-Fiction",
                "Biography & Autobiography",
                "Memoirs",
                "Essays",
                "Travel & Adventure",
                "Philosophy",
                "Religion & Spirituality",
                "Self-Help",
                "Personal Development",
                "Business & Economics",
                "Politics & Current Affairs",
                "Academic & Education",
                "Education & Teaching",
                "Social Sciences",
                "Psychology",
                "Law",
                "History",
                "Geography",
                "Arts & Humanities",
                "Language & Linguistics",
                "Science & Technology",
                "Mathematics",
                "Physics",
                "Chemistry",
                "Biology",
                "Earth Science",
                "Computer Science",
                "Engineering",
                "Medicine & Health",
                "Environmental Science",
                "Children & Young Adult",
                "Children’s Picture Books",
                "Early Readers",
                "Young Adult Fiction",
                "Young Adult Non-Fiction",
                "Practical & Hobbies",
                "Cookbooks & Food",
                "Gardening",
                "Crafts & DIY",
                "Sports & Recreation",
                "Music",
                "Art & Photography",
                "Special Collections",
                "Reference Only (non-circulating)",
                "Rare Books & Archives",
                "Local Authors",
                "Cultural/Regional Studies"
            });

            cmbLanguage.Properties.Items.AddRange(new object[]
            {
                "Malay",
                "English",
                "Chinese",
                "Tamil",
                "Arabic",
                "Japanese",
                "Korean",
                "French",
                "German",
                "Spanish",
                "Thai",
                "Indonesian",
                "Filipino/Tagalog"
            });

            cmbShelfLocation.Properties.Items.AddRange(new object[]
            {
                "A1",
                "A2",
                "B1",
                "B2",
                "C1",
                "C2",
                "D1",
                "D2"
            });
        }

        private void AddOrEditBooksForm_FormClosed(object sender, FormClosedEventArgs e)
        {
        }
    }
}
