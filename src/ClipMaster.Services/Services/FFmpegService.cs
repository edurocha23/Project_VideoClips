using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using ClipMaster.Services.Interfaces;

namespace ClipMaster.Services.Services
{
    /// <summary>
    /// Implementação simples que executa ffmpeg via processo.
    /// Dependências: ffmpeg deve estar disponível no PATH ou em caminho configurado.
    /// </summary>
    public class FFmpegService : IFFmpegService
    {
        private readonly string _ffmpegPath;

        public FFmpegService(string ffmpegPath = "ffmpeg")
        {
            _ffmpegPath = ffmpegPath;
        }

        public async Task CutAsync(string source, string destination, string start, double duration, IProgress<double>? progress = null, CancellationToken cancellationToken = default)
        {
            // Exemplo de comando: ffmpeg -y -ss {start} -i "{source}" -t {duration} -c copy "{destination}"
            var args = $"-y -ss {start} -i \"{source}\" -t {duration} -c copy \"{destination}\"";

            var psi = new ProcessStartInfo
            {
                FileName = _ffmpegPath,
                Arguments = args,
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            using var proc = new Process { StartInfo = psi, EnableRaisingEvents = true };

            proc.Start();

            // Leitura assíncrona do stderr para reportar progresso
            _ = Task.Run(async () =>
            {
                while (!proc.HasExited)
                {
                    var line = await proc.StandardError.ReadLineAsync();
                    if (line == null) break;
                    try
                    {
                        // Ex.: "time=00:00:05.00"
                        var idx = line.IndexOf("time=", StringComparison.OrdinalIgnoreCase);
                        if (idx >= 0)
                        {
                            var part = line.Substring(idx + 5).Split(' ')[0];
                            if (TimeSpan.TryParse(part, out var t))
                            {
                                var pct = (t.TotalSeconds / duration) * 100.0;
                                progress?.Report(Math.Max(0, Math.Min(100, pct)));
                            }
                        }
                    }
                    catch
                    {
                        // ignorar erros de parsing
                    }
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
                throw new Exception($"FFmpeg retornou código {proc.ExitCode}");
            }
        }
    }
}
