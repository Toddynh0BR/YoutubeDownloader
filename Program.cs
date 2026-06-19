using YoutubeExplode;
using YoutubeExplode.Videos.Streams;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    WebRootPath = "wwwroot" // relativo ao diretório do projeto, não do executável
});

var app = builder.Build();

app.UseStaticFiles();

Directory.CreateDirectory("wwwroot/downloads");

app.MapGet("/", () => "Servidor Rodando localmente");

var youtube = new YoutubeClient();

app.MapPost("/download", async (DownloadRequest request) => {   
    Console.WriteLine($"Iniciando download: {request.YouTube_id}");

    var swTotal = Stopwatch.StartNew();

    var sw = Stopwatch.StartNew();
    var manifest = await youtube.Videos.Streams.GetManifestAsync(request.YouTube_id);
    Console.WriteLine($"GetManifest: {sw.ElapsedMilliseconds}ms");
    sw.Restart();

    var audio = manifest.GetAudioOnlyStreams().GetWithHighestBitrate();
    Console.WriteLine($"GetAudio: {sw.ElapsedMilliseconds}ms");
    sw.Restart();

    if (audio is null)
        return Results.BadRequest("Nenhum áudio disponível.");

    var fileName = $"{request.YouTube_id}.{audio.Container.Name}";
    var filePath = Path.GetFullPath($"wwwroot/downloads/{fileName}");

    await youtube.Videos.Streams.DownloadAsync(audio, filePath);
    Console.WriteLine($"Download: {sw.ElapsedMilliseconds}ms");

    Console.WriteLine($"Total: {swTotal.ElapsedMilliseconds}ms");
    Console.WriteLine($"Download concluído: {fileName}");

    return Results.Ok(new { 
        file = $"/downloads/{fileName}"
    });
});

app.Run();

record DownloadRequest(string YouTube_id);