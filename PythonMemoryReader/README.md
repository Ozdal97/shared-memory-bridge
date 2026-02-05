# PythonMemoryReader

RAM üzerinde Memory-Mapped File (MMF) kullanarak paylaşımlı bellekten JSON veri okuyan Python uygulaması.

Bu uygulama `Global\MySharedMemory` adlı 4096 byte'lık paylaşımlı bellek alanını her saniye okur, null byte'ları temizler, UTF-8 decode eder, JSON parse eder ve konsola formatlı şekilde yazdırır. DotnetMemoryWriter ile birlikte çalışacak şekilde tasarlanmıştır.

## Gereksinimler

- Python 3.14

## Çalıştırma

```bash
python main.py
```

> **Not:** Önce DotnetMemoryWriter'ın çalışıyor olması gerekir, aksi halde MMF henüz oluşturulmamış olacağından hata alırsınız.

