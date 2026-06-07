namespace C__Testing.Stock_Main.UI
{
    partial class AdminVerificationForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminVerificationForm));
            this.txtPasscode = new DevExpress.XtraEditors.TextEdit();
            this.btnCheck = new DevExpress.XtraEditors.SimpleButton();
            this.lblPasscode = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.txtPasscode.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // txtPasscode
            // 
            this.txtPasscode.Location = new System.Drawing.Point(158, 56);
            this.txtPasscode.Name = "txtPasscode";
            this.txtPasscode.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 15F);
            this.txtPasscode.Properties.Appearance.Options.UseFont = true;
            this.txtPasscode.Properties.NullValuePrompt = "Enter Passcode";
            this.txtPasscode.Properties.UseSystemPasswordChar = true;
            this.txtPasscode.Size = new System.Drawing.Size(338, 36);
            this.txtPasscode.TabIndex = 32;
            // 
            // btnCheck
            // 
            this.btnCheck.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnCheck.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnCheck.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCheck.Appearance.Options.UseBackColor = true;
            this.btnCheck.Appearance.Options.UseBorderColor = true;
            this.btnCheck.Appearance.Options.UseFont = true;
            this.btnCheck.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnCheck.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnCheck.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnCheck.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnCheck.AppearanceHovered.Options.UseBackColor = true;
            this.btnCheck.AppearanceHovered.Options.UseBorderColor = true;
            this.btnCheck.AppearanceHovered.Options.UseFont = true;
            this.btnCheck.AppearanceHovered.Options.UseForeColor = true;
            this.btnCheck.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnCheck.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnCheck.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnCheck.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnCheck.AppearancePressed.Options.UseBackColor = true;
            this.btnCheck.AppearancePressed.Options.UseBorderColor = true;
            this.btnCheck.AppearancePressed.Options.UseFont = true;
            this.btnCheck.AppearancePressed.Options.UseForeColor = true;
            this.btnCheck.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheck.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnCheck.ImageOptions.Image")));
            this.btnCheck.Location = new System.Drawing.Point(511, 55);
            this.btnCheck.LookAndFeel.SkinName = "WXI";
            this.btnCheck.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(128, 40);
            this.btnCheck.TabIndex = 33;
            this.btnCheck.Text = "Check";
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // lblPasscode
            // 
            this.lblPasscode.Appearance.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.lblPasscode.Appearance.ForeColor = System.Drawing.Color.Black;
            this.lblPasscode.Appearance.Options.UseFont = true;
            this.lblPasscode.Appearance.Options.UseForeColor = true;
            this.lblPasscode.Location = new System.Drawing.Point(16, 57);
            this.lblPasscode.Name = "lblPasscode";
            this.lblPasscode.Size = new System.Drawing.Size(136, 33);
            this.lblPasscode.TabIndex = 34;
            this.lblPasscode.Text = "Passcode:";
            // 
            // AdminVerificationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(663, 137);
            this.Controls.Add(this.lblPasscode);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.txtPasscode);
            this.FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.Shadow;
            this.IconOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("AdminVerificationForm.IconOptions.SvgImage")));
            this.Name = "AdminVerificationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Verification Form";
            ((System.ComponentModel.ISupportInitialize)(this.txtPasscode.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraEditors.TextEdit txtPasscode;
        private DevExpress.XtraEditors.SimpleButton btnCheck;
        private DevExpress.XtraEditors.LabelControl lblPasscode;
    }
}