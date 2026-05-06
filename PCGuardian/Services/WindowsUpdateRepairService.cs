using System.Threading;
using System.Threading.Tasks;
using PCGuardian.Utils;

namespace PCGuardian.Services
{
    public static class WindowsUpdateRepairService
    {
        private const string ScriptPath = "Scripts/windows-update-repair.ps1";

        public static Task RunAsync(CancellationToken cancellationToken = default)
        {
            return ScriptServiceRunner.RunAsync(
                startMessage: "Iniciando reparo do Windows Update...",
                successMessage: "Reparo do Windows Update concluido.",
                scriptRelativePath: ScriptPath,
                cancellationToken: cancellationToken);
        }
    }
}
