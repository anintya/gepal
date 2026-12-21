using UnityEngine;

/// <summary>
/// Menyimpan data sementara antar tahap Level 2 (Tahap 1: Hemat Listrik -> Tahap 2: Hemat Air).
/// - Hanya di-reset saat memulai Tahap 1 (Hemat Listrik).
/// - Hanya disimpan saat Tahap 1 berhasil selesai (timer habis dengan nyawa > 0, atau semua target ketemu jika opsi aktif).
/// - Tidak ditimpa di Tahap 2 sehingga tombol Ulangi di Tahap 2 tetap menjaga skor Tahap 1 tanpa menggandakannya.
/// </summary>
public static class Level2SessionData
{
    public static int skorTersimpan = 0;
    public static int nyawaTersimpan = 3;

    public static void ResetData(int nyawaAwal)
    {
        skorTersimpan = 0;
        nyawaTersimpan = Mathf.Max(1, nyawaAwal);
    }

    public static void SimpanHasilTahapListrik(int skorAkhirListrik, int sisaNyawaListrik)
    {
        skorTersimpan = Mathf.Max(0, skorAkhirListrik);
        nyawaTersimpan = Mathf.Max(1, sisaNyawaListrik);
    }
}
