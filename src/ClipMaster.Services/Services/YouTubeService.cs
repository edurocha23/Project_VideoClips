using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using ClipMaster.Services.Interfaces;

namespace ClipMaster.Services.Services
{
    /// <summary>
    /// Implementação mínima que chama yt-dlp para baixar o vídeo.
    /// Requer yt-dlp no PATH ou caminho configurado.
    /// </summary>
    public class YouTubeService : IYouTubeService
    {
        private readonly string _ytDlpPath;

        public YouTubeService(string ytDlpPath = "yt-dlp")
        {
            _ytDlpPath = ytDlpPath;
        }

        public async Task<string> DownloadAsync(string url, string destinationPath, CancellationToken cancellationToken = default)
        {
            // Exemplo de uso: yt-dlp -f best -o "{destinationPath}" "{url}"
            var args = $"-f best -o \"{destinationPath}\" \"{url}\"";

            var psi = new ProcessStartInfo
            {
                FileName = _ytDlpPath,
                Arguments = args,
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            using var proc = new Process { StartInfo = psi, EnableRaisingEvents = true };
            proc.Start();

            _ = Task.Run(async () =>
            {
                while (!proc.HasExited)
                {
                    var line = await proc.StandardError.ReadLineAsync();
                    if (line == null) break;
                    // TODO: transmitir linhas para logger/progress
                }
            }, cancellationToken);

            while (!proc.HasExited)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    try { proc.Kill(true); } catch { }
                    cancellationToken.ThrowIfCancellationRequested();
                }
                await Task.Delay(200, cancellationToken);
            }

            if (proc.ExitCode != 0)
            {
                throw new Exception($"yt-dlp retornou código {proc.ExitCode}");
            }

            return destinationPath;
        }
    }
}
