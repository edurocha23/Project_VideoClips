using System.Threading;
using System.Threading.Tasks;

namespace ClipMaster.Services.Interfaces
{
    /// <summary>
    /// Serviço para transcrição automática (Whisper/whisper.cpp wrapper).
    /// </summary>
    public interface ITranscriptionService
    {
        /// <summary>
        /// Transcreve o arquivo de áudio/vídeo e retorna o resultado SRT ou texto.
        /// </summary>
        /// <param name="sourceFile">Arquivo de entrada</param>
        /// <param name="language">Código de idioma (ex: pt, en)</param>
        /// <param name="cancellationToken">Token de cancelamento</param>
        Task<string> TranscribeAsync(string sourceFile, string language = "pt", CancellationToken cancellationToken = default);
    }
}
