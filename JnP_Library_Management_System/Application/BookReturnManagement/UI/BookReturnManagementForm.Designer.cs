namespace JnP_Library_Management_System.BookReturnManagement.UI
{
    partial class BookReturnManagementForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BookReturnManagementForm));
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.panelControl3 = new DevExpress.XtraEditors.PanelControl();
            this.gcBookReturn = new DevExpress.XtraGrid.GridControl();
            this.bsBorrowers = new System.Windows.Forms.BindingSource(this.components);
            this.gvBorrowers = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colIssueID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIssueDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMemberCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colISBN = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDueDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colReturnDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEstimatedDaysBorrowed = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colActualDaysBorrowed = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colRemarks = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCreatedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUpdatedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.btnReturnBook = new DevExpress.XtraEditors.SimpleButton();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.lblBookReturnManagement = new DevExpress.XtraEditors.LabelControl();
            this.picAddNewBookIcon = new DevExpress.XtraEditors.PictureEdit();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl3)).BeginInit();
            this.panelControl3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcBookReturn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsBorrowers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvBorrowers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).BeginInit();
            this.panelControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAddNewBookIcon.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.panelControl3);
            this.layoutControl1.Controls.Add(this.panelControl2);
            this.layoutControl1.Controls.Add(this.panelControl1);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.Root;
            this.layoutControl1.Size = new System.Drawing.Size(1400, 814);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // panelControl3
            // 
            this.panelControl3.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.panelControl3.Appearance.Options.UseBackColor = true;
            this.panelControl3.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl3.Controls.Add(this.gcBookReturn);
            this.panelControl3.Location = new System.Drawing.Point(12, 323);
            this.panelControl3.Name = "panelControl3";
            this.panelControl3.Size = new System.Drawing.Size(1376, 479);
            this.panelControl3.TabIndex = 6;
            // 
            // gcBookReturn
            // 
            this.gcBookReturn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.gcBookReturn.DataSource = this.bsBorrowers;
            this.gcBookReturn.Location = new System.Drawing.Point(54, 31);
            this.gcBookReturn.MainView = this.gvBorrowers;
            this.gcBookReturn.Name = "gcBookReturn";
            this.gcBookReturn.Size = new System.Drawing.Size(1267, 420);
            this.gcBookReturn.TabIndex = 0;
            this.gcBookReturn.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvBorrowers});
            // 
            // bsBorrowers
            // 
            this.bsBorrowers.DataSource = typeof(JnP_Library_Management_System.IssuesManagement.Entities.Borrower);
            // 
            // gvBorrowers
            // 
            this.gvBorrowers.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colIssueID,
            this.colIssueDate,
            this.colMemberCode,
            this.colISBN,
            this.colDueDate,
            this.colReturnDate,
            this.colEstimatedDaysBorrowed,
            this.colActualDaysBorrowed,
            this.colRemarks,
            this.colStatus,
            this.colCreatedAt,
            this.colUpdatedAt});
            this.gvBorrowers.GridControl = this.gcBookReturn;
            this.gvBorrowers.Name = "gvBorrowers";
            this.gvBorrowers.OptionsBehavior.Editable = false;
            // 
            // colIssueID
            // 
            this.colIssueID.FieldName = "IssueID";
            this.colIssueID.MinWidth = 25;
            this.colIssueID.Name = "colIssueID";
            this.colIssueID.Visible = true;
            this.colIssueID.VisibleIndex = 0;
            this.colIssueID.Width = 94;
            // 
            // colIssueDate
            // 
            this.colIssueDate.FieldName = "IssueDate";
            this.colIssueDate.MinWidth = 25;
            this.colIssueDate.Name = "colIssueDate";
            this.colIssueDate.Visible = true;
            this.colIssueDate.VisibleIndex = 1;
            this.colIssueDate.Width = 94;
            // 
            // colMemberCode
            // 
            this.colMemberCode.FieldName = "MemberCode";
            this.colMemberCode.MinWidth = 25;
            this.colMemberCode.Name = "colMemberCode";
            this.colMemberCode.Visible = true;
            this.colMemberCode.VisibleIndex = 2;
            this.colMemberCode.Width = 94;
            // 
            // colISBN
            // 
            this.colISBN.FieldName = "ISBN";
            this.colISBN.MinWidth = 25;
            this.colISBN.Name = "colISBN";
            this.colISBN.Visible = true;
            this.colISBN.VisibleIndex = 3;
            this.colISBN.Width = 94;
            // 
            // colDueDate
            // 
            this.colDueDate.FieldName = "DueDate";
            this.colDueDate.MinWidth = 25;
            this.colDueDate.Name = "colDueDate";
            this.colDueDate.Visible = true;
            this.colDueDate.VisibleIndex = 4;
            this.colDueDate.Width = 94;
            // 
            // colReturnDate
            // 
            this.colReturnDate.FieldName = "ReturnDate";
            this.colReturnDate.MinWidth = 25;
            this.colReturnDate.Name = "colReturnDate";
            this.colReturnDate.Visible = true;
            this.colReturnDate.VisibleIndex = 5;
            this.colReturnDate.Width = 94;
            // 
            // colEstimatedDaysBorrowed
            // 
            this.colEstimatedDaysBorrowed.FieldName = "EstimatedDaysBorrowed";
            this.colEstimatedDaysBorrowed.MinWidth = 25;
            this.colEstimatedDaysBorrowed.Name = "colEstimatedDaysBorrowed";
            this.colEstimatedDaysBorrowed.Visible = true;
            this.colEstimatedDaysBorrowed.VisibleIndex = 6;
            this.colEstimatedDaysBorrowed.Width = 94;
            // 
            // colActualDaysBorrowed
            // 
            this.colActualDaysBorrowed.FieldName = "ActualDaysBorrowed";
            this.colActualDaysBorrowed.MinWidth = 25;
            this.colActualDaysBorrowed.Name = "colActualDaysBorrowed";
            this.colActualDaysBorrowed.Visible = true;
            this.colActualDaysBorrowed.VisibleIndex = 7;
            this.colActualDaysBorrowed.Width = 94;
            // 
            // colRemarks
            // 
            this.colRemarks.FieldName = "Remarks";
            this.colRemarks.MinWidth = 25;
            this.colRemarks.Name = "colRemarks";
            this.colRemarks.Visible = true;
            this.colRemarks.VisibleIndex = 8;
            this.colRemarks.Width = 94;
            // 
            // colStatus
            // 
            this.colStatus.FieldName = "Status";
            this.colStatus.MinWidth = 25;
            this.colStatus.Name = "colStatus";
            this.colStatus.Visible = true;
            this.colStatus.VisibleIndex = 9;
            this.colStatus.Width = 94;
            // 
            // colCreatedAt
            // 
            this.colCreatedAt.FieldName = "CreatedAt";
            this.colCreatedAt.MinWidth = 25;
            this.colCreatedAt.Name = "colCreatedAt";
            this.colCreatedAt.Visible = true;
            this.colCreatedAt.VisibleIndex = 10;
            this.colCreatedAt.Width = 94;
            // 
            // colUpdatedAt
            // 
            this.colUpdatedAt.FieldName = "UpdatedAt";
            this.colUpdatedAt.MinWidth = 25;
            this.colUpdatedAt.Name = "colUpdatedAt";
            this.colUpdatedAt.Visible = true;
            this.colUpdatedAt.VisibleIndex = 11;
            this.colUpdatedAt.Width = 94;
            // 
            // panelControl2
            // 
            this.panelControl2.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.panelControl2.Appearance.Options.UseBackColor = true;
            this.panelControl2.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl2.Controls.Add(this.btnReturnBook);
            this.panelControl2.Location = new System.Drawing.Point(12, 211);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(1376, 108);
            this.panelControl2.TabIndex = 5;
            // 
            // btnReturnBook
            // 
            this.btnReturnBook.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnReturnBook.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnReturnBook.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnReturnBook.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReturnBook.Appearance.Options.UseBackColor = true;
            this.btnReturnBook.Appearance.Options.UseBorderColor = true;
            this.btnReturnBook.Appearance.Options.UseFont = true;
            this.btnReturnBook.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnReturnBook.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnReturnBook.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnReturnBook.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnReturnBook.AppearanceHovered.Options.UseBackColor = true;
            this.btnReturnBook.AppearanceHovered.Options.UseBorderColor = true;
            this.btnReturnBook.AppearanceHovered.Options.UseFont = true;
            this.btnReturnBook.AppearanceHovered.Options.UseForeColor = true;
            this.btnReturnBook.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnReturnBook.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnReturnBook.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnReturnBook.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnReturnBook.AppearancePressed.Options.UseBackColor = true;
            this.btnReturnBook.AppearancePressed.Options.UseBorderColor = true;
            this.btnReturnBook.AppearancePressed.Options.UseFont = true;
            this.btnReturnBook.AppearancePressed.Options.UseForeColor = true;
            this.btnReturnBook.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReturnBook.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnReturnBook.ImageOptions.Image")));
            this.btnReturnBook.Location = new System.Drawing.Point(605, 21);
            this.btnReturnBook.LookAndFeel.SkinName = "WXI";
            this.btnReturnBook.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnReturnBook.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnReturnBook.Name = "btnReturnBook";
            this.btnReturnBook.Size = new System.Drawing.Size(200, 60);
            this.btnReturnBook.TabIndex = 88;
            this.btnReturnBook.Text = "Return Book";
            this.btnReturnBook.Click += new System.EventHandler(this.btnReturnBook_Click);
            // 
            // panelControl1
            // 
            this.panelControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.panelControl1.Appearance.Options.UseBackColor = true;
            this.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl1.Controls.Add(this.lblBookReturnManagement);
            this.panelControl1.Controls.Add(this.picAddNewBookIcon);
            this.panelControl1.Location = new System.Drawing.Point(12, 12);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1376, 195);
            this.panelControl1.TabIndex = 4;
            // 
            // lblBookReturnManagement
            // 
            this.lblBookReturnManagement.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblBookReturnManagement.Appearance.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblBookReturnManagement.Appearance.ForeColor = System.Drawing.Color.Black;
            this.lblBookReturnManagement.Appearance.Options.UseFont = true;
            this.lblBookReturnManagement.Appearance.Options.UseForeColor = true;
            this.lblBookReturnManagement.Location = new System.Drawing.Point(524, 74);
            this.lblBookReturnManagement.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.lblBookReturnManagement.Name = "lblBookReturnManagement";
            this.lblBookReturnManagement.Size = new System.Drawing.Size(434, 40);
            this.lblBookReturnManagement.TabIndex = 75;
            this.lblBookReturnManagement.Text = "Book Return Management";
            // 
            // picAddNewBookIcon
            // 
            this.picAddNewBookIcon.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.picAddNewBookIcon.EditValue = ((object)(resources.GetObject("picAddNewBookIcon.EditValue")));
            this.picAddNewBookIcon.Location = new System.Drawing.Point(464, 62);
            this.picAddNewBookIcon.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.picAddNewBookIcon.Name = "picAddNewBookIcon";
            this.picAddNewBookIcon.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.picAddNewBookIcon.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 15F);
            this.picAddNewBookIcon.Properties.Appearance.Options.UseBackColor = true;
            this.picAddNewBookIcon.Properties.Appearance.Options.UseFont = true;
            this.picAddNewBookIcon.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.picAddNewBookIcon.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.picAddNewBookIcon.Size = new System.Drawing.Size(64, 64);
            this.picAddNewBookIcon.TabIndex = 76;
            // 
            // Root
            // 
            this.Root.BackgroundImageOptions.Image = global::JnP_Library_Management_System.Properties.Resources.white_theme_background;
            this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.Root.GroupBordersVisible = false;
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.layoutControlItem2,
            this.layoutControlItem3});
            this.Root.Name = "Root";
            this.Root.Size = new System.Drawing.Size(1400, 814);
            this.Root.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.panelControl1;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1380, 199);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.panelControl2;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 199);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(1380, 112);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.panelControl3;
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 311);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(1380, 483);
            this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem3.TextVisible = false;
            // 
            // BookReturnManagementForm
            // 
            this.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.Appearance.ForeColor = System.Drawing.Color.Transparent;
            this.Appearance.Options.UseBackColor = true;
            this.Appearance.Options.UseForeColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayoutStore = System.Windows.Forms.ImageLayout.Stretch;
            this.BackgroundImageStore = global::JnP_Library_Management_System.Properties.Resources.white_theme_background;
            this.ClientSize = new System.Drawing.Size(1400, 814);
            this.Controls.Add(this.layoutControl1);
            this.Name = "BookReturnManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ReturnManagementFormcs";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.BookReturnManagementForm_FormClosed);
            this.Load += new System.EventHandler(this.ReturnManagementFormcs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl3)).EndInit();
            this.panelControl3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcBookReturn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsBorrowers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvBorrowers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).EndInit();
            this.panelControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAddNewBookIcon.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.PanelControl panelControl3;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraEditors.LabelControl lblBookReturnManagement;
        private DevExpress.XtraEditors.PictureEdit picAddNewBookIcon;
        private DevExpress.XtraEditors.SimpleButton btnReturnBook;
        private DevExpress.XtraGrid.GridControl gcBookReturn;
        private DevExpress.XtraGrid.Views.Grid.GridView gvBorrowers;
        private System.Windows.Forms.BindingSource bsBorrowers;
        private DevExpress.XtraGrid.Columns.GridColumn colIssueID;
        private DevExpress.XtraGrid.Columns.GridColumn colIssueDate;
        private DevExpress.XtraGrid.Columns.GridColumn colMemberCode;
        private DevExpress.XtraGrid.Columns.GridColumn colISBN;
        private DevExpress.XtraGrid.Columns.GridColumn colDueDate;
        private DevExpress.XtraGrid.Columns.GridColumn colReturnDate;
        private DevExpress.XtraGrid.Columns.GridColumn colEstimatedDaysBorrowed;
        private DevExpress.XtraGrid.Columns.GridColumn colActualDaysBorrowed;
        private DevExpress.XtraGrid.Columns.GridColumn colRemarks;
        private DevExpress.XtraGrid.Columns.GridColumn colStatus;
        private DevExpress.XtraGrid.Columns.GridColumn colCreatedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colUpdatedAt;
    }
}