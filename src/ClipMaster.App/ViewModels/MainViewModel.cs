using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using System.Threading;
using ClipMaster.Services.Interfaces;
using ClipMaster.Services.Services;

namespace ClipMaster.App.ViewModels
{
    /// <summary>
    /// ViewModel principal com comandos assíncronos (esqueleto).
    /// </summary>
    public class MainViewModel : ObservableObject
    {
        private string _youTubeUrl = string.Empty;
        private double _progress;
        private string _progressText = "Aguardando";

        public string YouTubeUrl
        {
            get => _youTubeUrl;
            set => SetProperty(ref _youTubeUrl, value);
        }

        public double Progress
        {
            get => _progress;
            set => SetProperty(ref _progress, value);
        }

        public string ProgressText
        {
            get => _progressText;
            set => SetProperty(ref _progressText, value);
        }

        // Commands (ainda não ligados automaticamente na View)
        public IAsyncRelayCommand? DownloadCommand { get; }
        public IAsyncRelayCommand? GenerateCutsCommand { get; }

        // Serviços (padrão simples; substituir por DI no futuro)
        private readonly IYouTubeService _youTubeService;
        private readonly IFFmpegService _ffmpegService;

        public MainViewModel()
        {
            _youTubeService = new YouTubeService();
            _ffmpegService = new FFmpegService();

            DownloadCommand = new AsyncRelayCommand<string?>(DownloadAsync);
            GenerateCutsCommand = new AsyncRelayCommand<string?>(GenerateCutsAsync);
        }

        private async Task DownloadAsync(string? destinationPath, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(YouTubeUrl) || string.IsNullOrWhiteSpace(destinationPath)) return;
            ProgressText = "Baixando...";
            await _youTubeService.DownloadAsync(YouTubeUrl, destinationPath, ct);
            ProgressText = "Download concluído";
        }

        private async Task GenerateCutsAsync(string? sourcePath, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(sourcePath)) return;
            // Lógica de cortes será implementada aqui (receber parâmetros via binding)
            ProgressText = "Gerando cortes (stub)...";
            await Task.Delay(500, ct);
            ProgressText = "Concluído";
        }
    }
}

