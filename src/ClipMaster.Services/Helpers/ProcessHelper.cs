using System.Diagnostics;
using System.Threading.Tasks;

namespace ClipMaster.Services.Helpers
{
    /// <summary>
    /// Helper para executar processos de forma assíncrona e capturar saída.
    /// </summary>
    public static class ProcessHelper
    {
        public static Task<int> RunProcessAsync(string fileName, string args)
        {
            var tcs = new TaskCompletionSource<int>();
            var psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = args,
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            var process = new Process { StartInfo = psi, EnableRaisingEvents = true };
            process.Exited += (s, e) => tcs.TrySetResult(process.ExitCode);
            process.Start();
            return tcs.Task;
        }
    }
}
