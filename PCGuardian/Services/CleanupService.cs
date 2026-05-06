using System.Threading;
using System.Threading.Tasks;
using PCGuardian.Utils;

namespace PCGuardian.Services
{
    public static class CleanupService
    {
        private const string ScriptPath = "Scripts/cleanup.ps1";

        public static Task RunAsync(CancellationToken cancellationToken = default)
        {
            return ScriptServiceRunner.RunAsync(
                startMessage: "Iniciando limpeza de arquivos temporarios...",
                successMessage: "Limpeza de arquivos temporarios concluida.",
                scriptRelativePath: ScriptPath,
                cancellationToken: cancellationToken);
        }
    }
}
