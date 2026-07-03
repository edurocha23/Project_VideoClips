using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using ClipMaster.Services.Services;
using ClipMaster.Services.Interfaces;

namespace ClipMaster.App.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly IFFmpegService _ffmpegService;
        private readonly IYouTubeService _youTubeService;

        public MainWindow()
        {
            InitializeComponent();

            // Injeção simples por enquanto; em fases posteriores usar DI container
            _ffmpegService = new FFmpegService();
            _youTubeService = new YouTubeService();

            // DataContext básico para MVVM (esqueleto)
            DataContext = new ViewModels.MainViewModel();

            PlayButton.Click += (s, e) => PreviewPlayer.Play();
            PauseButton.Click += (s, e) => PreviewPlayer.Pause();
            SelectLocalButton.Click += SelectLocalButton_Click;
            GenerateCutsButton.Click += GenerateCutsButton_Click;
            DownloadButton.Click += DownloadButton_Click;
        }

        private async void DownloadButton_Click(object sender, RoutedEventArgs e)
        {
            var url = UrlTextBox.Text?.Trim();
            if (string.IsNullOrWhiteSpace(url))
            {
                MessageBox.Show("Cole uma URL do YouTube.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dlg = new SaveFileDialog { Filter = "Vídeo MP4|*.mp4|Todos|*.*", FileName = "download.mp4" };
            if (dlg.ShowDialog(this) != true) return;

            ProgressText.Text = "Baixando...";
            try
            {
                await Task.Run(() => _youTubeService.DownloadAsync(url, dlg.FileName));
                ProgressText.Text = "Download concluído";
                LoadPreview(dlg.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Falha no download: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                ProgressText.Text = "Erro no download";
            }
        }

        private void SelectLocalButton_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "Vídeos|*.mp4;*.mov;*.avi;*.mkv;*.webm|Todos|*.*" };
            if (dlg.ShowDialog(this) != true) return;
            LoadPreview(dlg.FileName);
        }

        private void LoadPreview(string path)
        {
            try
            {
                PreviewPlayer.Source = new Uri(path);
                PreviewPlayer.LoadedBehavior = MediaState.Manual;
                PreviewPlayer.UnloadedBehavior = MediaState.Stop;
                ProgressText.Text = System.IO.Path.GetFileName(path);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Não foi possível carregar o vídeo: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void GenerateCutsButton_Click(object sender, RoutedEventArgs e)
        {
            // Selecionar pasta de saída
            var dlg = new System.Windows.Forms.FolderBrowserDialog { Description = "Selecione a pasta de saída para os cortes" };
            var result = dlg.ShowDialog();
            if (result != System.Windows.Forms.DialogResult.OK) return;

            var outputFolder = dlg.SelectedPath;

            // Determinar duração do corte
            if (!int.TryParse(CustomCutTextBox.Text, out var customValue))
            {
                if (CutDurationComboBox.SelectedItem is ComboBoxItem item && int.TryParse(item.Content.ToString(), out var v))
                {
                    customValue = v;
                }
                else
                {
                    MessageBox.Show("Escolha a duração do corte.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            if (PreviewPlayer.Source == null)
            {
                MessageBox.Show("Carregue um vídeo antes de gerar cortes.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Obter caminho do arquivo de origem — se for URI file://
            var source = PreviewPlayer.Source.LocalPath;
            if (!File.Exists(source))
            {
                MessageBox.Show("Arquivo de origem não encontrado.", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Obter duração usando MediaElement's NaturalDuration se disponível
            var duration = PreviewPlayer.NaturalDuration.HasTimeSpan ? PreviewPlayer.NaturalDuration.TimeSpan : TimeSpan.Zero;
            if (duration == TimeSpan.Zero)
            {
                MessageBox.Show("Não foi possível determinar a duração do vídeo. Tente reproduzi-lo primeiro.", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            ProgressText.Text = "Gerando cortes...";

            try
            {
                var totalSeconds = (int)duration.TotalSeconds;
                var count = (int)Math.Ceiling(totalSeconds / (double)customValue);

                var cts = new CancellationTokenSource();

                for (int i = 0; i < count; i++)
                {
                    var startSeconds = i * customValue;
                    var start = TimeSpan.FromSeconds(startSeconds).ToString(@"hh\:mm\:ss");
                    var dest = Path.Combine(outputFolder, $"clip_{(i + 1):D3}.mp4");
                    await _ffmpegService.CutAsync(source, dest, start, customValue, cts.Token);

                    ProgressBar.Value = (i + 1) * 100.0 / count;
                }

                ProgressText.Text = "Cortes concluídos";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Falha ao gerar cortes: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                ProgressText.Text = "Erro ao gerar cortes";
            }
        }
    }
}
