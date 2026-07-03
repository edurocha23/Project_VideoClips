using System;

namespace ClipMaster.Core.Models
{
    /// <summary>
    /// Representa metadados de um arquivo de vídeo.
    /// </summary>
    public class VideoMetadata
    {
        /// <summary>
        /// Caminho local do arquivo ou URL de origem.
        /// </summary>
        public string Source { get; set; } = string.Empty;

        /// <summary>
        /// Largura em pixels.
        /// </summary>
        public int Width { get; set; }

        /// <summary>
        /// Altura em pixels.
        /// </summary>
        public int Height { get; set; }

        /// <summary>
        /// Número de frames por segundo.
        /// </summary>
        public double Fps { get; set; }

        /// <summary>
        /// Duração total em segundos.
        /// </summary>
        public TimeSpan Duration { get; set; }

        /// <summary>
        /// Bitrate aproximado em kbps.
        /// </summary>
        public int BitrateKbps { get; set; }
    }
}
