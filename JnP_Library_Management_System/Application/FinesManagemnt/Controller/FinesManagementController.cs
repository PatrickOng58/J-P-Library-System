using DevExpress.XtraGrid;
using JnP_Library_Management_System.BooksManagement.Model;
using JnP_Library_Management_System.BooksManagement.UI;
using JnP_Library_Management_System.FinesManagemnt.Entities;
using JnP_Library_Management_System.FinesManagemnt.UI;
using JnP_Library_Management_System.IssuesManagement.Entities;
using JnP_Library_Management_System.MembersManagement.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JnP_Library_Management_System.FinesManagemnt.Controller
{
    public class FinesManagementController
    {

        private GridControl gcFines;

        public BooksDetailsEntities _booksContext;

        public FinesManagementCreateEntities p_finesContext;

        public IssuesManagementCreateEntities _issuesContext;

        public MembersCreateEntities _membersContext;

        public Fine _fineData {  get; set; }
        public FinesManagementController(GridControl gcFines)
        {
            this.gcFines = gcFines;
            _booksContext = new BooksDetailsEntities();
            p_finesContext = new FinesManagementCreateEntities();
            _issuesContext = new IssuesManagementCreateEntities();
            _membersContext = new MembersCreateEntities();
            _fineData = new Fine();
        }

        public FinesManagementController()
        {
            _booksContext = new BooksDetailsEntities();
            p_finesContext = new FinesManagementCreateEntities();
            _issuesContext = new IssuesManagementCreateEntities();
            _membersContext = new MembersCreateEntities();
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

        public List<Fine> FinesFormLoad(string keyword = "")
        {

            var query = p_finesContext.Fines.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(p => p.MemberCode.Contains(keyword));
            }
            return query.ToList();

        }

        //get fines record from grid controll
        public Fine GetFines()
        {
            var gridView = gcFines.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            if (gridView != null && gridView.GetSelectedRows().Length > 0)
            {
                int rowHandle = gridView.GetSelectedRows()[0];
                return gridView.GetRow(rowHandle) as Fine;
            }
            return null;
        }

        public void RefreshFinesForm()
        {
            gcFines.DataSource = FinesFormLoad();
        }


        //Delete fines
        public void DeleteFines()
        {
            var selectedFines = GetFines();
            if (selectedFines == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select a Fined record to delete.");
                return;
            }

            var toDeleteFineRecord = p_finesContext.Fines.FirstOrDefault(p => p.FineID == selectedFines.FineID);

            if (toDeleteFineRecord != null)
            {
                var confirm = DevExpress.XtraEditors.XtraMessageBox.Show($"Are you sure you want to delete fine id: '{toDeleteFineRecord.FineID}' fine record for Member : '{toDeleteFineRecord.MemberCode}' ?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    p_finesContext.Fines.Remove(toDeleteFineRecord);
                    p_finesContext.SaveChanges();
                    DevExpress.XtraEditors.XtraMessageBox.Show($"'{toDeleteFineRecord.MemberCode}' fined record has been deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshFinesForm();
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Fined Record not found in database.");
            }

        }

        //View Fines Record only
        public void OpenViewDetailForm(GridControl gcBooks)
        {
            var gridView = gcBooks.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            if (gridView == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select a Fined Record to View.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int selectedRow = gridView.GetSelectedRows()[0];
            Fine selectedFineRecord = gridView.GetRow(selectedRow) as Fine;


            var fineRecordToView = p_finesContext.Fines.FirstOrDefault(u => u.FineID == selectedFineRecord.FineID);
            if (fineRecordToView == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Fines Record not found in database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this.p_finesContext = p_finesContext;
            this._fineData = fineRecordToView;

            using (var viewForm = new ViewFinedRecordForm(fineRecordToView, this))
            {
                if (viewForm.ShowDialog() == DialogResult.OK)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Show View Form", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }


        // Missing books or damaged books fine (count as sold)
        public void ApplyMissingOrDamagedFine(int issueId, string fineType)
        {
            var issue = _issuesContext._Borrowers.Find(issueId);
            if (issue == null)
            {
                return;
            }

            decimal amount = 200.00m; // I standardized the penalty price first for temporarily
            p_finesContext.Fines.Add(new Fine
            {
                IssueID = issue.IssueID,
                MemberCode = issue.MemberCode,
                FineType = fineType,
                Amount = amount,
                PenaltyDate = DateTime.Now,
                IsPaid = "F",
                Remarks = $"Book marked as {fineType}. Treated as sold."
            });
            p_finesContext.SaveChanges();

            //deduct available copies for this book 
            var book = _booksContext._Books.FirstOrDefault(b => b.ISBN == issue.ISBN);
            if (book != null && book.TotalCopies > 0)
            {
                _booksContext.SaveChanges();
            }
            issue.Status = fineType;
            _issuesContext.SaveChanges();

            BlockMembersWithUnpaidFines();
        }


        // Block members with unpaid fines
        private void BlockMembersWithUnpaidFines()
        {
            var unpaidMemberCodes = p_finesContext.Fines.Where(f => f.IsPaid == "F").Select(f => f.MemberCode).Distinct().ToList();

            var membersToBlock = _membersContext._MemberData.Where(m => unpaidMemberCodes.Contains(m.MemberCode)).ToList();

            foreach (var member in membersToBlock)
            {
                member.Status = "NotActive";
            }

            _membersContext.SaveChanges();
        }



        // Check for Late return fine calculation
        public void CheckAndApplyLateReturn()
        {
            decimal dailyFineRate = 5.00m;       // RM5 per day
            decimal maxFineAmount = 200.00m;     //max cap fine at RM200

            var longOverdue = _issuesContext._Borrowers.Where(i => i.ReturnDate == null && i.DueDate < DateTime.Now).ToList();

            foreach (var issue in longOverdue)
            {
                var book = _booksContext._Books.FirstOrDefault(b => b.ISBN == issue.ISBN);
                if (book == null) continue;

                // Calculate overdue days
                int overdueDays = (DateTime.Now - issue.DueDate).Days;
                decimal fineAmount = overdueDays * dailyFineRate;

                if (fineAmount > maxFineAmount)
                    fineAmount = maxFineAmount;

                // Check if fine already exists
                bool alreadyFined = p_finesContext.Fines.Any(f => f.IssueID == issue.IssueID && f.FineType == "Sold");

                if (!alreadyFined)
                {
                    p_finesContext.Fines.Add(new Fine
                    {
                        IssueID = issue.IssueID,
                        MemberCode = issue.MemberCode,
                        FineType = "Sold",
                        Amount = fineAmount,
                        PenaltyDate = DateTime.Now,
                        IsPaid = "F",
                        Remarks = $"Book not returned for {overdueDays} days. Marked as sold with fine RM {fineAmount}."
                    });
                    p_finesContext.SaveChanges();
                }

                // Update issue status
                issue.Status = "Sold";
            }

            _issuesContext.SaveChanges();
            BlockMembersWithUnpaidFines();
        }

        //// Automatically mark overdue (2 months) as Sold
        //public void AutoMarkSoldAfter2Months()
        //{
        //    DateTime threshold = DateTime.Now.AddMonths(-2);
        //    var longOverdue = _issuesContext._Borrowers
        //        .Where(i => i.ReturnDate == null && i.DueDate < threshold)
        //        .ToList();

        //    foreach (var issue in longOverdue)
        //    {
        //        var book = _booksContext._Books.FirstOrDefault(b => b.ISBN == issue.ISBN);
        //        if (book == null) continue;


        //        if (!_finesContext.Fines.Any(f => f.IssueID == issue.IssueID && f.FineType == "Sold"))
        //        {
        //            _finesContext.Fines.Add(new Fine
        //            {
        //                IssueID = issue.IssueID,
        //                MemberCode = issue.MemberCode,
        //                FineType = "Sold",
        //                Amount = 200.00m,
        //                PenaltyDate = DateTime.Now,
        //                IsPaid = "F",
        //                Remarks = "Book not returned after 2 months. Marked as sold."
        //            });
        //            _finesContext.SaveChanges();
        //        }
        //        issue.Status = "Sold";
        //    }
        //    _issuesContext.SaveChanges();
        //    BlockMembersWithUnpaidFines();
        //}






        // Add Payment Handling

        public void Pay(string memberCode, Form currentForm)
        {
            if (string.IsNullOrEmpty(memberCode))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select a member code first.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = DevExpress.XtraEditors.XtraMessageBox.Show("Confirm payment for all fines of this member?", "Confirm Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                MarkFineAsPaid(memberCode);

                DevExpress.XtraEditors.XtraMessageBox.Show("Payment successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Close the form (optional)
                currentForm.Close();
            }
        }

        public decimal CalculateTotalFine(string memberCode)
        {
            var totalFine = p_finesContext.Fines
                .Where(f => f.MemberCode == memberCode && f.IsPaid == "F")
                .Sum(f => (decimal?)f.Amount) ?? 0m;

            return totalFine;
        }




        // AFTER PAYMENT!!!!!!!
        public void MarkFineAsPaid(string memberCode)
        {
            var finesToUpdate = p_finesContext.Fines.Where(f => f.MemberCode == memberCode && f.IsPaid == "F").ToList();
            foreach (var fine in finesToUpdate)
            {
                fine.IsPaid = "T";
                fine.PaymentDate = DateTime.Now;
            }

            p_finesContext.SaveChanges();
            ReactivateMembersIfPaid(memberCode);
        }


        // Reactivate members who paid all fines
        private void ReactivateMembersIfPaid(string memberCode)
        {
            bool hasUnpaid = p_finesContext.Fines.Any(f => f.MemberCode == memberCode && f.IsPaid == "T");
            if (hasUnpaid)
            {
                var member = _membersContext._MemberData.FirstOrDefault(m => m.MemberCode == memberCode);
                if (member != null)
                {
                    member.Status = "Active";
                    _membersContext.SaveChanges();
                }
            }
        }


        public void Dispose()
        {
            _booksContext?.Dispose();
            p_finesContext?.Dispose();
            _membersContext?.Dispose();
            _issuesContext?.Dispose();
        }
    }
}
