namespace JnP_Library_Management_System.LoginHandler.UserAccountControl.UI
{
    partial class UserControlForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserControlForm));
            this.lblUserAccContorlFormTitle = new DevExpress.XtraEditors.LabelControl();
            this.btnBack = new DevExpress.XtraEditors.SimpleButton();
            this.btnDelete = new DevExpress.XtraEditors.SimpleButton();
            this.btnUpdate = new DevExpress.XtraEditors.SimpleButton();
            this.btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            this.picTitle = new DevExpress.XtraEditors.PictureEdit();
            this.gcUserAccount = new DevExpress.XtraGrid.GridControl();
            this.bsUserAcc = new System.Windows.Forms.BindingSource(this.components);
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colUser_ID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUser_Name = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPassword = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colConfirm_Password = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLast_Login = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLast_LogOut = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colRole = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnAdd = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.picTitle.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcUserAccount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsUserAcc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUserAccContorlFormTitle
            // 
            this.lblUserAccContorlFormTitle.Appearance.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblUserAccContorlFormTitle.Appearance.ForeColor = System.Drawing.Color.Black;
            this.lblUserAccContorlFormTitle.Appearance.Options.UseFont = true;
            this.lblUserAccContorlFormTitle.Appearance.Options.UseForeColor = true;
            this.lblUserAccContorlFormTitle.Location = new System.Drawing.Point(157, 65);
            this.lblUserAccContorlFormTitle.Name = "lblUserAccContorlFormTitle";
            this.lblUserAccContorlFormTitle.Size = new System.Drawing.Size(443, 40);
            this.lblUserAccContorlFormTitle.TabIndex = 36;
            this.lblUserAccContorlFormTitle.Text = "User Account Control Form";
            // 
            // btnBack
            // 
            this.btnBack.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnBack.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnBack.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Appearance.Options.UseBackColor = true;
            this.btnBack.Appearance.Options.UseBorderColor = true;
            this.btnBack.Appearance.Options.UseFont = true;
            this.btnBack.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnBack.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnBack.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnBack.AppearanceHovered.Options.UseBackColor = true;
            this.btnBack.AppearanceHovered.Options.UseBorderColor = true;
            this.btnBack.AppearanceHovered.Options.UseFont = true;
            this.btnBack.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnBack.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnBack.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnBack.AppearancePressed.Options.UseBackColor = true;
            this.btnBack.AppearancePressed.Options.UseBorderColor = true;
            this.btnBack.AppearancePressed.Options.UseFont = true;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnBack.ImageOptions.Image")));
            this.btnBack.Location = new System.Drawing.Point(945, 51);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(147, 54);
            this.btnBack.TabIndex = 35;
            this.btnBack.Text = "Back";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnDelete.Appearance.BorderColor = System.Drawing.Color.Transparent;
            this.btnDelete.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Appearance.ForeColor = System.Drawing.Color.Black;
            this.btnDelete.Appearance.Options.UseBackColor = true;
            this.btnDelete.Appearance.Options.UseBorderColor = true;
            this.btnDelete.Appearance.Options.UseFont = true;
            this.btnDelete.Appearance.Options.UseForeColor = true;
            this.btnDelete.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnDelete.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnDelete.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnDelete.AppearanceHovered.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnDelete.AppearanceHovered.Options.UseBackColor = true;
            this.btnDelete.AppearanceHovered.Options.UseBorderColor = true;
            this.btnDelete.AppearanceHovered.Options.UseFont = true;
            this.btnDelete.AppearanceHovered.Options.UseForeColor = true;
            this.btnDelete.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnDelete.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnDelete.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnDelete.AppearancePressed.Options.UseBackColor = true;
            this.btnDelete.AppearancePressed.Options.UseBorderColor = true;
            this.btnDelete.AppearancePressed.Options.UseFont = true;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnDelete.ImageOptions.Image")));
            this.btnDelete.Location = new System.Drawing.Point(912, 559);
            this.btnDelete.LookAndFeel.SkinName = "WXI";
            this.btnDelete.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(180, 70);
            this.btnDelete.TabIndex = 34;
            this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnUpdate.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnUpdate.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Appearance.Options.UseBackColor = true;
            this.btnUpdate.Appearance.Options.UseBorderColor = true;
            this.btnUpdate.Appearance.Options.UseFont = true;
            this.btnUpdate.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnUpdate.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnUpdate.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.AppearanceHovered.Options.UseBackColor = true;
            this.btnUpdate.AppearanceHovered.Options.UseBorderColor = true;
            this.btnUpdate.AppearanceHovered.Options.UseFont = true;
            this.btnUpdate.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnUpdate.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnUpdate.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.AppearancePressed.Options.UseBackColor = true;
            this.btnUpdate.AppearancePressed.Options.UseBorderColor = true;
            this.btnUpdate.AppearancePressed.Options.UseFont = true;
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnUpdate.ImageOptions.Image")));
            this.btnUpdate.Location = new System.Drawing.Point(637, 559);
            this.btnUpdate.LookAndFeel.SkinName = "WXI";
            this.btnUpdate.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(180, 70);
            this.btnUpdate.TabIndex = 33;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnRefresh.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnRefresh.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Appearance.Options.UseBackColor = true;
            this.btnRefresh.Appearance.Options.UseBorderColor = true;
            this.btnRefresh.Appearance.Options.UseFont = true;
            this.btnRefresh.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnRefresh.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnRefresh.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.AppearanceHovered.Options.UseBackColor = true;
            this.btnRefresh.AppearanceHovered.Options.UseBorderColor = true;
            this.btnRefresh.AppearanceHovered.Options.UseFont = true;
            this.btnRefresh.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnRefresh.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnRefresh.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.AppearancePressed.Options.UseBackColor = true;
            this.btnRefresh.AppearancePressed.Options.UseBorderColor = true;
            this.btnRefresh.AppearancePressed.Options.UseFont = true;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnRefresh.ImageOptions.Image")));
            this.btnRefresh.Location = new System.Drawing.Point(108, 559);
            this.btnRefresh.LookAndFeel.SkinName = "WXI";
            this.btnRefresh.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(180, 70);
            this.btnRefresh.TabIndex = 32;
            this.btnRefresh.Text = " Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // picTitle
            // 
            this.picTitle.EditValue = ((object)(resources.GetObject("picTitle.EditValue")));
            this.picTitle.Location = new System.Drawing.Point(89, 54);
            this.picTitle.Name = "picTitle";
            this.picTitle.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.picTitle.Properties.Appearance.Options.UseBackColor = true;
            this.picTitle.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.picTitle.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.picTitle.Size = new System.Drawing.Size(86, 66);
            this.picTitle.TabIndex = 37;
            // 
            // gcUserAccount
            // 
            this.gcUserAccount.DataSource = this.bsUserAcc;
            this.gcUserAccount.Location = new System.Drawing.Point(108, 126);
            this.gcUserAccount.MainView = this.gridView1;
            this.gcUserAccount.Name = "gcUserAccount";
            this.gcUserAccount.Size = new System.Drawing.Size(984, 409);
            this.gcUserAccount.TabIndex = 38;
            this.gcUserAccount.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            this.gcUserAccount.Load += new System.EventHandler(this.gcUserAccount_Load);
            // 
            // bsUserAcc
            // 
            this.bsUserAcc.DataSource = typeof(JnP_Library_Management_System.LoginHandler.Model.UserAccountDetail);
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colUser_ID,
            this.colUser_Name,
            this.colPassword,
            this.colConfirm_Password,
            this.colLast_Login,
            this.colLast_LogOut,
            this.colRole});
            this.gridView1.GridControl = this.gcUserAccount;
            this.gridView1.Name = "gridView1";
            // 
            // colUser_ID
            // 
            this.colUser_ID.FieldName = "User_ID";
            this.colUser_ID.MinWidth = 25;
            this.colUser_ID.Name = "colUser_ID";
            this.colUser_ID.Visible = true;
            this.colUser_ID.VisibleIndex = 0;
            this.colUser_ID.Width = 94;
            // 
            // colUser_Name
            // 
            this.colUser_Name.FieldName = "User_Name";
            this.colUser_Name.MinWidth = 25;
            this.colUser_Name.Name = "colUser_Name";
            this.colUser_Name.Visible = true;
            this.colUser_Name.VisibleIndex = 1;
            this.colUser_Name.Width = 94;
            // 
            // colPassword
            // 
            this.colPassword.FieldName = "Password";
            this.colPassword.MinWidth = 25;
            this.colPassword.Name = "colPassword";
            this.colPassword.Visible = true;
            this.colPassword.VisibleIndex = 2;
            this.colPassword.Width = 94;
            // 
            // colConfirm_Password
            // 
            this.colConfirm_Password.FieldName = "Confirm_Password";
            this.colConfirm_Password.MinWidth = 25;
            this.colConfirm_Password.Name = "colConfirm_Password";
            this.colConfirm_Password.Visible = true;
            this.colConfirm_Password.VisibleIndex = 3;
            this.colConfirm_Password.Width = 94;
            // 
            // colLast_Login
            // 
            this.colLast_Login.FieldName = "Last_Login";
            this.colLast_Login.MinWidth = 25;
            this.colLast_Login.Name = "colLast_Login";
            this.colLast_Login.Visible = true;
            this.colLast_Login.VisibleIndex = 4;
            this.colLast_Login.Width = 94;
            // 
            // colLast_LogOut
            // 
            this.colLast_LogOut.FieldName = "Last_LogOut";
            this.colLast_LogOut.MinWidth = 25;
            this.colLast_LogOut.Name = "colLast_LogOut";
            this.colLast_LogOut.Visible = true;
            this.colLast_LogOut.VisibleIndex = 5;
            this.colLast_LogOut.Width = 94;
            // 
            // colRole
            // 
            this.colRole.FieldName = "Role";
            this.colRole.MinWidth = 25;
            this.colRole.Name = "colRole";
            this.colRole.Visible = true;
            this.colRole.VisibleIndex = 6;
            this.colRole.Width = 94;
            // 
            // btnAdd
            // 
            this.btnAdd.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnAdd.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnAdd.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Appearance.Options.UseBackColor = true;
            this.btnAdd.Appearance.Options.UseBorderColor = true;
            this.btnAdd.Appearance.Options.UseFont = true;
            this.btnAdd.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnAdd.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnAdd.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnAdd.AppearanceHovered.Options.UseBackColor = true;
            this.btnAdd.AppearanceHovered.Options.UseBorderColor = true;
            this.btnAdd.AppearanceHovered.Options.UseFont = true;
            this.btnAdd.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnAdd.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnAdd.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnAdd.AppearancePressed.Options.UseBackColor = true;
            this.btnAdd.AppearancePressed.Options.UseBorderColor = true;
            this.btnAdd.AppearancePressed.Options.UseFont = true;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.ImageOptions.Image")));
            this.btnAdd.Location = new System.Drawing.Point(373, 559);
            this.btnAdd.LookAndFeel.SkinName = "WXI";
            this.btnAdd.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(180, 70);
            this.btnAdd.TabIndex = 39;
            this.btnAdd.Text = "Add";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // UserControlForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 688);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.gcUserAccount);
            this.Controls.Add(this.lblUserAccContorlFormTitle);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.picTitle);
            this.IconOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("UserControlForm.IconOptions.LargeImage")));
            this.Name = "UserControlForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UserControlForm";
            ((System.ComponentModel.ISupportInitialize)(this.picTitle.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcUserAccount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsUserAcc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblUserAccContorlFormTitle;
        private DevExpress.XtraEditors.SimpleButton btnBack;
        private DevExpress.XtraEditors.SimpleButton btnDelete;
        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private DevExpress.XtraEditors.SimpleButton btnRefresh;
        private DevExpress.XtraEditors.PictureEdit picTitle;
        private DevExpress.XtraGrid.GridControl gcUserAccount;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private System.Windows.Forms.BindingSource bsUserAcc;
        private DevExpress.XtraGrid.Columns.GridColumn colUser_ID;
        private DevExpress.XtraGrid.Columns.GridColumn colUser_Name;
        private DevExpress.XtraGrid.Columns.GridColumn colPassword;
        private DevExpress.XtraGrid.Columns.GridColumn colConfirm_Password;
        private DevExpress.XtraGrid.Columns.GridColumn colLast_Login;
        private DevExpress.XtraGrid.Columns.GridColumn colLast_LogOut;
        private DevExpress.XtraGrid.Columns.GridColumn colRole;
        private DevExpress.XtraEditors.SimpleButton btnAdd;
    }
}