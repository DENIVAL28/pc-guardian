using System.Threading;
using System.Threading.Tasks;
using PCGuardian.Utils;

namespace PCGuardian.Services
{
    public static class DiskCheckService
    {
        private const string ScriptPath = "Scripts/disk-check.ps1";

        public static Task RunAsync(CancellationToken cancellationToken = default)
        {
            return ScriptServiceRunner.RunAsync(
                startMessage: "Iniciando verificacao do disco...",
                successMessage: "Verificacao do disco concluida.",
                scriptRelativePath: ScriptPath,
                cancellationToken: cancellationToken);
        }
    }
}
