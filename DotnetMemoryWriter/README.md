# DotnetMemoryWriter

RAM üzerinde Memory-Mapped File (MMF) kullanarak JSON veri yazan .NET 10 Console uygulaması.

Bu uygulama `Global\MySharedMemory` adlı 4096 byte'lık bir paylaşımlı bellek alanı oluşturur ve her saniye güncel zaman, rastgele sayı ve mesaj içeren bir JSON nesnesi yazar. Yazılan veri aynı MMF'i okuyan herhangi bir süreç (örneğin PythonMemoryReader) tarafından gerçek zamanlı olarak okunabilir.

## Gereksinimler

- .NET 10 SDK

## Çalıştırma

```bash
dotnet run
```

> **Not:** `Global\` prefix'li MMF kullanıldığı için Windows'ta uygulamayı **yönetici (Administrator)** olarak çalıştırmanız gerekebilir.

