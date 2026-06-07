using DevExpress.XtraWaitForm;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace JnP_Library_Management_System.LoginHandler.SplashScreen.Loading
{
    public partial class WaitForm2 : WaitForm
    {
        private float angle = 0f;
        private Timer timerRotate;
        private Timer timerFadeIn;
        private Timer timerFadeOut;
        private bool isFadingOut = false;
        private Image originalLogo;

        public WaitForm2()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;  // remove the border
            this.ShowInTaskbar = false;                   // hide from taskbar
            this.StartPosition = FormStartPosition.CenterScreen; // center on screen
            this.BackColor = Color.White;                 // base background
            this.Opacity = 0.0;

            originalLogo = pictureEditLogo.Image;

            // Rotation animation
            timerRotate = new Timer { Interval = 15 };
            timerRotate.Tick += TimerRotate_Tick;

            // Fade-in animation
            timerFadeIn = new Timer { Interval = 30 };
            timerFadeIn.Tick += TimerFadeIn_Tick;

            // Fade-out animation
            timerFadeOut = new Timer { Interval = 30 };
            timerFadeOut.Tick += TimerFadeOut_Tick;
        }

        private void WaitForm2_Load(object sender, EventArgs e)
        {
            // Ensure background is solid (DevExpress WaitForm doesn't support transparency)
            this.BackColor = Color.White;
            this.TransparencyKey = Color.Empty;

            timerRotate.Start();
            timerFadeIn.Start();
        }

        private void TimerRotate_Tick(object sender, EventArgs e)
        {
            if (originalLogo == null) return;

            angle += 1.5f;
            if (angle >= 360f) angle = 0f;

            pictureEditLogo.Image = RotateImage(originalLogo, angle);
        }

        private Image RotateImage(Image img, float rotationAngle)
        {
            if (img == null) return null;

            Bitmap bmp = new Bitmap(img.Width, img.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.TranslateTransform(bmp.Width / 2f, bmp.Height / 2f);
                g.RotateTransform(rotationAngle);
                g.TranslateTransform(-bmp.Width / 2f, -bmp.Height / 2f);
                g.DrawImage(img, new Point(0, 0));
            }
            return bmp;
        }

        private void TimerFadeIn_Tick(object sender, EventArgs e)
        {
            if (this.Opacity < 1.0)
                this.Opacity += 0.05;
            else
                timerFadeIn.Stop();
        }

        private void TimerFadeOut_Tick(object sender, EventArgs e)
        {
            if (this.Opacity > 0)
                this.Opacity -= 0.05;
            else
            {
                timerFadeOut.Stop();
                this.Close();
            }
        }

        public void StartFadeOut()
        {
            if (!isFadingOut)
            {
                isFadingOut = true;
                timerFadeOut.Start();
            }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(150, Color.Gray)))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
            base.OnPaint(e);
        }

        #region Overrides
        public override void SetCaption(string caption) { }
        public override void SetDescription(string description) { }
        public override void ProcessCommand(Enum cmd, object arg) { }
        #endregion
    }
}
