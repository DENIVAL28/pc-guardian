using System;
using System.Windows.Forms;
using PCGuardian.Utils;

namespace PCGuardian
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            if (!SecurityUtils.IsRunningAsAdministrator())
            {
                var result = MessageBox.Show(
                    "O aplicativo precisa ser executado como administrador para executar as rotinas de manutencao.\n\nDeseja reiniciar como administrador?",
                    "PC Guardian",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    SecurityUtils.RestartAsAdministrator();
                }

                return;
            }

            Application.Run(new Forms.MainForm());
        }
    }
}
