using System.Threading;
using System.Threading.Tasks;
using PCGuardian.Utils;

namespace PCGuardian.Services
{
    public static class ComponentCleanupService
    {
        private const string ScriptPath = "Scripts/component-cleanup.ps1";

        public static Task RunAsync(CancellationToken cancellationToken = default)
        {
            return ScriptServiceRunner.RunAsync(
                startMessage: "Iniciando limpeza de componentes do Windows...",
                successMessage: "Limpeza de componentes concluida.",
                scriptRelativePath: ScriptPath,
                cancellationToken: cancellationToken);
        }
    }
}
