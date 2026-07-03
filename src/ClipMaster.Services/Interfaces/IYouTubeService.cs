using System.Threading;
using System.Threading.Tasks;

namespace ClipMaster.Services.Interfaces
{
    /// <summary>
    /// Serviço responsável por download de vídeos via YouTube (yt-dlp).
    /// </summary>
    public interface IYouTubeService
    {
        /// <summary>
        /// Baixa um vídeo do YouTube para o caminho destino.
        /// Implementação deve usar yt-dlp para baixar localmente.
        /// </summary>
        /// <param name="url">URL do YouTube</param>
        /// <param name="destinationPath">Arquivo de saída (com extensão)</param>
        /// <param name="cancellationToken">Token de cancelamento</param>
        Task<string> DownloadAsync(string url, string destinationPath, CancellationToken cancellationToken = default);
    }
}
