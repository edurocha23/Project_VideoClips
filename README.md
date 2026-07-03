# ClipMaster

Projeto ClipMaster - editor automático de vídeos curtos (scaffold inicial).

Arquitetura: .NET 9, WPF, MVVM, MaterialDesignInXaml, CommunityToolkit.Mvvm.

Estrutura inicial criada com projetos:
- src/ClipMaster.App (WPF)
- src/ClipMaster.Core (models)
- src/ClipMaster.Services (serviços: FFmpeg, yt-dlp stubs)

Instruções rápidas:
1. Instale .NET 9 SDK.
2. Garanta que ffmpeg e yt-dlp estejam no PATH ou configure o caminho nas implementações de serviço.
3. Abra a pasta `src/ClipMaster.App` no Visual Studio ou rode `dotnet restore` e `dotnet build` nos projetos.

OBS: Este é um scaffold inicial. Muitas funcionalidades (Whisper, GUI de legendas, estilos, plugins, testes) serão adicionadas em próximas iterações.
