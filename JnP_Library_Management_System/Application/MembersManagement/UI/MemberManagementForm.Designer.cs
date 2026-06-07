namespace JnP_Library_Management_System.MembersManagement.UI
{
    partial class MemberManagementForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MemberManagementForm));
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.panelControl3 = new DevExpress.XtraEditors.PanelControl();
            this.gcMembers = new DevExpress.XtraGrid.GridControl();
            this.memberDataBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colMemberID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMemberCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFullName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colICNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGender = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEmail = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPhoneNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAddress = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colJoinDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCreatedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUpdatedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.btnRefreshMember = new DevExpress.XtraEditors.SimpleButton();
            this.btnPreview = new DevExpress.XtraEditors.SimpleButton();
            this.btnDeleteMember = new DevExpress.XtraEditors.SimpleButton();
            this.btnView = new DevExpress.XtraEditors.SimpleButton();
            this.btnModifyMember = new DevExpress.XtraEditors.SimpleButton();
            this.btnAddNewMember = new DevExpress.XtraEditors.SimpleButton();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.lblManageMembersTitle = new DevExpress.XtraEditors.LabelControl();
            this.picAddNewBookIcon = new DevExpress.XtraEditors.PictureEdit();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl3)).BeginInit();
            this.panelControl3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcMembers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memberDataBindingSource)).BeginInit();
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
            this.layoutControl1.Margin = new System.Windows.Forms.Padding(4);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(1270, 423, 650, 400);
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
            this.panelControl3.Controls.Add(this.gcMembers);
            this.panelControl3.Location = new System.Drawing.Point(12, 331);
            this.panelControl3.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.panelControl3.Name = "panelControl3";
            this.panelControl3.Size = new System.Drawing.Size(1376, 471);
            this.panelControl3.TabIndex = 6;
            // 
            // gcMembers
            // 
            this.gcMembers.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.gcMembers.DataSource = this.memberDataBindingSource;
            this.gcMembers.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.gcMembers.Location = new System.Drawing.Point(1, 34);
            this.gcMembers.MainView = this.gridView1;
            this.gcMembers.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.gcMembers.Name = "gcMembers";
            this.gcMembers.Size = new System.Drawing.Size(1376, 436);
            this.gcMembers.TabIndex = 0;
            this.gcMembers.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colMemberID,
            this.colMemberCode,
            this.colFullName,
            this.colICNumber,
            this.colGender,
            this.colEmail,
            this.colPhoneNo,
            this.colAddress,
            this.colJoinDate,
            this.colCreatedAt,
            this.colStatus,
            this.colUpdatedAt});
            this.gridView1.GridControl = this.gcMembers;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            // 
            // colMemberID
            // 
            this.colMemberID.FieldName = "MemberID";
            this.colMemberID.MinWidth = 24;
            this.colMemberID.Name = "colMemberID";
            this.colMemberID.Visible = true;
            this.colMemberID.VisibleIndex = 0;
            this.colMemberID.Width = 94;
            // 
            // colMemberCode
            // 
            this.colMemberCode.FieldName = "MemberCode";
            this.colMemberCode.MinWidth = 24;
            this.colMemberCode.Name = "colMemberCode";
            this.colMemberCode.Visible = true;
            this.colMemberCode.VisibleIndex = 1;
            this.colMemberCode.Width = 94;
            // 
            // colFullName
            // 
            this.colFullName.FieldName = "FullName";
            this.colFullName.MinWidth = 24;
            this.colFullName.Name = "colFullName";
            this.colFullName.Visible = true;
            this.colFullName.VisibleIndex = 2;
            this.colFullName.Width = 94;
            // 
            // colICNumber
            // 
            this.colICNumber.FieldName = "ICNumber";
            this.colICNumber.MinWidth = 24;
            this.colICNumber.Name = "colICNumber";
            this.colICNumber.Visible = true;
            this.colICNumber.VisibleIndex = 3;
            this.colICNumber.Width = 94;
            // 
            // colGender
            // 
            this.colGender.FieldName = "Gender";
            this.colGender.MinWidth = 24;
            this.colGender.Name = "colGender";
            this.colGender.Visible = true;
            this.colGender.VisibleIndex = 4;
            this.colGender.Width = 94;
            // 
            // colEmail
            // 
            this.colEmail.FieldName = "Email";
            this.colEmail.MinWidth = 24;
            this.colEmail.Name = "colEmail";
            this.colEmail.Visible = true;
            this.colEmail.VisibleIndex = 5;
            this.colEmail.Width = 94;
            // 
            // colPhoneNo
            // 
            this.colPhoneNo.FieldName = "PhoneNo";
            this.colPhoneNo.MinWidth = 24;
            this.colPhoneNo.Name = "colPhoneNo";
            this.colPhoneNo.Visible = true;
            this.colPhoneNo.VisibleIndex = 6;
            this.colPhoneNo.Width = 94;
            // 
            // colAddress
            // 
            this.colAddress.FieldName = "Address";
            this.colAddress.MinWidth = 24;
            this.colAddress.Name = "colAddress";
            this.colAddress.Visible = true;
            this.colAddress.VisibleIndex = 7;
            this.colAddress.Width = 94;
            // 
            // colJoinDate
            // 
            this.colJoinDate.FieldName = "JoinDate";
            this.colJoinDate.MinWidth = 24;
            this.colJoinDate.Name = "colJoinDate";
            this.colJoinDate.Visible = true;
            this.colJoinDate.VisibleIndex = 8;
            this.colJoinDate.Width = 94;
            // 
            // colCreatedAt
            // 
            this.colCreatedAt.FieldName = "CreatedAt";
            this.colCreatedAt.MinWidth = 24;
            this.colCreatedAt.Name = "colCreatedAt";
            this.colCreatedAt.Visible = true;
            this.colCreatedAt.VisibleIndex = 9;
            this.colCreatedAt.Width = 94;
            // 
            // colStatus
            // 
            this.colStatus.FieldName = "Status";
            this.colStatus.MinWidth = 24;
            this.colStatus.Name = "colStatus";
            this.colStatus.Visible = true;
            this.colStatus.VisibleIndex = 10;
            this.colStatus.Width = 94;
            // 
            // colUpdatedAt
            // 
            this.colUpdatedAt.FieldName = "UpdatedAt";
            this.colUpdatedAt.MinWidth = 24;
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
            this.panelControl2.Controls.Add(this.btnRefreshMember);
            this.panelControl2.Controls.Add(this.btnPreview);
            this.panelControl2.Controls.Add(this.btnDeleteMember);
            this.panelControl2.Controls.Add(this.btnView);
            this.panelControl2.Controls.Add(this.btnModifyMember);
            this.panelControl2.Controls.Add(this.btnAddNewMember);
            this.panelControl2.Location = new System.Drawing.Point(12, 210);
            this.panelControl2.Margin = new System.Windows.Forms.Padding(4);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(1376, 117);
            this.panelControl2.TabIndex = 5;
            // 
            // btnRefreshMember
            // 
            this.btnRefreshMember.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnRefreshMember.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnRefreshMember.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnRefreshMember.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshMember.Appearance.Options.UseBackColor = true;
            this.btnRefreshMember.Appearance.Options.UseBorderColor = true;
            this.btnRefreshMember.Appearance.Options.UseFont = true;
            this.btnRefreshMember.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnRefreshMember.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnRefreshMember.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnRefreshMember.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnRefreshMember.AppearanceHovered.Options.UseBackColor = true;
            this.btnRefreshMember.AppearanceHovered.Options.UseBorderColor = true;
            this.btnRefreshMember.AppearanceHovered.Options.UseFont = true;
            this.btnRefreshMember.AppearanceHovered.Options.UseForeColor = true;
            this.btnRefreshMember.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnRefreshMember.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnRefreshMember.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnRefreshMember.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnRefreshMember.AppearancePressed.Options.UseBackColor = true;
            this.btnRefreshMember.AppearancePressed.Options.UseBorderColor = true;
            this.btnRefreshMember.AppearancePressed.Options.UseFont = true;
            this.btnRefreshMember.AppearancePressed.Options.UseForeColor = true;
            this.btnRefreshMember.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshMember.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnRefreshMember.ImageOptions.Image")));
            this.btnRefreshMember.Location = new System.Drawing.Point(1078, 24);
            this.btnRefreshMember.LookAndFeel.SkinName = "WXI";
            this.btnRefreshMember.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnRefreshMember.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnRefreshMember.Name = "btnRefreshMember";
            this.btnRefreshMember.Size = new System.Drawing.Size(164, 70);
            this.btnRefreshMember.TabIndex = 85;
            this.btnRefreshMember.Text = "Refresh";
            this.btnRefreshMember.Click += new System.EventHandler(this.btnRefreshMember_Click);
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
            this.btnPreview.Location = new System.Drawing.Point(682, 24);
            this.btnPreview.LookAndFeel.SkinName = "WXI";
            this.btnPreview.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnPreview.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(164, 70);
            this.btnPreview.TabIndex = 86;
            this.btnPreview.Text = "Preview";
            // 
            // btnDeleteMember
            // 
            this.btnDeleteMember.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnDeleteMember.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnDeleteMember.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnDeleteMember.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteMember.Appearance.Options.UseBackColor = true;
            this.btnDeleteMember.Appearance.Options.UseBorderColor = true;
            this.btnDeleteMember.Appearance.Options.UseFont = true;
            this.btnDeleteMember.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnDeleteMember.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnDeleteMember.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnDeleteMember.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnDeleteMember.AppearanceHovered.Options.UseBackColor = true;
            this.btnDeleteMember.AppearanceHovered.Options.UseBorderColor = true;
            this.btnDeleteMember.AppearanceHovered.Options.UseFont = true;
            this.btnDeleteMember.AppearanceHovered.Options.UseForeColor = true;
            this.btnDeleteMember.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnDeleteMember.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnDeleteMember.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnDeleteMember.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnDeleteMember.AppearancePressed.Options.UseBackColor = true;
            this.btnDeleteMember.AppearancePressed.Options.UseBorderColor = true;
            this.btnDeleteMember.AppearancePressed.Options.UseFont = true;
            this.btnDeleteMember.AppearancePressed.Options.UseForeColor = true;
            this.btnDeleteMember.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteMember.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnDeleteMember.ImageOptions.Image")));
            this.btnDeleteMember.Location = new System.Drawing.Point(876, 24);
            this.btnDeleteMember.LookAndFeel.SkinName = "WXI";
            this.btnDeleteMember.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnDeleteMember.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnDeleteMember.Name = "btnDeleteMember";
            this.btnDeleteMember.Size = new System.Drawing.Size(164, 70);
            this.btnDeleteMember.TabIndex = 84;
            this.btnDeleteMember.Text = "Delete";
            this.btnDeleteMember.Click += new System.EventHandler(this.btnDeleteMember_Click);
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
            this.btnView.Location = new System.Drawing.Point(483, 24);
            this.btnView.LookAndFeel.SkinName = "WXI";
            this.btnView.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnView.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(164, 70);
            this.btnView.TabIndex = 82;
            this.btnView.Text = "View";
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnModifyMember
            // 
            this.btnModifyMember.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnModifyMember.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnModifyMember.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnModifyMember.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifyMember.Appearance.Options.UseBackColor = true;
            this.btnModifyMember.Appearance.Options.UseBorderColor = true;
            this.btnModifyMember.Appearance.Options.UseFont = true;
            this.btnModifyMember.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnModifyMember.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnModifyMember.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnModifyMember.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnModifyMember.AppearanceHovered.Options.UseBackColor = true;
            this.btnModifyMember.AppearanceHovered.Options.UseBorderColor = true;
            this.btnModifyMember.AppearanceHovered.Options.UseFont = true;
            this.btnModifyMember.AppearanceHovered.Options.UseForeColor = true;
            this.btnModifyMember.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnModifyMember.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnModifyMember.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnModifyMember.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnModifyMember.AppearancePressed.Options.UseBackColor = true;
            this.btnModifyMember.AppearancePressed.Options.UseBorderColor = true;
            this.btnModifyMember.AppearancePressed.Options.UseFont = true;
            this.btnModifyMember.AppearancePressed.Options.UseForeColor = true;
            this.btnModifyMember.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModifyMember.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnModifyMember.ImageOptions.Image")));
            this.btnModifyMember.Location = new System.Drawing.Point(297, 24);
            this.btnModifyMember.LookAndFeel.SkinName = "WXI";
            this.btnModifyMember.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnModifyMember.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnModifyMember.Name = "btnModifyMember";
            this.btnModifyMember.Size = new System.Drawing.Size(164, 70);
            this.btnModifyMember.TabIndex = 81;
            this.btnModifyMember.Text = "Modify";
            this.btnModifyMember.Click += new System.EventHandler(this.btnModifyMember_Click);
            // 
            // btnAddNewMember
            // 
            this.btnAddNewMember.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnAddNewMember.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnAddNewMember.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnAddNewMember.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNewMember.Appearance.Options.UseBackColor = true;
            this.btnAddNewMember.Appearance.Options.UseBorderColor = true;
            this.btnAddNewMember.Appearance.Options.UseFont = true;
            this.btnAddNewMember.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnAddNewMember.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnAddNewMember.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnAddNewMember.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnAddNewMember.AppearanceHovered.Options.UseBackColor = true;
            this.btnAddNewMember.AppearanceHovered.Options.UseBorderColor = true;
            this.btnAddNewMember.AppearanceHovered.Options.UseFont = true;
            this.btnAddNewMember.AppearanceHovered.Options.UseForeColor = true;
            this.btnAddNewMember.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnAddNewMember.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnAddNewMember.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnAddNewMember.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnAddNewMember.AppearancePressed.Options.UseBackColor = true;
            this.btnAddNewMember.AppearancePressed.Options.UseBorderColor = true;
            this.btnAddNewMember.AppearancePressed.Options.UseFont = true;
            this.btnAddNewMember.AppearancePressed.Options.UseForeColor = true;
            this.btnAddNewMember.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddNewMember.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnAddNewMember.ImageOptions.Image")));
            this.btnAddNewMember.Location = new System.Drawing.Point(104, 24);
            this.btnAddNewMember.LookAndFeel.SkinName = "WXI";
            this.btnAddNewMember.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnAddNewMember.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnAddNewMember.Name = "btnAddNewMember";
            this.btnAddNewMember.Size = new System.Drawing.Size(164, 70);
            this.btnAddNewMember.TabIndex = 80;
            this.btnAddNewMember.Text = "Add";
            this.btnAddNewMember.Click += new System.EventHandler(this.btnAddNewMember_Click);
            // 
            // panelControl1
            // 
            this.panelControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.panelControl1.Appearance.Options.UseBackColor = true;
            this.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl1.Controls.Add(this.lblManageMembersTitle);
            this.panelControl1.Controls.Add(this.picAddNewBookIcon);
            this.panelControl1.Location = new System.Drawing.Point(12, 12);
            this.panelControl1.Margin = new System.Windows.Forms.Padding(4);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1376, 194);
            this.panelControl1.TabIndex = 4;
            // 
            // lblManageMembersTitle
            // 
            this.lblManageMembersTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblManageMembersTitle.Appearance.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblManageMembersTitle.Appearance.ForeColor = System.Drawing.Color.Black;
            this.lblManageMembersTitle.Appearance.Options.UseFont = true;
            this.lblManageMembersTitle.Appearance.Options.UseForeColor = true;
            this.lblManageMembersTitle.Location = new System.Drawing.Point(502, 69);
            this.lblManageMembersTitle.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.lblManageMembersTitle.Name = "lblManageMembersTitle";
            this.lblManageMembersTitle.Size = new System.Drawing.Size(379, 40);
            this.lblManageMembersTitle.TabIndex = 71;
            this.lblManageMembersTitle.Text = "Members Management";
            // 
            // picAddNewBookIcon
            // 
            this.picAddNewBookIcon.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.picAddNewBookIcon.EditValue = ((object)(resources.GetObject("picAddNewBookIcon.EditValue")));
            this.picAddNewBookIcon.Location = new System.Drawing.Point(437, 59);
            this.picAddNewBookIcon.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.picAddNewBookIcon.Name = "picAddNewBookIcon";
            this.picAddNewBookIcon.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.picAddNewBookIcon.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 15F);
            this.picAddNewBookIcon.Properties.Appearance.Options.UseBackColor = true;
            this.picAddNewBookIcon.Properties.Appearance.Options.UseFont = true;
            this.picAddNewBookIcon.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.picAddNewBookIcon.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.picAddNewBookIcon.Size = new System.Drawing.Size(74, 69);
            this.picAddNewBookIcon.TabIndex = 72;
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
            this.layoutControlItem1.Size = new System.Drawing.Size(1380, 198);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.panelControl2;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 198);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(1380, 121);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.panelControl3;
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 319);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(1380, 475);
            this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem3.TextVisible = false;
            // 
            // MemberManagementForm
            // 
            this.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayoutStore = System.Windows.Forms.ImageLayout.Stretch;
            this.BackgroundImageStore = global::JnP_Library_Management_System.Properties.Resources.white_theme_background;
            this.ClientSize = new System.Drawing.Size(1400, 814);
            this.Controls.Add(this.layoutControl1);
            this.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.Name = "MemberManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MemberManagementForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MemberManagementForm_FormClosed);
            this.Load += new System.EventHandler(this.MemberManagementForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl3)).EndInit();
            this.panelControl3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcMembers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memberDataBindingSource)).EndInit();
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
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraEditors.LabelControl lblManageMembersTitle;
        private DevExpress.XtraEditors.PictureEdit picAddNewBookIcon;
        private DevExpress.XtraEditors.SimpleButton btnRefreshMember;
        private DevExpress.XtraEditors.SimpleButton btnPreview;
        private DevExpress.XtraEditors.SimpleButton btnDeleteMember;
        private DevExpress.XtraEditors.SimpleButton btnView;
        private DevExpress.XtraEditors.SimpleButton btnModifyMember;
        private DevExpress.XtraEditors.SimpleButton btnAddNewMember;
        private DevExpress.XtraEditors.PanelControl panelControl3;
        private DevExpress.XtraGrid.GridControl gcMembers;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private System.Windows.Forms.BindingSource memberDataBindingSource;
        private DevExpress.XtraGrid.Columns.GridColumn colMemberID;
        private DevExpress.XtraGrid.Columns.GridColumn colMemberCode;
        private DevExpress.XtraGrid.Columns.GridColumn colFullName;
        private DevExpress.XtraGrid.Columns.GridColumn colICNumber;
        private DevExpress.XtraGrid.Columns.GridColumn colGender;
        private DevExpress.XtraGrid.Columns.GridColumn colEmail;
        private DevExpress.XtraGrid.Columns.GridColumn colPhoneNo;
        private DevExpress.XtraGrid.Columns.GridColumn colAddress;
        private DevExpress.XtraGrid.Columns.GridColumn colJoinDate;
        private DevExpress.XtraGrid.Columns.GridColumn colCreatedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colStatus;
        private DevExpress.XtraGrid.Columns.GridColumn colUpdatedAt;
    }
}