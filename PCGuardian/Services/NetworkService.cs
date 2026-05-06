using System.Threading;
using System.Threading.Tasks;
using PCGuardian.Utils;

namespace PCGuardian.Services
{
    public static class NetworkService
    {
        private const string ScriptPath = "Scripts/network.ps1";

        public static Task RunAsync(CancellationToken cancellationToken = default)
        {
            return ScriptServiceRunner.RunAsync(
                startMessage: "Iniciando reparo de rede...",
                successMessage: "Reparo de rede concluido.",
                scriptRelativePath: ScriptPath,
                cancellationToken: cancellationToken);
        }
    }
}
