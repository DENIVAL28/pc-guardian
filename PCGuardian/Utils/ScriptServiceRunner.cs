using System;
using System.Threading;
using System.Threading.Tasks;

namespace PCGuardian.Utils
{
    public static class ScriptServiceRunner
    {
        public static async Task RunAsync(
            string startMessage,
            string successMessage,
            string scriptRelativePath,
            CancellationToken cancellationToken = default)
        {
            Logger.Log(startMessage);

            var exitCode = await PowerShellExecutor.ExecuteScriptAsync(
                scriptRelativePath,
                message => Logger.Log(message),
                message => Logger.LogError(message),
                cancellationToken);

            if (exitCode != 0)
            {
                throw new InvalidOperationException($"A rotina terminou com codigo {exitCode}.");
            }

            Logger.Log(successMessage);
        }
    }
}
