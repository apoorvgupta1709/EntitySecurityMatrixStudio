using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace EntitySecurityMatrixStudio.Helpers
{
    public static class SponsorHelper
    {
        public const string SponsorUrl = "https://github.com/sponsors/apoorvgupta1709";
        public const string LinkedInUrl = "https://www.linkedin.com/in/apoorv-gupta-298825185/";

        public static void OpenSponsorPage()
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = SponsorUrl,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open browser. Please visit:\n{SponsorUrl}\n\nError: {ex.Message}", "GitHub Sponsors", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public static void OpenLinkedInPage()
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = LinkedInUrl,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open browser. Please visit:\n{LinkedInUrl}\n\nError: {ex.Message}", "LinkedIn", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
