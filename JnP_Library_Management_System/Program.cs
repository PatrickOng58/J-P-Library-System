using DevExpress.LookAndFeel;
using DevExpress.Skins;
using JnP_Library_Management_System.BooksManagement.UI;
using JnP_Library_Management_System.MembersManagement.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace JnP_Library_Management_System
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            DevExpress.UserSkins.BonusSkins.Register();
            SkinManager.EnableFormSkins();
            // Load last saved theme
            string savedTheme = Properties.Settings.Default.UserTheme;
            if (!string.IsNullOrEmpty(savedTheme))
            {
                UserLookAndFeel.Default.SetSkinStyle(savedTheme);
            }
            else
            {
                UserLookAndFeel.Default.SetSkinStyle("The Bezier"); // Default Light
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new UserLoginPage());
        }
    }
}
