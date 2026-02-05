import mmap
import json
import time

MAP_NAME = "MySharedMemory"
MAP_SIZE = 4096


def main():
    print(f"[PythonMemoryReader] MMF '{MAP_NAME}' okunuyor ({MAP_SIZE} byte).")
    print("[PythonMemoryReader] Okumaya başlıyor... Durdurmak için Ctrl+C")
    print()

    mm = mmap.mmap(-1, MAP_SIZE, tagname=MAP_NAME, access=mmap.ACCESS_READ)

    try:
        while True:
            mm.seek(0)
            raw = mm.read(MAP_SIZE)

            # Null byte'ları temizle
            raw = raw.replace(b"\x00", b"")

            if not raw:
                print("[BOŞ] Henüz veri yok.")
                time.sleep(1)
                continue

            try:
                text = raw.decode("utf-8")
                data = json.loads(text)
                t = data.get("time", "?")
                r = data.get("random", "?")
                m = data.get("message", "?")
                print(f"[TIME] -> {t} | RANDOM -> {r} | MESSAGE -> {m}")
            except (json.JSONDecodeError, UnicodeDecodeError) as e:
                print(f"[HATA] Veri parse edilemedi: {e}")

            time.sleep(1)
    except KeyboardInterrupt:
        print("\nDurduruldu.")
    finally:
        mm.close()


if __name__ == "__main__":
    main()

