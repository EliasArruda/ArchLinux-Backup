using System.Diagnostics;
using YoutubeExplode;
using YoutubeExplode.Videos.Streams;

var youtube = new YoutubeClient();

Console.Write("https://www.youtube.com/watch?v=lCKU-tI-upI&list=RDlCKU-tI-upI&start_radio=1");
var url = Console.ReadLine()!;

// 1. Descobre os streams disponíveis
var manifest = await youtube.Videos.Streams.GetManifestAsync(url);

// 2. Pega o melhor stream somente de áudio
var audioInfo = manifest
    .GetAudioOnlyStreams()
    .GetWithHighestBitrate();

Console.WriteLine();
Console.WriteLine($"Container: {audioInfo.Container}");
Console.WriteLine($"Bitrate:   {audioInfo.Bitrate}");
Console.WriteLine();
Console.WriteLine("Tocando...");

// 3. Abre o stream sem salvar em arquivo
await using var youtubeStream =
    await youtube.Videos.Streams.GetAsync(audioInfo);

// 4. Inicia ffplay lendo pela entrada padrão
var process = new Process
{
    StartInfo = new ProcessStartInfo
    {
        FileName = "ffplay",

        Arguments = "-nodisp -autoexit -i pipe:0",

        RedirectStandardInput = true,
        UseShellExecute = false,
        CreateNoWindow = true
    }
};

process.Start();

// 5. YouTube -> Stream -> stdin do FFmpeg
await youtubeStream.CopyToAsync(
    process.StandardInput.BaseStream
);

process.StandardInput.Close();

await process.WaitForExitAsync();
