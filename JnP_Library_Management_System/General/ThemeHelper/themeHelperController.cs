using DevExpress.LookAndFeel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JnP_Library_Management_System.General.ThemeHelper
{
    public class themeHelperController
    {
        public static void ApplyFormThemeBackground(Control formRoot)
        {
            string skin = UserLookAndFeel.Default.SkinName;

            if (skin.Equals("Office 2019 Black", StringComparison.OrdinalIgnoreCase))
            {
                formRoot.BackgroundImage = Properties.Resources.dark_theme_background;
                formRoot.BackgroundImageLayout = ImageLayout.Stretch;
            }
            else
            {
                formRoot.BackgroundImage = Properties.Resources.white_theme_background;
                formRoot.BackgroundImageLayout = ImageLayout.Stretch;
            }
        }
    }
}
