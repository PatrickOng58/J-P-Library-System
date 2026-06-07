namespace JnP_Library_Management_System.LoginHandler.Register
{
    partial class UserRegistration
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserRegistration));
            this.txtRegisterConfirmPassword = new DevExpress.XtraEditors.TextEdit();
            this.txtRegisterPassword = new DevExpress.XtraEditors.TextEdit();
            this.txtRegisterUsername = new DevExpress.XtraEditors.TextEdit();
            this.lblUserRegisterFormTitle = new DevExpress.XtraEditors.LabelControl();
            this.picValid = new DevExpress.XtraEditors.PictureEdit();
            this.picError = new DevExpress.XtraEditors.PictureEdit();
            this.lblConfirmPassword = new DevExpress.XtraEditors.LabelControl();
            this.lblRegisterPassword = new DevExpress.XtraEditors.LabelControl();
            this.lblRegisterUsername = new DevExpress.XtraEditors.LabelControl();
            this.btnClose = new DevExpress.XtraEditors.SimpleButton();
            this.btnRegister = new DevExpress.XtraEditors.SimpleButton();
            this.pbHideConfirmPass = new System.Windows.Forms.PictureBox();
            this.pbHidePass = new System.Windows.Forms.PictureBox();
            this.pbShowConfirmPass = new System.Windows.Forms.PictureBox();
            this.pbShowPass = new System.Windows.Forms.PictureBox();
            this.picUserRegistrationFormTitle = new DevExpress.XtraEditors.PictureEdit();
            this.cmbRole = new DevExpress.XtraEditors.ComboBoxEdit();
            this.lblRole = new DevExpress.XtraEditors.LabelControl();
            this.bsRegisterUser = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.txtRegisterConfirmPassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRegisterPassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRegisterUsername.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picValid.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picError.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbHideConfirmPass)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbHidePass)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbShowConfirmPass)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbShowPass)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picUserRegistrationFormTitle.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbRole.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsRegisterUser)).BeginInit();
            this.SuspendLayout();
            // 
            // txtRegisterConfirmPassword
            // 
            this.txtRegisterConfirmPassword.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bsRegisterUser, "Confirm_Password", true));
            this.txtRegisterConfirmPassword.Location = new System.Drawing.Point(341, 330);
            this.txtRegisterConfirmPassword.Name = "txtRegisterConfirmPassword";
            this.txtRegisterConfirmPassword.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 15F);
            this.txtRegisterConfirmPassword.Properties.Appearance.Options.UseFont = true;
            this.txtRegisterConfirmPassword.Properties.NullValuePrompt = "Confirm Password Again";
            this.txtRegisterConfirmPassword.Properties.UseSystemPasswordChar = true;
            this.txtRegisterConfirmPassword.Size = new System.Drawing.Size(340, 36);
            this.txtRegisterConfirmPassword.TabIndex = 49;
            // 
            // txtRegisterPassword
            // 
            this.txtRegisterPassword.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bsRegisterUser, "Password", true));
            this.txtRegisterPassword.Location = new System.Drawing.Point(341, 263);
            this.txtRegisterPassword.Name = "txtRegisterPassword";
            this.txtRegisterPassword.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 15F);
            this.txtRegisterPassword.Properties.Appearance.Options.UseFont = true;
            this.txtRegisterPassword.Properties.NullValuePrompt = "Enter Password";
            this.txtRegisterPassword.Properties.UseSystemPasswordChar = true;
            this.txtRegisterPassword.Size = new System.Drawing.Size(340, 36);
            this.txtRegisterPassword.TabIndex = 48;
            // 
            // txtRegisterUsername
            // 
            this.txtRegisterUsername.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bsRegisterUser, "User_Name", true));
            this.txtRegisterUsername.Location = new System.Drawing.Point(341, 190);
            this.txtRegisterUsername.Name = "txtRegisterUsername";
            this.txtRegisterUsername.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 15F);
            this.txtRegisterUsername.Properties.Appearance.Options.UseFont = true;
            this.txtRegisterUsername.Properties.NullValuePrompt = "Enter Username";
            this.txtRegisterUsername.Size = new System.Drawing.Size(340, 36);
            this.txtRegisterUsername.TabIndex = 47;
            this.txtRegisterUsername.TextChanged += new System.EventHandler(this.txtRegisterUsername_TextChanged);
            // 
            // lblUserRegisterFormTitle
            // 
            this.lblUserRegisterFormTitle.Appearance.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblUserRegisterFormTitle.Appearance.ForeColor = System.Drawing.Color.Black;
            this.lblUserRegisterFormTitle.Appearance.Options.UseFont = true;
            this.lblUserRegisterFormTitle.Appearance.Options.UseForeColor = true;
            this.lblUserRegisterFormTitle.Location = new System.Drawing.Point(257, 42);
            this.lblUserRegisterFormTitle.Name = "lblUserRegisterFormTitle";
            this.lblUserRegisterFormTitle.Size = new System.Drawing.Size(424, 40);
            this.lblUserRegisterFormTitle.TabIndex = 46;
            this.lblUserRegisterFormTitle.Text = "Set Up Your Login Details";
            // 
            // picValid
            // 
            this.picValid.EditValue = ((object)(resources.GetObject("picValid.EditValue")));
            this.picValid.Location = new System.Drawing.Point(687, 191);
            this.picValid.Name = "picValid";
            this.picValid.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.picValid.Size = new System.Drawing.Size(39, 36);
            this.picValid.TabIndex = 45;
            this.picValid.Visible = false;
            // 
            // picError
            // 
            this.picError.EditValue = ((object)(resources.GetObject("picError.EditValue")));
            this.picError.Location = new System.Drawing.Point(687, 191);
            this.picError.Name = "picError";
            this.picError.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.picError.Size = new System.Drawing.Size(39, 36);
            this.picError.TabIndex = 44;
            this.picError.Visible = false;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.Appearance.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPassword.Appearance.ForeColor = System.Drawing.Color.Black;
            this.lblConfirmPassword.Appearance.Options.UseFont = true;
            this.lblConfirmPassword.Appearance.Options.UseForeColor = true;
            this.lblConfirmPassword.Location = new System.Drawing.Point(65, 331);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(258, 33);
            this.lblConfirmPassword.TabIndex = 43;
            this.lblConfirmPassword.Text = "Confirm Password:";
            // 
            // lblRegisterPassword
            // 
            this.lblRegisterPassword.Appearance.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.lblRegisterPassword.Appearance.ForeColor = System.Drawing.Color.Black;
            this.lblRegisterPassword.Appearance.Options.UseFont = true;
            this.lblRegisterPassword.Appearance.Options.UseForeColor = true;
            this.lblRegisterPassword.Location = new System.Drawing.Point(181, 264);
            this.lblRegisterPassword.Name = "lblRegisterPassword";
            this.lblRegisterPassword.Size = new System.Drawing.Size(142, 33);
            this.lblRegisterPassword.TabIndex = 42;
            this.lblRegisterPassword.Text = "Password:";
            // 
            // lblRegisterUsername
            // 
            this.lblRegisterUsername.Appearance.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.lblRegisterUsername.Appearance.ForeColor = System.Drawing.Color.Black;
            this.lblRegisterUsername.Appearance.Options.UseFont = true;
            this.lblRegisterUsername.Appearance.Options.UseForeColor = true;
            this.lblRegisterUsername.Location = new System.Drawing.Point(176, 191);
            this.lblRegisterUsername.Name = "lblRegisterUsername";
            this.lblRegisterUsername.Size = new System.Drawing.Size(147, 33);
            this.lblRegisterUsername.TabIndex = 41;
            this.lblRegisterUsername.Text = "Username:";
            // 
            // btnClose
            // 
            this.btnClose.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnClose.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnClose.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Appearance.ForeColor = System.Drawing.Color.Black;
            this.btnClose.Appearance.Options.UseBackColor = true;
            this.btnClose.Appearance.Options.UseBorderColor = true;
            this.btnClose.Appearance.Options.UseFont = true;
            this.btnClose.Appearance.Options.UseForeColor = true;
            this.btnClose.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnClose.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnClose.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnClose.AppearanceHovered.ForeColor = System.Drawing.Color.Red;
            this.btnClose.AppearanceHovered.Options.UseBackColor = true;
            this.btnClose.AppearanceHovered.Options.UseBorderColor = true;
            this.btnClose.AppearanceHovered.Options.UseFont = true;
            this.btnClose.AppearanceHovered.Options.UseForeColor = true;
            this.btnClose.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnClose.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnClose.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnClose.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnClose.AppearancePressed.Options.UseBackColor = true;
            this.btnClose.AppearancePressed.Options.UseBorderColor = true;
            this.btnClose.AppearancePressed.Options.UseFont = true;
            this.btnClose.AppearancePressed.Options.UseForeColor = true;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.ImageOptions.Image")));
            this.btnClose.Location = new System.Drawing.Point(548, 417);
            this.btnClose.LookAndFeel.SkinName = "WXI";
            this.btnClose.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(178, 70);
            this.btnClose.TabIndex = 40;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnRegister
            // 
            this.btnRegister.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnRegister.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnRegister.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegister.Appearance.Options.UseBackColor = true;
            this.btnRegister.Appearance.Options.UseBorderColor = true;
            this.btnRegister.Appearance.Options.UseFont = true;
            this.btnRegister.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnRegister.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnRegister.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnRegister.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnRegister.AppearanceHovered.Options.UseBackColor = true;
            this.btnRegister.AppearanceHovered.Options.UseBorderColor = true;
            this.btnRegister.AppearanceHovered.Options.UseFont = true;
            this.btnRegister.AppearanceHovered.Options.UseForeColor = true;
            this.btnRegister.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnRegister.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnRegister.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnRegister.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnRegister.AppearancePressed.Options.UseBackColor = true;
            this.btnRegister.AppearancePressed.Options.UseBorderColor = true;
            this.btnRegister.AppearancePressed.Options.UseFont = true;
            this.btnRegister.AppearancePressed.Options.UseForeColor = true;
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnRegister.ImageOptions.Image")));
            this.btnRegister.Location = new System.Drawing.Point(158, 417);
            this.btnRegister.LookAndFeel.SkinName = "WXI";
            this.btnRegister.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(178, 70);
            this.btnRegister.TabIndex = 39;
            this.btnRegister.Text = "Register";
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // pbHideConfirmPass
            // 
            this.pbHideConfirmPass.Image = ((System.Drawing.Image)(resources.GetObject("pbHideConfirmPass.Image")));
            this.pbHideConfirmPass.Location = new System.Drawing.Point(685, 328);
            this.pbHideConfirmPass.Name = "pbHideConfirmPass";
            this.pbHideConfirmPass.Size = new System.Drawing.Size(28, 38);
            this.pbHideConfirmPass.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbHideConfirmPass.TabIndex = 38;
            this.pbHideConfirmPass.TabStop = false;
            this.pbHideConfirmPass.Visible = false;
            this.pbHideConfirmPass.Click += new System.EventHandler(this.pbHideConfirmPass_Click);
            // 
            // pbHidePass
            // 
            this.pbHidePass.Image = ((System.Drawing.Image)(resources.GetObject("pbHidePass.Image")));
            this.pbHidePass.Location = new System.Drawing.Point(685, 261);
            this.pbHidePass.Name = "pbHidePass";
            this.pbHidePass.Size = new System.Drawing.Size(28, 38);
            this.pbHidePass.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbHidePass.TabIndex = 37;
            this.pbHidePass.TabStop = false;
            this.pbHidePass.Visible = false;
            this.pbHidePass.Click += new System.EventHandler(this.pbHidePass_Click);
            // 
            // pbShowConfirmPass
            // 
            this.pbShowConfirmPass.Image = ((System.Drawing.Image)(resources.GetObject("pbShowConfirmPass.Image")));
            this.pbShowConfirmPass.Location = new System.Drawing.Point(685, 328);
            this.pbShowConfirmPass.Name = "pbShowConfirmPass";
            this.pbShowConfirmPass.Size = new System.Drawing.Size(28, 38);
            this.pbShowConfirmPass.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbShowConfirmPass.TabIndex = 36;
            this.pbShowConfirmPass.TabStop = false;
            this.pbShowConfirmPass.Click += new System.EventHandler(this.pbShowConfirmPass_Click);
            // 
            // pbShowPass
            // 
            this.pbShowPass.Image = ((System.Drawing.Image)(resources.GetObject("pbShowPass.Image")));
            this.pbShowPass.Location = new System.Drawing.Point(685, 261);
            this.pbShowPass.Name = "pbShowPass";
            this.pbShowPass.Size = new System.Drawing.Size(28, 38);
            this.pbShowPass.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbShowPass.TabIndex = 35;
            this.pbShowPass.TabStop = false;
            this.pbShowPass.Click += new System.EventHandler(this.pbShowPass_Click);
            // 
            // picUserRegistrationFormTitle
            // 
            this.picUserRegistrationFormTitle.EditValue = ((object)(resources.GetObject("picUserRegistrationFormTitle.EditValue")));
            this.picUserRegistrationFormTitle.Location = new System.Drawing.Point(191, 31);
            this.picUserRegistrationFormTitle.Name = "picUserRegistrationFormTitle";
            this.picUserRegistrationFormTitle.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.picUserRegistrationFormTitle.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 15F);
            this.picUserRegistrationFormTitle.Properties.Appearance.Options.UseBackColor = true;
            this.picUserRegistrationFormTitle.Properties.Appearance.Options.UseFont = true;
            this.picUserRegistrationFormTitle.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.picUserRegistrationFormTitle.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.picUserRegistrationFormTitle.Size = new System.Drawing.Size(74, 69);
            this.picUserRegistrationFormTitle.TabIndex = 50;
            // 
            // cmbRole
            // 
            this.cmbRole.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bsRegisterUser, "Role", true));
            this.cmbRole.EditValue = "";
            this.cmbRole.Location = new System.Drawing.Point(341, 128);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 15F);
            this.cmbRole.Properties.Appearance.Options.UseFont = true;
            this.cmbRole.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbRole.Properties.NullValuePrompt = "Select Role";
            this.cmbRole.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbRole.Size = new System.Drawing.Size(340, 36);
            this.cmbRole.TabIndex = 51;
            // 
            // lblRole
            // 
            this.lblRole.Appearance.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.lblRole.Appearance.ForeColor = System.Drawing.Color.Black;
            this.lblRole.Appearance.Options.UseFont = true;
            this.lblRole.Appearance.Options.UseForeColor = true;
            this.lblRole.Location = new System.Drawing.Point(252, 129);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(71, 33);
            this.lblRole.TabIndex = 52;
            this.lblRole.Text = "Role:";
            // 
            // bsRegisterUser
            // 
            this.bsRegisterUser.DataSource = typeof(JnP_Library_Management_System.LoginHandler.Model.UserAccountDetail);
            // 
            // UserRegistration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(857, 522);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.txtRegisterConfirmPassword);
            this.Controls.Add(this.txtRegisterPassword);
            this.Controls.Add(this.txtRegisterUsername);
            this.Controls.Add(this.lblUserRegisterFormTitle);
            this.Controls.Add(this.picValid);
            this.Controls.Add(this.picError);
            this.Controls.Add(this.lblConfirmPassword);
            this.Controls.Add(this.lblRegisterPassword);
            this.Controls.Add(this.lblRegisterUsername);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.pbHideConfirmPass);
            this.Controls.Add(this.pbHidePass);
            this.Controls.Add(this.pbShowConfirmPass);
            this.Controls.Add(this.pbShowPass);
            this.Controls.Add(this.picUserRegistrationFormTitle);
            this.IconOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("UserRegistration.IconOptions.SvgImage")));
            this.Name = "UserRegistration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "User Registration";
            this.Load += new System.EventHandler(this.UserRegistration_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txtRegisterConfirmPassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRegisterPassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRegisterUsername.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picValid.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picError.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbHideConfirmPass)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbHidePass)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbShowConfirmPass)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbShowPass)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picUserRegistrationFormTitle.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbRole.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsRegisterUser)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit txtRegisterConfirmPassword;
        private DevExpress.XtraEditors.TextEdit txtRegisterPassword;
        private DevExpress.XtraEditors.TextEdit txtRegisterUsername;
        private DevExpress.XtraEditors.LabelControl lblUserRegisterFormTitle;
        private DevExpress.XtraEditors.PictureEdit picValid;
        private DevExpress.XtraEditors.PictureEdit picError;
        private DevExpress.XtraEditors.LabelControl lblConfirmPassword;
        private DevExpress.XtraEditors.LabelControl lblRegisterPassword;
        private DevExpress.XtraEditors.LabelControl lblRegisterUsername;
        private DevExpress.XtraEditors.SimpleButton btnClose;
        private DevExpress.XtraEditors.SimpleButton btnRegister;
        private System.Windows.Forms.PictureBox pbHideConfirmPass;
        private System.Windows.Forms.PictureBox pbHidePass;
        private System.Windows.Forms.PictureBox pbShowConfirmPass;
        private System.Windows.Forms.PictureBox pbShowPass;
        private DevExpress.XtraEditors.PictureEdit picUserRegistrationFormTitle;
        private System.Windows.Forms.BindingSource bsRegisterUser;
        private DevExpress.XtraEditors.ComboBoxEdit cmbRole;
        private DevExpress.XtraEditors.LabelControl lblRole;
    }
}