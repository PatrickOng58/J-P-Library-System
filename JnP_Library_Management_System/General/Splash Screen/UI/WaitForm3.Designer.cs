using DevExpress.XtraWaitForm;

namespace JnP_Library_Management_System.LoginHandler.SplashScreen.Loading
{
    partial class WaitForm3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WaitForm3));
            this.pictureEditLogo = new DevExpress.XtraEditors.PictureEdit();
            this.lblJ = new DevExpress.XtraEditors.LabelControl();
            this.lblP = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEditLogo.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureEditLogo
            // 
            this.pictureEditLogo.EditValue = ((object)(resources.GetObject("pictureEditLogo.EditValue")));
            this.pictureEditLogo.Location = new System.Drawing.Point(67, 0);
            this.pictureEditLogo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureEditLogo.Name = "pictureEditLogo";
            this.pictureEditLogo.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.pictureEditLogo.Properties.Appearance.Options.UseBackColor = true;
            this.pictureEditLogo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pictureEditLogo.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.pictureEditLogo.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            this.pictureEditLogo.Size = new System.Drawing.Size(240, 166);
            this.pictureEditLogo.TabIndex = 0;
            // 
            // lblJ
            // 
            this.lblJ.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.lblJ.Appearance.Font = new System.Drawing.Font("STZhongsong", 75F, System.Drawing.FontStyle.Bold);
            this.lblJ.Appearance.Options.UseBackColor = true;
            this.lblJ.Appearance.Options.UseFont = true;
            this.lblJ.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblJ.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.lblJ.Location = new System.Drawing.Point(12, 0);
            this.lblJ.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lblJ.Name = "lblJ";
            this.lblJ.Size = new System.Drawing.Size(84, 166);
            this.lblJ.TabIndex = 1;
            this.lblJ.Text = "J";
            // 
            // lblP
            // 
            this.lblP.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.lblP.Appearance.Font = new System.Drawing.Font("STZhongsong", 75F, System.Drawing.FontStyle.Bold);
            this.lblP.Appearance.Options.UseBackColor = true;
            this.lblP.Appearance.Options.UseFont = true;
            this.lblP.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblP.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.lblP.Location = new System.Drawing.Point(280, 0);
            this.lblP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lblP.Name = "lblP";
            this.lblP.Size = new System.Drawing.Size(93, 166);
            this.lblP.TabIndex = 2;
            this.lblP.Text = "P";
            // 
            // WaitForm3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(374, 162);
            this.Controls.Add(this.lblP);
            this.Controls.Add(this.lblJ);
            this.Controls.Add(this.pictureEditLogo);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "WaitForm3";
            this.Opacity = 0D;
            this.ShowIcon = false;
            this.TransparencyKey = System.Drawing.SystemColors.WindowText;
            this.Load += new System.EventHandler(this.WaitForm2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureEditLogo.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraWaitForm.ProgressPanel progressPanelLogin;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private DevExpress.XtraEditors.LabelControl lblP;
        private DevExpress.XtraEditors.LabelControl lblJ;
        private DevExpress.XtraEditors.PictureEdit pictureEditLogo;
    }
}
