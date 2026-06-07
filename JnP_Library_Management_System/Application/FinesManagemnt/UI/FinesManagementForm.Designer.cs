namespace JnP_Library_Management_System.FinesManagemnt
{
    partial class FinesManagementForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FinesManagementForm));
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.panelControl3 = new DevExpress.XtraEditors.PanelControl();
            this.gcFines = new DevExpress.XtraGrid.GridControl();
            this.bsFines = new System.Windows.Forms.BindingSource(this.components);
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colFineID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIssueID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMemberCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFineType = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPenaltyDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIsPaid = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colRemarks = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPaymentDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.btnRefreshFines = new DevExpress.XtraEditors.SimpleButton();
            this.btnDeleteFines = new DevExpress.XtraEditors.SimpleButton();
            this.btnViewFines = new DevExpress.XtraEditors.SimpleButton();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.lblFinesManagementTitle = new DevExpress.XtraEditors.LabelControl();
            this.picAddNewBookIcon = new DevExpress.XtraEditors.PictureEdit();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl3)).BeginInit();
            this.panelControl3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcFines)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsFines)).BeginInit();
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
            this.panelControl3.Controls.Add(this.gcFines);
            this.panelControl3.Location = new System.Drawing.Point(12, 314);
            this.panelControl3.Name = "panelControl3";
            this.panelControl3.Size = new System.Drawing.Size(1376, 488);
            this.panelControl3.TabIndex = 6;
            // 
            // gcFines
            // 
            this.gcFines.DataSource = this.bsFines;
            this.gcFines.Location = new System.Drawing.Point(20, 22);
            this.gcFines.MainView = this.gridView1;
            this.gcFines.Name = "gcFines";
            this.gcFines.Size = new System.Drawing.Size(1336, 448);
            this.gcFines.TabIndex = 0;
            this.gcFines.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // bsFines
            // 
            this.bsFines.DataSource = typeof(JnP_Library_Management_System.FinesManagemnt.Entities.Fine);
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colFineID,
            this.colIssueID,
            this.colMemberCode,
            this.colFineType,
            this.colAmount,
            this.colPenaltyDate,
            this.colIsPaid,
            this.colRemarks,
            this.colPaymentDate});
            this.gridView1.GridControl = this.gcFines;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            // 
            // colFineID
            // 
            this.colFineID.FieldName = "FineID";
            this.colFineID.MinWidth = 25;
            this.colFineID.Name = "colFineID";
            this.colFineID.Visible = true;
            this.colFineID.VisibleIndex = 0;
            this.colFineID.Width = 94;
            // 
            // colIssueID
            // 
            this.colIssueID.FieldName = "IssueID";
            this.colIssueID.MinWidth = 25;
            this.colIssueID.Name = "colIssueID";
            this.colIssueID.Visible = true;
            this.colIssueID.VisibleIndex = 1;
            this.colIssueID.Width = 94;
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
            // colFineType
            // 
            this.colFineType.FieldName = "FineType";
            this.colFineType.MinWidth = 25;
            this.colFineType.Name = "colFineType";
            this.colFineType.Visible = true;
            this.colFineType.VisibleIndex = 3;
            this.colFineType.Width = 94;
            // 
            // colAmount
            // 
            this.colAmount.FieldName = "Amount";
            this.colAmount.MinWidth = 25;
            this.colAmount.Name = "colAmount";
            this.colAmount.Visible = true;
            this.colAmount.VisibleIndex = 4;
            this.colAmount.Width = 94;
            // 
            // colPenaltyDate
            // 
            this.colPenaltyDate.FieldName = "PenaltyDate";
            this.colPenaltyDate.MinWidth = 25;
            this.colPenaltyDate.Name = "colPenaltyDate";
            this.colPenaltyDate.Visible = true;
            this.colPenaltyDate.VisibleIndex = 5;
            this.colPenaltyDate.Width = 94;
            // 
            // colIsPaid
            // 
            this.colIsPaid.FieldName = "IsPaid";
            this.colIsPaid.MinWidth = 25;
            this.colIsPaid.Name = "colIsPaid";
            this.colIsPaid.Visible = true;
            this.colIsPaid.VisibleIndex = 6;
            this.colIsPaid.Width = 94;
            // 
            // colRemarks
            // 
            this.colRemarks.FieldName = "Remarks";
            this.colRemarks.MinWidth = 25;
            this.colRemarks.Name = "colRemarks";
            this.colRemarks.Visible = true;
            this.colRemarks.VisibleIndex = 7;
            this.colRemarks.Width = 94;
            // 
            // colPaymentDate
            // 
            this.colPaymentDate.FieldName = "PaymentDate";
            this.colPaymentDate.MinWidth = 25;
            this.colPaymentDate.Name = "colPaymentDate";
            this.colPaymentDate.Visible = true;
            this.colPaymentDate.VisibleIndex = 8;
            this.colPaymentDate.Width = 94;
            // 
            // panelControl2
            // 
            this.panelControl2.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.panelControl2.Appearance.Options.UseBackColor = true;
            this.panelControl2.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl2.Controls.Add(this.btnRefreshFines);
            this.panelControl2.Controls.Add(this.btnDeleteFines);
            this.panelControl2.Controls.Add(this.btnViewFines);
            this.panelControl2.Location = new System.Drawing.Point(12, 156);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(1376, 154);
            this.panelControl2.TabIndex = 5;
            // 
            // btnRefreshFines
            // 
            this.btnRefreshFines.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRefreshFines.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnRefreshFines.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnRefreshFines.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshFines.Appearance.Options.UseBackColor = true;
            this.btnRefreshFines.Appearance.Options.UseBorderColor = true;
            this.btnRefreshFines.Appearance.Options.UseFont = true;
            this.btnRefreshFines.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnRefreshFines.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnRefreshFines.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnRefreshFines.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnRefreshFines.AppearanceHovered.Options.UseBackColor = true;
            this.btnRefreshFines.AppearanceHovered.Options.UseBorderColor = true;
            this.btnRefreshFines.AppearanceHovered.Options.UseFont = true;
            this.btnRefreshFines.AppearanceHovered.Options.UseForeColor = true;
            this.btnRefreshFines.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnRefreshFines.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnRefreshFines.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnRefreshFines.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnRefreshFines.AppearancePressed.Options.UseBackColor = true;
            this.btnRefreshFines.AppearancePressed.Options.UseBorderColor = true;
            this.btnRefreshFines.AppearancePressed.Options.UseFont = true;
            this.btnRefreshFines.AppearancePressed.Options.UseForeColor = true;
            this.btnRefreshFines.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshFines.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnRefreshFines.ImageOptions.Image")));
            this.btnRefreshFines.Location = new System.Drawing.Point(821, 42);
            this.btnRefreshFines.LookAndFeel.SkinName = "WXI";
            this.btnRefreshFines.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnRefreshFines.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnRefreshFines.Name = "btnRefreshFines";
            this.btnRefreshFines.Size = new System.Drawing.Size(164, 70);
            this.btnRefreshFines.TabIndex = 99;
            this.btnRefreshFines.Text = "Refresh";
            this.btnRefreshFines.Click += new System.EventHandler(this.btnRefreshFines_Click);
            // 
            // btnDeleteFines
            // 
            this.btnDeleteFines.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDeleteFines.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnDeleteFines.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnDeleteFines.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteFines.Appearance.Options.UseBackColor = true;
            this.btnDeleteFines.Appearance.Options.UseBorderColor = true;
            this.btnDeleteFines.Appearance.Options.UseFont = true;
            this.btnDeleteFines.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnDeleteFines.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnDeleteFines.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnDeleteFines.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnDeleteFines.AppearanceHovered.Options.UseBackColor = true;
            this.btnDeleteFines.AppearanceHovered.Options.UseBorderColor = true;
            this.btnDeleteFines.AppearanceHovered.Options.UseFont = true;
            this.btnDeleteFines.AppearanceHovered.Options.UseForeColor = true;
            this.btnDeleteFines.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnDeleteFines.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnDeleteFines.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnDeleteFines.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnDeleteFines.AppearancePressed.Options.UseBackColor = true;
            this.btnDeleteFines.AppearancePressed.Options.UseBorderColor = true;
            this.btnDeleteFines.AppearancePressed.Options.UseFont = true;
            this.btnDeleteFines.AppearancePressed.Options.UseForeColor = true;
            this.btnDeleteFines.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteFines.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnDeleteFines.ImageOptions.Image")));
            this.btnDeleteFines.Location = new System.Drawing.Point(616, 42);
            this.btnDeleteFines.LookAndFeel.SkinName = "WXI";
            this.btnDeleteFines.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnDeleteFines.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnDeleteFines.Name = "btnDeleteFines";
            this.btnDeleteFines.Size = new System.Drawing.Size(164, 70);
            this.btnDeleteFines.TabIndex = 98;
            this.btnDeleteFines.Text = "Delete";
            this.btnDeleteFines.Click += new System.EventHandler(this.btnDeleteFines_Click);
            // 
            // btnViewFines
            // 
            this.btnViewFines.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnViewFines.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnViewFines.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnViewFines.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewFines.Appearance.Options.UseBackColor = true;
            this.btnViewFines.Appearance.Options.UseBorderColor = true;
            this.btnViewFines.Appearance.Options.UseFont = true;
            this.btnViewFines.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnViewFines.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnViewFines.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnViewFines.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnViewFines.AppearanceHovered.Options.UseBackColor = true;
            this.btnViewFines.AppearanceHovered.Options.UseBorderColor = true;
            this.btnViewFines.AppearanceHovered.Options.UseFont = true;
            this.btnViewFines.AppearanceHovered.Options.UseForeColor = true;
            this.btnViewFines.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnViewFines.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnViewFines.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnViewFines.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnViewFines.AppearancePressed.Options.UseBackColor = true;
            this.btnViewFines.AppearancePressed.Options.UseBorderColor = true;
            this.btnViewFines.AppearancePressed.Options.UseFont = true;
            this.btnViewFines.AppearancePressed.Options.UseForeColor = true;
            this.btnViewFines.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewFines.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnViewFines.ImageOptions.Image")));
            this.btnViewFines.Location = new System.Drawing.Point(413, 42);
            this.btnViewFines.LookAndFeel.SkinName = "WXI";
            this.btnViewFines.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnViewFines.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnViewFines.Name = "btnViewFines";
            this.btnViewFines.Size = new System.Drawing.Size(164, 70);
            this.btnViewFines.TabIndex = 96;
            this.btnViewFines.Text = "View";
            this.btnViewFines.Click += new System.EventHandler(this.btnViewFines_Click);
            // 
            // panelControl1
            // 
            this.panelControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.panelControl1.Appearance.Options.UseBackColor = true;
            this.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl1.Controls.Add(this.lblFinesManagementTitle);
            this.panelControl1.Controls.Add(this.picAddNewBookIcon);
            this.panelControl1.Location = new System.Drawing.Point(12, 12);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1376, 140);
            this.panelControl1.TabIndex = 4;
            // 
            // lblFinesManagementTitle
            // 
            this.lblFinesManagementTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblFinesManagementTitle.Appearance.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblFinesManagementTitle.Appearance.ForeColor = System.Drawing.Color.Black;
            this.lblFinesManagementTitle.Appearance.Options.UseFont = true;
            this.lblFinesManagementTitle.Appearance.Options.UseForeColor = true;
            this.lblFinesManagementTitle.Location = new System.Drawing.Point(571, 55);
            this.lblFinesManagementTitle.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.lblFinesManagementTitle.Name = "lblFinesManagementTitle";
            this.lblFinesManagementTitle.Size = new System.Drawing.Size(314, 40);
            this.lblFinesManagementTitle.TabIndex = 75;
            this.lblFinesManagementTitle.Text = "Fines Management";
            // 
            // picAddNewBookIcon
            // 
            this.picAddNewBookIcon.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.picAddNewBookIcon.EditValue = ((object)(resources.GetObject("picAddNewBookIcon.EditValue")));
            this.picAddNewBookIcon.Location = new System.Drawing.Point(502, 46);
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
            this.layoutControlItem1.Size = new System.Drawing.Size(1380, 144);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.panelControl2;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 144);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(1380, 158);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.panelControl3;
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 302);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(1380, 492);
            this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem3.TextVisible = false;
            // 
            // FinesManagementForm
            // 
            this.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayoutStore = System.Windows.Forms.ImageLayout.Stretch;
            this.BackgroundImageStore = global::JnP_Library_Management_System.Properties.Resources.white_theme_background;
            this.ClientSize = new System.Drawing.Size(1400, 814);
            this.Controls.Add(this.layoutControl1);
            this.Name = "FinesManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FinesManagementForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FinesManagementForm_FormClosed);
            this.Load += new System.EventHandler(this.FinesManagementForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl3)).EndInit();
            this.panelControl3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcFines)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsFines)).EndInit();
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
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.PanelControl panelControl3;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraEditors.LabelControl lblFinesManagementTitle;
        private DevExpress.XtraEditors.PictureEdit picAddNewBookIcon;
        private DevExpress.XtraGrid.GridControl gcFines;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private System.Windows.Forms.BindingSource bsFines;
        private DevExpress.XtraGrid.Columns.GridColumn colFineID;
        private DevExpress.XtraGrid.Columns.GridColumn colIssueID;
        private DevExpress.XtraGrid.Columns.GridColumn colMemberCode;
        private DevExpress.XtraGrid.Columns.GridColumn colFineType;
        private DevExpress.XtraGrid.Columns.GridColumn colAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colPenaltyDate;
        private DevExpress.XtraGrid.Columns.GridColumn colIsPaid;
        private DevExpress.XtraGrid.Columns.GridColumn colRemarks;
        private DevExpress.XtraGrid.Columns.GridColumn colPaymentDate;
        private DevExpress.XtraEditors.SimpleButton btnRefreshFines;
        private DevExpress.XtraEditors.SimpleButton btnDeleteFines;
        private DevExpress.XtraEditors.SimpleButton btnViewFines;
    }
}