using System.Threading;
using System.Threading.Tasks;

namespace ClipMaster.Services.Interfaces
{
    /// <summary>
    /// Serviço para interação com FFmpeg (execução de comandos, cortes, renderização).
    /// </summary>
    public interface IFFmpegService
    {
        /// <summary>
        /// Corta um segmento do arquivo de origem e salva no destino.
        /// Implementação deve chamar FFmpeg externamente.
        /// </summary>
        /// <param name="source">Arquivo de entrada</param>
        /// <param name="destination">Arquivo de saída</param>
        /// <param name="start">Tempo de início (hh:mm:ss)</param>
        /// <param name="duration">Duração em segundos</param>
        /// <param name="cancellationToken">Token de cancelamento</param>
        Task CutAsync(string source, string destination, string start, double duration, System.IProgress<double>? progress = null, System.Threading.CancellationToken cancellationToken = default);
    }
}
