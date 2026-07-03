using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using ClipMaster.Services.Interfaces;

namespace ClipMaster.Services.Services
{
    /// <summary>
    /// Stub de integração com whisper.cpp. Em produção é necessário compilar whisper.cpp para Windows
    /// e chamar o binário/ DLL apropriado. Aqui apresentamos uma chamada por processo como placeholder.
    /// </summary>
    public class WhisperService : ITranscriptionService
    {
        private readonly string _whisperPath;

        public WhisperService(string whisperPath = "whisper")
        {
            _whisperPath = whisperPath;
        }

        public async Task<string> TranscribeAsync(string sourceFile, string language = "pt", CancellationToken cancellationToken = default)
        {
            // Placeholder: comandos reais dependem do binário whisper.cpp gerado
            var args = $"--model small --language {language} \"{sourceFile}\"";

            var psi = new ProcessStartInfo
            {
                FileName = _whisperPath,
                Arguments = args,
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            using var proc = new Process { StartInfo = psi };
            proc.Start();

            var output = await proc.StandardOutput.ReadToEndAsync();
            await proc.WaitForExitAsync(cancellationToken);

            if (proc.ExitCode != 0)
            {
                var err = await proc.StandardError.ReadToEndAsync();
                throw new Exception($"Whisper retornou código {proc.ExitCode}: {err}");
            }

            return output;
        }
    }
}
