namespace JnP_Library_Management_System.FinesManagemnt.UI
{
    partial class AddPaymentForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddPaymentForm));
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.txtTotalFinesAmount = new DevExpress.XtraEditors.TextEdit();
            this.lblTotalFinedAmount = new DevExpress.XtraEditors.LabelControl();
            this.cmbMemberCode = new DevExpress.XtraEditors.ComboBoxEdit();
            this.lblMemberCode = new DevExpress.XtraEditors.LabelControl();
            this.btnClose = new DevExpress.XtraEditors.SimpleButton();
            this.btnPay = new DevExpress.XtraEditors.SimpleButton();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtTotalFinesAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbMemberCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.panelControl1);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(1052, 152, 812, 500);
            this.layoutControl1.Root = this.Root;
            this.layoutControl1.Size = new System.Drawing.Size(800, 450);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // panelControl1
            // 
            this.panelControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.panelControl1.Appearance.Options.UseBackColor = true;
            this.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl1.Controls.Add(this.txtTotalFinesAmount);
            this.panelControl1.Controls.Add(this.lblTotalFinedAmount);
            this.panelControl1.Controls.Add(this.cmbMemberCode);
            this.panelControl1.Controls.Add(this.lblMemberCode);
            this.panelControl1.Controls.Add(this.btnClose);
            this.panelControl1.Controls.Add(this.btnPay);
            this.panelControl1.Location = new System.Drawing.Point(12, 12);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(776, 426);
            this.panelControl1.TabIndex = 4;
            // 
            // txtTotalFinesAmount
            // 
            this.txtTotalFinesAmount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtTotalFinesAmount.Location = new System.Drawing.Point(377, 198);
            this.txtTotalFinesAmount.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.txtTotalFinesAmount.Name = "txtTotalFinesAmount";
            this.txtTotalFinesAmount.Properties.AllowFocused = false;
            this.txtTotalFinesAmount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 15F);
            this.txtTotalFinesAmount.Properties.Appearance.Options.UseFont = true;
            this.txtTotalFinesAmount.Properties.ReadOnly = true;
            this.txtTotalFinesAmount.Size = new System.Drawing.Size(361, 36);
            this.txtTotalFinesAmount.TabIndex = 92;
            // 
            // lblTotalFinedAmount
            // 
            this.lblTotalFinedAmount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTotalFinedAmount.Appearance.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalFinedAmount.Appearance.ForeColor = System.Drawing.Color.Black;
            this.lblTotalFinedAmount.Appearance.Options.UseFont = true;
            this.lblTotalFinedAmount.Appearance.Options.UseForeColor = true;
            this.lblTotalFinedAmount.Location = new System.Drawing.Point(75, 199);
            this.lblTotalFinedAmount.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.lblTotalFinedAmount.Name = "lblTotalFinedAmount";
            this.lblTotalFinedAmount.Size = new System.Drawing.Size(275, 33);
            this.lblTotalFinedAmount.TabIndex = 81;
            this.lblTotalFinedAmount.Text = "Total Fined Amount:";
            // 
            // cmbMemberCode
            // 
            this.cmbMemberCode.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmbMemberCode.EditValue = "";
            this.cmbMemberCode.Location = new System.Drawing.Point(377, 111);
            this.cmbMemberCode.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.cmbMemberCode.Name = "cmbMemberCode";
            this.cmbMemberCode.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 15F);
            this.cmbMemberCode.Properties.Appearance.Options.UseFont = true;
            this.cmbMemberCode.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbMemberCode.Properties.NullValuePrompt = "Select Category";
            this.cmbMemberCode.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbMemberCode.Size = new System.Drawing.Size(361, 36);
            this.cmbMemberCode.TabIndex = 80;
            this.cmbMemberCode.SelectedIndexChanged += new System.EventHandler(this.cmbMemberCode_SelectedIndexChanged_1);
            // 
            // lblMemberCode
            // 
            this.lblMemberCode.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblMemberCode.Appearance.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.lblMemberCode.Appearance.ForeColor = System.Drawing.Color.Black;
            this.lblMemberCode.Appearance.Options.UseFont = true;
            this.lblMemberCode.Appearance.Options.UseForeColor = true;
            this.lblMemberCode.Location = new System.Drawing.Point(46, 112);
            this.lblMemberCode.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.lblMemberCode.Name = "lblMemberCode";
            this.lblMemberCode.Size = new System.Drawing.Size(304, 33);
            this.lblMemberCode.TabIndex = 73;
            this.lblMemberCode.Text = "Choose Member Code:";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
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
            this.btnClose.Location = new System.Drawing.Point(730, 2);
            this.btnClose.LookAndFeel.SkinName = "WXI";
            this.btnClose.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(42, 40);
            this.btnClose.TabIndex = 76;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnPay
            // 
            this.btnPay.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPay.Appearance.BackColor = System.Drawing.Color.Silver;
            this.btnPay.Appearance.BorderColor = System.Drawing.Color.Black;
            this.btnPay.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPay.Appearance.Options.UseBackColor = true;
            this.btnPay.Appearance.Options.UseBorderColor = true;
            this.btnPay.Appearance.Options.UseFont = true;
            this.btnPay.AppearanceHovered.BackColor = System.Drawing.Color.Gray;
            this.btnPay.AppearanceHovered.BorderColor = System.Drawing.Color.Black;
            this.btnPay.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnPay.AppearanceHovered.ForeColor = System.Drawing.Color.Black;
            this.btnPay.AppearanceHovered.Options.UseBackColor = true;
            this.btnPay.AppearanceHovered.Options.UseBorderColor = true;
            this.btnPay.AppearanceHovered.Options.UseFont = true;
            this.btnPay.AppearanceHovered.Options.UseForeColor = true;
            this.btnPay.AppearancePressed.BackColor = System.Drawing.Color.Gray;
            this.btnPay.AppearancePressed.BorderColor = System.Drawing.Color.Black;
            this.btnPay.AppearancePressed.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btnPay.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.btnPay.AppearancePressed.Options.UseBackColor = true;
            this.btnPay.AppearancePressed.Options.UseBorderColor = true;
            this.btnPay.AppearancePressed.Options.UseFont = true;
            this.btnPay.AppearancePressed.Options.UseForeColor = true;
            this.btnPay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPay.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnPay.ImageOptions.SvgImage")));
            this.btnPay.Location = new System.Drawing.Point(296, 297);
            this.btnPay.LookAndFeel.SkinName = "WXI";
            this.btnPay.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnPay.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(175, 58);
            this.btnPay.TabIndex = 75;
            this.btnPay.Text = "Pay";
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            // 
            // Root
            // 
            this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.Root.GroupBordersVisible = false;
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1});
            this.Root.Name = "Root";
            this.Root.Size = new System.Drawing.Size(800, 450);
            this.Root.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.panelControl1;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(780, 430);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // AddPaymentForm
            // 
            this.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayoutStore = System.Windows.Forms.ImageLayout.Stretch;
            this.BackgroundImageStore = global::JnP_Library_Management_System.Properties.Resources.white_theme_background;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ControlBox = false;
            this.Controls.Add(this.layoutControl1);
            this.FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.None;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AddPaymentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AddPayment";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AddPaymentForm_FormClosed);
            this.Load += new System.EventHandler(this.AddPaymentForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtTotalFinesAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbMemberCode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraEditors.LabelControl lblMemberCode;
        private DevExpress.XtraEditors.SimpleButton btnClose;
        private DevExpress.XtraEditors.SimpleButton btnPay;
        private DevExpress.XtraEditors.ComboBoxEdit cmbMemberCode;
        private DevExpress.XtraEditors.LabelControl lblTotalFinedAmount;
        private DevExpress.XtraEditors.TextEdit txtTotalFinesAmount;
    }
}