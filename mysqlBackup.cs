using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// https://www.dotnetperls.com/process
namespace cibusAddFoodsToDatabase
{
    internal class mysqlBackup
    {
        private string inputConnectstring = "";
        private ProcessStartInfo startInfo = new ProcessStartInfo();

        public mysqlBackup()
        {
            startInfo.CreateNoWindow = false;
            startInfo.UseShellExecute = false;
            startInfo.Arguments = inputConnectstring;
            startInfo.FileName = @".\mysqlBackup\WinFormsDemo.exe";
            // startInfo.WindowStyle = ProcessWindowStyle.Hidden;
        }
        public void Execute() 
        {
          //  string userName1 = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
          //  string userName2 = Environment.UserName; // EZ KELL
         //   MessageBox.Show($"1. ={userName1}, 2. ={userName2}", "Infó", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            try
            {              
                using (Process? exeProcess = Process.Start(startInfo))
                {
                    exeProcess!.WaitForExit();
                }
            }
            catch
            {
                // Log error.
                MessageBox.Show($"Ltöltés hibás.", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }

    }
}
