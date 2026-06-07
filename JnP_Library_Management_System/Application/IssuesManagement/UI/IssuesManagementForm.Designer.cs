namespace JnP_Library_Management_System.IssuesManagement.UI
{
    partial class IssuesManagementForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IssuesManagementForm));
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.panelControl3 = new DevExpress.XtraEditors.PanelControl();
            this.gcBorrowers = new DevExpress.XtraGrid.GridControl();
            this.bsBorrowers = new System.Windows.Forms.BindingSource(this.components);
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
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
            this.btnRefreshBorrowers = new DevExpress.XtraEditors.SimpleButton();
            this.btnPreview = new DevExpress.XtraEditors.SimpleButton();
            this.btnDeleteBorrowers = new DevExpress.XtraEditors.SimpleButton();
            this.btnView = new DevExpress.XtraEditors.SimpleButton();
            this.btnModifyBorrowers = new DevExpress.XtraEditors.SimpleButton();
            this.btnAddNewBorrowers = new DevExpress.XtraEditors.SimpleButton();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.lblBorrowersManagementTitle = new DevExpress.XtraEditors.LabelControl();
            this.picAddNewBookIcon = new DevExpress.XtraEditors.PictureEdit();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl3)).BeginInit();
            this.panelControl3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcBorrowers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsBorrowers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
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
            this.panelControl3.Controls.Add(this.gcBorrowers);
            this.panelControl3.Location = new System.Drawing.Point(12, 309);
            this.panelControl3.Name = "panelControl3";
            this.panelControl3.Size = new System.Drawing.Size(1376, 493);
            this.panelControl3.TabIndex = 6;
            // 
            // gcBorrowers
            // 
            this.gcBorrowers.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.gcBorrowers.DataSource = this.bsBorrowers;
            this.gcBorrowers.Location = new System.Drawing.Point(17, 31);
            this.gcBorrowers.MainView = this.gridView1;
            this.gcBorrowers.Name = "gcBorrowers";
            this.gcBorrowers.Size = new System.Drawing.Size(1322, 443);
            this.gcBorrowers.TabIndex = 0;
            this.gcBorrowers.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // bsBorrowers
            // 
            this.bsBorrowers.DataSource = typeof(JnP_Library_Management_System.IssuesManagement.Entities.Borrower);
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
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
            this.gridView1.GridControl = this.gcBorrowers;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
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
            this.panelControl2.Controls.Add(this.btnRefreshBorrowers);
            this.panelControl2.Controls.Add(this.btnPreview);
            this.panelControl2.Controls.Add(this.btnDeleteBorrowers);
            this.panelControl2.Controls.Add(this.btnView);
            this.panelControl2.Controls.Add(this.btnModifyBorrowers);
            this.panelControl2.Controls.Add(this.btnAddNewBorrowers);
            this.panelControl2.Location = new System.Drawing.Point(12, 170);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(1376, 135);
            this.panelControl2.TabIndex = 5;
            // 
            // btnRefreshBorrowers
            // 
            this.btnRefreshBorrowers.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRefreshBorrowers.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnRefreshBorrowers.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnRefreshBorrowers.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshBorrowers.Appearance.Options.UseBackColor = true;
            this.btnRefreshBorrowers.Appearance.Options.UseBorderColor = true;
            this.btnRefreshBorrowers.Appearance.Options.UseFont = true;
            this.btnRefreshBorrowers.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnRefreshBorrowers.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnRefreshBorrowers.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnRefreshBorrowers.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnRefreshBorrowers.AppearanceHovered.Options.UseBackColor = true;
            this.btnRefreshBorrowers.AppearanceHovered.Options.UseBorderColor = true;
            this.btnRefreshBorrowers.AppearanceHovered.Options.UseFont = true;
            this.btnRefreshBorrowers.AppearanceHovered.Options.UseForeColor = true;
            this.btnRefreshBorrowers.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnRefreshBorrowers.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnRefreshBorrowers.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnRefreshBorrowers.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnRefreshBorrowers.AppearancePressed.Options.UseBackColor = true;
            this.btnRefreshBorrowers.AppearancePressed.Options.UseBorderColor = true;
            this.btnRefreshBorrowers.AppearancePressed.Options.UseFont = true;
            this.btnRefreshBorrowers.AppearancePressed.Options.UseForeColor = true;
            this.btnRefreshBorrowers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshBorrowers.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnRefreshBorrowers.ImageOptions.Image")));
            this.btnRefreshBorrowers.Location = new System.Drawing.Point(1095, 22);
            this.btnRefreshBorrowers.LookAndFeel.SkinName = "WXI";
            this.btnRefreshBorrowers.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnRefreshBorrowers.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnRefreshBorrowers.Name = "btnRefreshBorrowers";
            this.btnRefreshBorrowers.Size = new System.Drawing.Size(164, 70);
            this.btnRefreshBorrowers.TabIndex = 92;
            this.btnRefreshBorrowers.Text = "Refresh";
            this.btnRefreshBorrowers.Click += new System.EventHandler(this.btnRefreshBorrowers_Click);
            // 
            // btnPreview
            // 
            this.btnPreview.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPreview.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnPreview.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnPreview.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPreview.Appearance.Options.UseBackColor = true;
            this.btnPreview.Appearance.Options.UseBorderColor = true;
            this.btnPreview.Appearance.Options.UseFont = true;
            this.btnPreview.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnPreview.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnPreview.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnPreview.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnPreview.AppearanceHovered.Options.UseBackColor = true;
            this.btnPreview.AppearanceHovered.Options.UseBorderColor = true;
            this.btnPreview.AppearanceHovered.Options.UseFont = true;
            this.btnPreview.AppearanceHovered.Options.UseForeColor = true;
            this.btnPreview.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnPreview.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnPreview.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnPreview.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnPreview.AppearancePressed.Options.UseBackColor = true;
            this.btnPreview.AppearancePressed.Options.UseBorderColor = true;
            this.btnPreview.AppearancePressed.Options.UseFont = true;
            this.btnPreview.AppearancePressed.Options.UseForeColor = true;
            this.btnPreview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPreview.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnPreview.ImageOptions.Image")));
            this.btnPreview.Location = new System.Drawing.Point(699, 22);
            this.btnPreview.LookAndFeel.SkinName = "WXI";
            this.btnPreview.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnPreview.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(164, 70);
            this.btnPreview.TabIndex = 93;
            this.btnPreview.Text = "Preview";
            // 
            // btnDeleteBorrowers
            // 
            this.btnDeleteBorrowers.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDeleteBorrowers.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnDeleteBorrowers.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnDeleteBorrowers.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteBorrowers.Appearance.Options.UseBackColor = true;
            this.btnDeleteBorrowers.Appearance.Options.UseBorderColor = true;
            this.btnDeleteBorrowers.Appearance.Options.UseFont = true;
            this.btnDeleteBorrowers.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnDeleteBorrowers.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnDeleteBorrowers.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnDeleteBorrowers.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnDeleteBorrowers.AppearanceHovered.Options.UseBackColor = true;
            this.btnDeleteBorrowers.AppearanceHovered.Options.UseBorderColor = true;
            this.btnDeleteBorrowers.AppearanceHovered.Options.UseFont = true;
            this.btnDeleteBorrowers.AppearanceHovered.Options.UseForeColor = true;
            this.btnDeleteBorrowers.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnDeleteBorrowers.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnDeleteBorrowers.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnDeleteBorrowers.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnDeleteBorrowers.AppearancePressed.Options.UseBackColor = true;
            this.btnDeleteBorrowers.AppearancePressed.Options.UseBorderColor = true;
            this.btnDeleteBorrowers.AppearancePressed.Options.UseFont = true;
            this.btnDeleteBorrowers.AppearancePressed.Options.UseForeColor = true;
            this.btnDeleteBorrowers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteBorrowers.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnDeleteBorrowers.ImageOptions.Image")));
            this.btnDeleteBorrowers.Location = new System.Drawing.Point(900, 22);
            this.btnDeleteBorrowers.LookAndFeel.SkinName = "WXI";
            this.btnDeleteBorrowers.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnDeleteBorrowers.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnDeleteBorrowers.Name = "btnDeleteBorrowers";
            this.btnDeleteBorrowers.Size = new System.Drawing.Size(164, 70);
            this.btnDeleteBorrowers.TabIndex = 91;
            this.btnDeleteBorrowers.Text = "Delete";
            this.btnDeleteBorrowers.Click += new System.EventHandler(this.btnDeleteBorrowers_Click);
            // 
            // btnView
            // 
            this.btnView.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnView.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnView.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnView.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnView.Appearance.Options.UseBackColor = true;
            this.btnView.Appearance.Options.UseBorderColor = true;
            this.btnView.Appearance.Options.UseFont = true;
            this.btnView.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnView.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnView.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnView.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnView.AppearanceHovered.Options.UseBackColor = true;
            this.btnView.AppearanceHovered.Options.UseBorderColor = true;
            this.btnView.AppearanceHovered.Options.UseFont = true;
            this.btnView.AppearanceHovered.Options.UseForeColor = true;
            this.btnView.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnView.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnView.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnView.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnView.AppearancePressed.Options.UseBackColor = true;
            this.btnView.AppearancePressed.Options.UseBorderColor = true;
            this.btnView.AppearancePressed.Options.UseFont = true;
            this.btnView.AppearancePressed.Options.UseForeColor = true;
            this.btnView.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnView.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnView.ImageOptions.Image")));
            this.btnView.Location = new System.Drawing.Point(500, 22);
            this.btnView.LookAndFeel.SkinName = "WXI";
            this.btnView.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnView.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(164, 70);
            this.btnView.TabIndex = 89;
            this.btnView.Text = "View";
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnModifyBorrowers
            // 
            this.btnModifyBorrowers.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnModifyBorrowers.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnModifyBorrowers.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnModifyBorrowers.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifyBorrowers.Appearance.Options.UseBackColor = true;
            this.btnModifyBorrowers.Appearance.Options.UseBorderColor = true;
            this.btnModifyBorrowers.Appearance.Options.UseFont = true;
            this.btnModifyBorrowers.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnModifyBorrowers.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnModifyBorrowers.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnModifyBorrowers.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnModifyBorrowers.AppearanceHovered.Options.UseBackColor = true;
            this.btnModifyBorrowers.AppearanceHovered.Options.UseBorderColor = true;
            this.btnModifyBorrowers.AppearanceHovered.Options.UseFont = true;
            this.btnModifyBorrowers.AppearanceHovered.Options.UseForeColor = true;
            this.btnModifyBorrowers.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnModifyBorrowers.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnModifyBorrowers.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnModifyBorrowers.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnModifyBorrowers.AppearancePressed.Options.UseBackColor = true;
            this.btnModifyBorrowers.AppearancePressed.Options.UseBorderColor = true;
            this.btnModifyBorrowers.AppearancePressed.Options.UseFont = true;
            this.btnModifyBorrowers.AppearancePressed.Options.UseForeColor = true;
            this.btnModifyBorrowers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModifyBorrowers.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnModifyBorrowers.ImageOptions.Image")));
            this.btnModifyBorrowers.Location = new System.Drawing.Point(302, 22);
            this.btnModifyBorrowers.LookAndFeel.SkinName = "WXI";
            this.btnModifyBorrowers.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnModifyBorrowers.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnModifyBorrowers.Name = "btnModifyBorrowers";
            this.btnModifyBorrowers.Size = new System.Drawing.Size(164, 70);
            this.btnModifyBorrowers.TabIndex = 88;
            this.btnModifyBorrowers.Text = "Modify";
            this.btnModifyBorrowers.Click += new System.EventHandler(this.btnModifyBorrowers_Click);
            // 
            // btnAddNewBorrowers
            // 
            this.btnAddNewBorrowers.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAddNewBorrowers.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnAddNewBorrowers.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnAddNewBorrowers.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNewBorrowers.Appearance.Options.UseBackColor = true;
            this.btnAddNewBorrowers.Appearance.Options.UseBorderColor = true;
            this.btnAddNewBorrowers.Appearance.Options.UseFont = true;
            this.btnAddNewBorrowers.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnAddNewBorrowers.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnAddNewBorrowers.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnAddNewBorrowers.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnAddNewBorrowers.AppearanceHovered.Options.UseBackColor = true;
            this.btnAddNewBorrowers.AppearanceHovered.Options.UseBorderColor = true;
            this.btnAddNewBorrowers.AppearanceHovered.Options.UseFont = true;
            this.btnAddNewBorrowers.AppearanceHovered.Options.UseForeColor = true;
            this.btnAddNewBorrowers.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnAddNewBorrowers.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnAddNewBorrowers.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnAddNewBorrowers.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnAddNewBorrowers.AppearancePressed.Options.UseBackColor = true;
            this.btnAddNewBorrowers.AppearancePressed.Options.UseBorderColor = true;
            this.btnAddNewBorrowers.AppearancePressed.Options.UseFont = true;
            this.btnAddNewBorrowers.AppearancePressed.Options.UseForeColor = true;
            this.btnAddNewBorrowers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddNewBorrowers.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnAddNewBorrowers.ImageOptions.Image")));
            this.btnAddNewBorrowers.Location = new System.Drawing.Point(109, 24);
            this.btnAddNewBorrowers.LookAndFeel.SkinName = "WXI";
            this.btnAddNewBorrowers.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnAddNewBorrowers.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnAddNewBorrowers.Name = "btnAddNewBorrowers";
            this.btnAddNewBorrowers.Size = new System.Drawing.Size(164, 70);
            this.btnAddNewBorrowers.TabIndex = 87;
            this.btnAddNewBorrowers.Text = "Add";
            this.btnAddNewBorrowers.Click += new System.EventHandler(this.btnAddNewBorrowers_Click);
            // 
            // panelControl1
            // 
            this.panelControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.panelControl1.Appearance.Options.UseBackColor = true;
            this.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl1.Controls.Add(this.lblBorrowersManagementTitle);
            this.panelControl1.Controls.Add(this.picAddNewBookIcon);
            this.panelControl1.Location = new System.Drawing.Point(12, 12);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1376, 154);
            this.panelControl1.TabIndex = 4;
            // 
            // lblBorrowersManagementTitle
            // 
            this.lblBorrowersManagementTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblBorrowersManagementTitle.Appearance.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblBorrowersManagementTitle.Appearance.ForeColor = System.Drawing.Color.Black;
            this.lblBorrowersManagementTitle.Appearance.Options.UseFont = true;
            this.lblBorrowersManagementTitle.Appearance.Options.UseForeColor = true;
            this.lblBorrowersManagementTitle.Location = new System.Drawing.Point(531, 53);
            this.lblBorrowersManagementTitle.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.lblBorrowersManagementTitle.Name = "lblBorrowersManagementTitle";
            this.lblBorrowersManagementTitle.Size = new System.Drawing.Size(398, 40);
            this.lblBorrowersManagementTitle.TabIndex = 73;
            this.lblBorrowersManagementTitle.Text = "Borrowers Management";
            // 
            // picAddNewBookIcon
            // 
            this.picAddNewBookIcon.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.picAddNewBookIcon.EditValue = ((object)(resources.GetObject("picAddNewBookIcon.EditValue")));
            this.picAddNewBookIcon.Location = new System.Drawing.Point(462, 44);
            this.picAddNewBookIcon.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.picAddNewBookIcon.Name = "picAddNewBookIcon";
            this.picAddNewBookIcon.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.picAddNewBookIcon.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 15F);
            this.picAddNewBookIcon.Properties.Appearance.Options.UseBackColor = true;
            this.picAddNewBookIcon.Properties.Appearance.Options.UseFont = true;
            this.picAddNewBookIcon.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.picAddNewBookIcon.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.picAddNewBookIcon.Size = new System.Drawing.Size(64, 64);
            this.picAddNewBookIcon.TabIndex = 74;
            // 
            // Root
            // 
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
            this.layoutControlItem1.Size = new System.Drawing.Size(1380, 158);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.panelControl2;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 158);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(1380, 139);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.panelControl3;
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 297);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(1380, 497);
            this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem3.TextVisible = false;
            // 
            // IssuesManagementForm
            // 
            this.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayoutStore = System.Windows.Forms.ImageLayout.Stretch;
            this.BackgroundImageStore = global::JnP_Library_Management_System.Properties.Resources.white_theme_background;
            this.ClientSize = new System.Drawing.Size(1400, 814);
            this.Controls.Add(this.layoutControl1);
            this.FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.None;
            this.Name = "IssuesManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IssuesManagementForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.IssuesManagementForm_FormClosed);
            this.Load += new System.EventHandler(this.IssuesManagementForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl3)).EndInit();
            this.panelControl3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcBorrowers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsBorrowers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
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
        private DevExpress.XtraEditors.PanelControl panelControl3;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraEditors.LabelControl lblBorrowersManagementTitle;
        private DevExpress.XtraEditors.PictureEdit picAddNewBookIcon;
        private DevExpress.XtraEditors.SimpleButton btnRefreshBorrowers;
        private DevExpress.XtraEditors.SimpleButton btnPreview;
        private DevExpress.XtraEditors.SimpleButton btnDeleteBorrowers;
        private DevExpress.XtraEditors.SimpleButton btnView;
        private DevExpress.XtraEditors.SimpleButton btnModifyBorrowers;
        private DevExpress.XtraEditors.SimpleButton btnAddNewBorrowers;
        private DevExpress.XtraGrid.GridControl gcBorrowers;
        private System.Windows.Forms.BindingSource bsBorrowers;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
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