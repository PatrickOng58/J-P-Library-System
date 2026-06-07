namespace JnP_Library_Management_System.BooksManagement.UI
{
    partial class BookManagementForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BookManagementForm));
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.panelControl4 = new DevExpress.XtraEditors.PanelControl();
            this.btnRefreshBook = new DevExpress.XtraEditors.SimpleButton();
            this.btnPreview = new DevExpress.XtraEditors.SimpleButton();
            this.btnDeleteBook = new DevExpress.XtraEditors.SimpleButton();
            this.btnView = new DevExpress.XtraEditors.SimpleButton();
            this.btnModifyBook = new DevExpress.XtraEditors.SimpleButton();
            this.btnAddNewBook = new DevExpress.XtraEditors.SimpleButton();
            this.panelControl3 = new DevExpress.XtraEditors.PanelControl();
            this.gcBooks = new DevExpress.XtraGrid.GridControl();
            this.bsBooks = new System.Windows.Forms.BindingSource(this.components);
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colBookID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colISBN = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTitle = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAuthor = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPublisher = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPublishedYear = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCategory = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLanguage = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTotalCopies = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAvailableCopies = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLocation = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCreatedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUpdatedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.lblManageBookTitle = new DevExpress.XtraEditors.LabelControl();
            this.picAddNewBookIcon = new DevExpress.XtraEditors.PictureEdit();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl4)).BeginInit();
            this.panelControl4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl3)).BeginInit();
            this.panelControl3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcBooks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsBooks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAddNewBookIcon.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.panelControl4);
            this.layoutControl1.Controls.Add(this.panelControl3);
            this.layoutControl1.Controls.Add(this.panelControl2);
            this.layoutControl1.Controls.Add(this.panelControl1);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Margin = new System.Windows.Forms.Padding(4);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.Root;
            this.layoutControl1.Size = new System.Drawing.Size(1400, 814);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // panelControl4
            // 
            this.panelControl4.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.panelControl4.Appearance.Options.UseBackColor = true;
            this.panelControl4.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl4.Controls.Add(this.btnRefreshBook);
            this.panelControl4.Controls.Add(this.btnPreview);
            this.panelControl4.Controls.Add(this.btnDeleteBook);
            this.panelControl4.Controls.Add(this.btnView);
            this.panelControl4.Controls.Add(this.btnModifyBook);
            this.panelControl4.Controls.Add(this.btnAddNewBook);
            this.panelControl4.Location = new System.Drawing.Point(12, 195);
            this.panelControl4.Margin = new System.Windows.Forms.Padding(4);
            this.panelControl4.Name = "panelControl4";
            this.panelControl4.Size = new System.Drawing.Size(1376, 124);
            this.panelControl4.TabIndex = 6;
            // 
            // btnRefreshBook
            // 
            this.btnRefreshBook.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnRefreshBook.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnRefreshBook.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnRefreshBook.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshBook.Appearance.Options.UseBackColor = true;
            this.btnRefreshBook.Appearance.Options.UseBorderColor = true;
            this.btnRefreshBook.Appearance.Options.UseFont = true;
            this.btnRefreshBook.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnRefreshBook.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnRefreshBook.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnRefreshBook.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnRefreshBook.AppearanceHovered.Options.UseBackColor = true;
            this.btnRefreshBook.AppearanceHovered.Options.UseBorderColor = true;
            this.btnRefreshBook.AppearanceHovered.Options.UseFont = true;
            this.btnRefreshBook.AppearanceHovered.Options.UseForeColor = true;
            this.btnRefreshBook.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnRefreshBook.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnRefreshBook.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnRefreshBook.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnRefreshBook.AppearancePressed.Options.UseBackColor = true;
            this.btnRefreshBook.AppearancePressed.Options.UseBorderColor = true;
            this.btnRefreshBook.AppearancePressed.Options.UseFont = true;
            this.btnRefreshBook.AppearancePressed.Options.UseForeColor = true;
            this.btnRefreshBook.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshBook.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnRefreshBook.ImageOptions.Image")));
            this.btnRefreshBook.Location = new System.Drawing.Point(1067, 27);
            this.btnRefreshBook.LookAndFeel.SkinName = "WXI";
            this.btnRefreshBook.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnRefreshBook.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnRefreshBook.Name = "btnRefreshBook";
            this.btnRefreshBook.Size = new System.Drawing.Size(164, 70);
            this.btnRefreshBook.TabIndex = 79;
            this.btnRefreshBook.Text = "Refresh";
            this.btnRefreshBook.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnPreview
            // 
            this.btnPreview.Anchor = System.Windows.Forms.AnchorStyles.Top;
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
            this.btnPreview.Location = new System.Drawing.Point(684, 27);
            this.btnPreview.LookAndFeel.SkinName = "WXI";
            this.btnPreview.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnPreview.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(164, 70);
            this.btnPreview.TabIndex = 79;
            this.btnPreview.Text = "Preview";
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // btnDeleteBook
            // 
            this.btnDeleteBook.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnDeleteBook.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnDeleteBook.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnDeleteBook.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteBook.Appearance.Options.UseBackColor = true;
            this.btnDeleteBook.Appearance.Options.UseBorderColor = true;
            this.btnDeleteBook.Appearance.Options.UseFont = true;
            this.btnDeleteBook.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnDeleteBook.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnDeleteBook.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnDeleteBook.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnDeleteBook.AppearanceHovered.Options.UseBackColor = true;
            this.btnDeleteBook.AppearanceHovered.Options.UseBorderColor = true;
            this.btnDeleteBook.AppearanceHovered.Options.UseFont = true;
            this.btnDeleteBook.AppearanceHovered.Options.UseForeColor = true;
            this.btnDeleteBook.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnDeleteBook.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnDeleteBook.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnDeleteBook.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnDeleteBook.AppearancePressed.Options.UseBackColor = true;
            this.btnDeleteBook.AppearancePressed.Options.UseBorderColor = true;
            this.btnDeleteBook.AppearancePressed.Options.UseFont = true;
            this.btnDeleteBook.AppearancePressed.Options.UseForeColor = true;
            this.btnDeleteBook.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteBook.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnDeleteBook.ImageOptions.Image")));
            this.btnDeleteBook.Location = new System.Drawing.Point(877, 27);
            this.btnDeleteBook.LookAndFeel.SkinName = "WXI";
            this.btnDeleteBook.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnDeleteBook.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnDeleteBook.Name = "btnDeleteBook";
            this.btnDeleteBook.Size = new System.Drawing.Size(164, 70);
            this.btnDeleteBook.TabIndex = 78;
            this.btnDeleteBook.Text = "Delete";
            this.btnDeleteBook.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnView
            // 
            this.btnView.Anchor = System.Windows.Forms.AnchorStyles.Top;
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
            this.btnView.Location = new System.Drawing.Point(501, 27);
            this.btnView.LookAndFeel.SkinName = "WXI";
            this.btnView.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnView.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(164, 70);
            this.btnView.TabIndex = 76;
            this.btnView.Text = "View";
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnModifyBook
            // 
            this.btnModifyBook.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnModifyBook.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnModifyBook.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnModifyBook.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifyBook.Appearance.Options.UseBackColor = true;
            this.btnModifyBook.Appearance.Options.UseBorderColor = true;
            this.btnModifyBook.Appearance.Options.UseFont = true;
            this.btnModifyBook.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnModifyBook.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnModifyBook.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnModifyBook.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnModifyBook.AppearanceHovered.Options.UseBackColor = true;
            this.btnModifyBook.AppearanceHovered.Options.UseBorderColor = true;
            this.btnModifyBook.AppearanceHovered.Options.UseFont = true;
            this.btnModifyBook.AppearanceHovered.Options.UseForeColor = true;
            this.btnModifyBook.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnModifyBook.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnModifyBook.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnModifyBook.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnModifyBook.AppearancePressed.Options.UseBackColor = true;
            this.btnModifyBook.AppearancePressed.Options.UseBorderColor = true;
            this.btnModifyBook.AppearancePressed.Options.UseFont = true;
            this.btnModifyBook.AppearancePressed.Options.UseForeColor = true;
            this.btnModifyBook.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModifyBook.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnModifyBook.ImageOptions.Image")));
            this.btnModifyBook.Location = new System.Drawing.Point(316, 27);
            this.btnModifyBook.LookAndFeel.SkinName = "WXI";
            this.btnModifyBook.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnModifyBook.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnModifyBook.Name = "btnModifyBook";
            this.btnModifyBook.Size = new System.Drawing.Size(164, 70);
            this.btnModifyBook.TabIndex = 75;
            this.btnModifyBook.Text = "Modify";
            this.btnModifyBook.Click += new System.EventHandler(this.btnModifyBooks_Click);
            // 
            // btnAddNewBook
            // 
            this.btnAddNewBook.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnAddNewBook.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnAddNewBook.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnAddNewBook.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNewBook.Appearance.Options.UseBackColor = true;
            this.btnAddNewBook.Appearance.Options.UseBorderColor = true;
            this.btnAddNewBook.Appearance.Options.UseFont = true;
            this.btnAddNewBook.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnAddNewBook.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnAddNewBook.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnAddNewBook.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnAddNewBook.AppearanceHovered.Options.UseBackColor = true;
            this.btnAddNewBook.AppearanceHovered.Options.UseBorderColor = true;
            this.btnAddNewBook.AppearanceHovered.Options.UseFont = true;
            this.btnAddNewBook.AppearanceHovered.Options.UseForeColor = true;
            this.btnAddNewBook.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnAddNewBook.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnAddNewBook.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnAddNewBook.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnAddNewBook.AppearancePressed.Options.UseBackColor = true;
            this.btnAddNewBook.AppearancePressed.Options.UseBorderColor = true;
            this.btnAddNewBook.AppearancePressed.Options.UseFont = true;
            this.btnAddNewBook.AppearancePressed.Options.UseForeColor = true;
            this.btnAddNewBook.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddNewBook.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnAddNewBook.ImageOptions.Image")));
            this.btnAddNewBook.Location = new System.Drawing.Point(123, 27);
            this.btnAddNewBook.LookAndFeel.SkinName = "WXI";
            this.btnAddNewBook.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnAddNewBook.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnAddNewBook.Name = "btnAddNewBook";
            this.btnAddNewBook.Size = new System.Drawing.Size(164, 70);
            this.btnAddNewBook.TabIndex = 73;
            this.btnAddNewBook.Text = "Add";
            this.btnAddNewBook.Click += new System.EventHandler(this.btnAddNewBook_Click);
            // 
            // panelControl3
            // 
            this.panelControl3.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.panelControl3.Appearance.Options.UseBackColor = true;
            this.panelControl3.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl3.Controls.Add(this.gcBooks);
            this.panelControl3.Location = new System.Drawing.Point(12, 323);
            this.panelControl3.Margin = new System.Windows.Forms.Padding(4);
            this.panelControl3.Name = "panelControl3";
            this.panelControl3.Size = new System.Drawing.Size(1376, 479);
            this.panelControl3.TabIndex = 5;
            // 
            // gcBooks
            // 
            this.gcBooks.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.gcBooks.DataSource = this.bsBooks;
            this.gcBooks.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4);
            this.gcBooks.Location = new System.Drawing.Point(4, 36);
            this.gcBooks.MainView = this.gridView1;
            this.gcBooks.Margin = new System.Windows.Forms.Padding(4);
            this.gcBooks.Name = "gcBooks";
            this.gcBooks.Size = new System.Drawing.Size(1372, 439);
            this.gcBooks.TabIndex = 0;
            this.gcBooks.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // bsBooks
            // 
            this.bsBooks.DataSource = typeof(JnP_Library_Management_System.BooksManagement.Model.Book);
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colBookID,
            this.colISBN,
            this.colTitle,
            this.colAuthor,
            this.colPublisher,
            this.colPublishedYear,
            this.colCategory,
            this.colLanguage,
            this.colTotalCopies,
            this.colAvailableCopies,
            this.colLocation,
            this.colCreatedAt,
            this.colUpdatedAt});
            this.gridView1.DetailHeight = 431;
            this.gridView1.GridControl = this.gcBooks;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsEditForm.PopupEditFormWidth = 933;
            // 
            // colBookID
            // 
            this.colBookID.FieldName = "BookID";
            this.colBookID.MinWidth = 23;
            this.colBookID.Name = "colBookID";
            this.colBookID.Visible = true;
            this.colBookID.VisibleIndex = 0;
            this.colBookID.Width = 87;
            // 
            // colISBN
            // 
            this.colISBN.FieldName = "ISBN";
            this.colISBN.MinWidth = 23;
            this.colISBN.Name = "colISBN";
            this.colISBN.Visible = true;
            this.colISBN.VisibleIndex = 1;
            this.colISBN.Width = 87;
            // 
            // colTitle
            // 
            this.colTitle.FieldName = "Title";
            this.colTitle.MinWidth = 23;
            this.colTitle.Name = "colTitle";
            this.colTitle.Visible = true;
            this.colTitle.VisibleIndex = 2;
            this.colTitle.Width = 87;
            // 
            // colAuthor
            // 
            this.colAuthor.FieldName = "Author";
            this.colAuthor.MinWidth = 23;
            this.colAuthor.Name = "colAuthor";
            this.colAuthor.Visible = true;
            this.colAuthor.VisibleIndex = 3;
            this.colAuthor.Width = 87;
            // 
            // colPublisher
            // 
            this.colPublisher.FieldName = "Publisher";
            this.colPublisher.MinWidth = 23;
            this.colPublisher.Name = "colPublisher";
            this.colPublisher.Visible = true;
            this.colPublisher.VisibleIndex = 4;
            this.colPublisher.Width = 87;
            // 
            // colPublishedYear
            // 
            this.colPublishedYear.FieldName = "PublishedYear";
            this.colPublishedYear.MinWidth = 23;
            this.colPublishedYear.Name = "colPublishedYear";
            this.colPublishedYear.Visible = true;
            this.colPublishedYear.VisibleIndex = 5;
            this.colPublishedYear.Width = 87;
            // 
            // colCategory
            // 
            this.colCategory.FieldName = "Category";
            this.colCategory.MinWidth = 23;
            this.colCategory.Name = "colCategory";
            this.colCategory.Visible = true;
            this.colCategory.VisibleIndex = 6;
            this.colCategory.Width = 87;
            // 
            // colLanguage
            // 
            this.colLanguage.FieldName = "Language";
            this.colLanguage.MinWidth = 23;
            this.colLanguage.Name = "colLanguage";
            this.colLanguage.Visible = true;
            this.colLanguage.VisibleIndex = 7;
            this.colLanguage.Width = 87;
            // 
            // colTotalCopies
            // 
            this.colTotalCopies.FieldName = "TotalCopies";
            this.colTotalCopies.MinWidth = 23;
            this.colTotalCopies.Name = "colTotalCopies";
            this.colTotalCopies.Visible = true;
            this.colTotalCopies.VisibleIndex = 8;
            this.colTotalCopies.Width = 87;
            // 
            // colAvailableCopies
            // 
            this.colAvailableCopies.FieldName = "AvailableCopies";
            this.colAvailableCopies.MinWidth = 23;
            this.colAvailableCopies.Name = "colAvailableCopies";
            this.colAvailableCopies.Visible = true;
            this.colAvailableCopies.VisibleIndex = 9;
            this.colAvailableCopies.Width = 87;
            // 
            // colLocation
            // 
            this.colLocation.FieldName = "Location";
            this.colLocation.MinWidth = 23;
            this.colLocation.Name = "colLocation";
            this.colLocation.Visible = true;
            this.colLocation.VisibleIndex = 10;
            this.colLocation.Width = 87;
            // 
            // colCreatedAt
            // 
            this.colCreatedAt.FieldName = "CreatedAt";
            this.colCreatedAt.MinWidth = 23;
            this.colCreatedAt.Name = "colCreatedAt";
            this.colCreatedAt.Visible = true;
            this.colCreatedAt.VisibleIndex = 11;
            this.colCreatedAt.Width = 87;
            // 
            // colUpdatedAt
            // 
            this.colUpdatedAt.FieldName = "UpdatedAt";
            this.colUpdatedAt.MinWidth = 23;
            this.colUpdatedAt.Name = "colUpdatedAt";
            this.colUpdatedAt.Visible = true;
            this.colUpdatedAt.VisibleIndex = 12;
            this.colUpdatedAt.Width = 87;
            // 
            // panelControl2
            // 
            this.panelControl2.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.panelControl2.Appearance.Options.UseBackColor = true;
            this.panelControl2.Location = new System.Drawing.Point(12, 189);
            this.panelControl2.Margin = new System.Windows.Forms.Padding(4);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(1376, 2);
            this.panelControl2.TabIndex = 0;
            // 
            // panelControl1
            // 
            this.panelControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.panelControl1.Appearance.Options.UseBackColor = true;
            this.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl1.Controls.Add(this.lblManageBookTitle);
            this.panelControl1.Controls.Add(this.picAddNewBookIcon);
            this.panelControl1.Location = new System.Drawing.Point(12, 12);
            this.panelControl1.Margin = new System.Windows.Forms.Padding(4);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1376, 173);
            this.panelControl1.TabIndex = 4;
            // 
            // lblManageBookTitle
            // 
            this.lblManageBookTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblManageBookTitle.Appearance.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblManageBookTitle.Appearance.ForeColor = System.Drawing.Color.Black;
            this.lblManageBookTitle.Appearance.Options.UseFont = true;
            this.lblManageBookTitle.Appearance.Options.UseForeColor = true;
            this.lblManageBookTitle.Location = new System.Drawing.Point(548, 60);
            this.lblManageBookTitle.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.lblManageBookTitle.Name = "lblManageBookTitle";
            this.lblManageBookTitle.Size = new System.Drawing.Size(310, 40);
            this.lblManageBookTitle.TabIndex = 69;
            this.lblManageBookTitle.Text = "Book Management";
            // 
            // picAddNewBookIcon
            // 
            this.picAddNewBookIcon.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.picAddNewBookIcon.EditValue = ((object)(resources.GetObject("picAddNewBookIcon.EditValue")));
            this.picAddNewBookIcon.Location = new System.Drawing.Point(481, 50);
            this.picAddNewBookIcon.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.picAddNewBookIcon.Name = "picAddNewBookIcon";
            this.picAddNewBookIcon.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.picAddNewBookIcon.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 15F);
            this.picAddNewBookIcon.Properties.Appearance.Options.UseBackColor = true;
            this.picAddNewBookIcon.Properties.Appearance.Options.UseFont = true;
            this.picAddNewBookIcon.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.picAddNewBookIcon.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.picAddNewBookIcon.Size = new System.Drawing.Size(74, 69);
            this.picAddNewBookIcon.TabIndex = 70;
            // 
            // Root
            // 
            this.Root.BackgroundImageOptions.Image = global::JnP_Library_Management_System.Properties.Resources.white_theme_background;
            this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.Root.GroupBordersVisible = false;
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.layoutControlItem2,
            this.layoutControlItem3,
            this.layoutControlItem4});
            this.Root.Name = "Root";
            this.Root.Size = new System.Drawing.Size(1400, 814);
            this.Root.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.AppearanceItemCaption.BackColor = System.Drawing.Color.Transparent;
            this.layoutControlItem1.AppearanceItemCaption.Options.UseBackColor = true;
            this.layoutControlItem1.Control = this.panelControl1;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1380, 177);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.panelControl2;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 177);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(1380, 6);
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
            // layoutControlItem4
            // 
            this.layoutControlItem4.AppearanceItemCaption.BackColor = System.Drawing.Color.Transparent;
            this.layoutControlItem4.AppearanceItemCaption.Options.UseBackColor = true;
            this.layoutControlItem4.AppearanceItemCaptionDisabled.BackColor = System.Drawing.Color.Transparent;
            this.layoutControlItem4.AppearanceItemCaptionDisabled.Options.UseBackColor = true;
            this.layoutControlItem4.Control = this.panelControl4;
            this.layoutControlItem4.Location = new System.Drawing.Point(0, 183);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.Size = new System.Drawing.Size(1380, 128);
            this.layoutControlItem4.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem4.TextVisible = false;
            // 
            // BookManagementForm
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
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "BookManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BookManagementForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.BookManagementForm_FormClosed);
            this.Load += new System.EventHandler(this.BookManagementForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl4)).EndInit();
            this.panelControl4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl3)).EndInit();
            this.panelControl3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcBooks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsBooks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAddNewBookIcon.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.PanelControl panelControl4;
        private DevExpress.XtraEditors.PanelControl panelControl3;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraEditors.LabelControl lblManageBookTitle;
        private DevExpress.XtraEditors.PictureEdit picAddNewBookIcon;
        private DevExpress.XtraGrid.GridControl gcBooks;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.SimpleButton btnDeleteBook;
        private DevExpress.XtraEditors.SimpleButton btnView;
        private DevExpress.XtraEditors.SimpleButton btnModifyBook;
        private DevExpress.XtraEditors.SimpleButton btnAddNewBook;
        private DevExpress.XtraEditors.SimpleButton btnRefreshBook;
        private DevExpress.XtraEditors.SimpleButton btnPreview;
        private System.Windows.Forms.BindingSource bsBooks;
        private DevExpress.XtraGrid.Columns.GridColumn colBookID;
        private DevExpress.XtraGrid.Columns.GridColumn colISBN;
        private DevExpress.XtraGrid.Columns.GridColumn colTitle;
        private DevExpress.XtraGrid.Columns.GridColumn colAuthor;
        private DevExpress.XtraGrid.Columns.GridColumn colPublisher;
        private DevExpress.XtraGrid.Columns.GridColumn colPublishedYear;
        private DevExpress.XtraGrid.Columns.GridColumn colCategory;
        private DevExpress.XtraGrid.Columns.GridColumn colLanguage;
        private DevExpress.XtraGrid.Columns.GridColumn colTotalCopies;
        private DevExpress.XtraGrid.Columns.GridColumn colAvailableCopies;
        private DevExpress.XtraGrid.Columns.GridColumn colLocation;
        private DevExpress.XtraGrid.Columns.GridColumn colCreatedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colUpdatedAt;
    }
}