using System.IO.MemoryMappedFiles;
using System.Text;
using System.Text.Json;

const string MapName = "MySharedMemory";
const int MapSize = 4096;

using var mmf = MemoryMappedFile.CreateOrOpen(MapName, MapSize);
using var accessor = mmf.CreateViewAccessor(0, MapSize);

var jsonOptions = new JsonSerializerOptions { WriteIndented = false };
var buffer = new byte[MapSize];

Console.WriteLine($"[DotnetMemoryWriter] MMF '{MapName}' oluşturuldu ({MapSize} byte).");
Console.WriteLine("[DotnetMemoryWriter] Yazmaya başlıyor... Durdurmak için Ctrl+C");
Console.WriteLine();

while (true)
{
    var payload = new
    {
        time = DateTime.UtcNow.ToString("o"),
        random = Random.Shared.Next(0, 1_000_000),
        message = "Hello from .NET 10"
    };

    var json = JsonSerializer.Serialize(payload, jsonOptions);
    var jsonBytes = Encoding.UTF8.GetBytes(json);

    // Buffer'ı null byte ile temizle
    Array.Clear(buffer, 0, buffer.Length);
    // JSON byte'larını buffer'a kopyala
    Array.Copy(jsonBytes, buffer, jsonBytes.Length);
    // Buffer'ı MMF'e yaz
    accessor.WriteArray(0, buffer, 0, buffer.Length);

    Console.WriteLine($"[YAZILDI] {json}");

    Thread.Sleep(1000);
}

