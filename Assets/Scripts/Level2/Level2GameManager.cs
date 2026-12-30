using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum ModeTahapLevel2
{
    HematListrik = 0,
    HematAir = 1
}

public class Level2GameManager : MonoBehaviour
{
    public static Level2GameManager Instance { get; private set; }

    [Header("1. Mode Tahap Level 2 (2 Tahap Berurutan)")]
    [Tooltip("Pilih tahap yang dijalankan oleh scene ini: HematListrik (Tahap 1) atau HematAir (Tahap 2)")]
    public ModeTahapLevel2 modeTahap = ModeTahapLevel2.HematListrik;

    [Tooltip("Jika aktif, otomatis mendeteksi mode tahap berdasarkan nama scene aktif (HematListrik / HematAir)")]
    public bool deteksiModeOtomatisDariNamaScene = true;

    [Tooltip("Khusus Tahap 1 (Listrik): Jumlah objek pemborosan listrik yang harus ditemukan agar langsung memunculkan LanjutAirPanel (default: 5; isi 0 untuk menonaktifkan batas ini)")]
    public int targetTemuanLanjutAir = 5;

    [Tooltip("Khusus Tahap 1 (Listrik): Centang TRUE jika ingin langsung lanjut saat semua target listrik ketemu (dipakai bila targetTemuanLanjutAir = 0).")]
    public bool lanjutLangsungJikaSemuaListrikKetemu = false;

    [Tooltip("Khusus Tahap 2 (Air): Default TRUE agar sisa nyawa dari tahap Listrik langsung dibawa ke tahap Air (tidak bertambah/reset).")]
    public bool selaluBawaSisaNyawaDariListrik = true;

    [Header("2. Pengaturan Aturan Permainan & Skor")]
    [Tooltip("Skor yang diperoleh setiap mematikan 1 titik pemborosan")]
    public int poinPemborosanBenar = 25;

    [Tooltip("Pengurangan skor saat salah mengklik perangkat jebakan (decoy)")]
    public int penaltiKlikJebakan = 10;

    [Tooltip("Durasi waktu permainan dalam detik (default: 60 detik / 01:00)")]
    public float durasiWaktuDetik = 60f;

    [Tooltip("Jumlah nyawa hati maksimal di awal permainan")]
    public int nyawaMaksimal = 3;

    [Header("3. Ambang Perolehan Bintang (Skor Gabungan Listrik + Air)")]
    [Tooltip("Minimal skor gabungan untuk mendapatkan 3 Bintang (default: 180)")]
    public int minimalSkorBintang3 = 180;

    [Tooltip("Minimal skor gabungan untuk mendapatkan 2 Bintang (default: 100; di bawah ini mendapat 1 Bintang)")]
    public int minimalSkorBintang2 = 100;

    [Header("4. Referensi UI HUD (Skor, Progres, Timer, Nyawa)")]
    public TextMeshProUGUI teksSkor;
    public TextMeshProUGUI teksProgres;
    public TextMeshProUGUI teksTimer;

    [Tooltip("Opsional: Daftar GameObject ikon hati (3 hati). Akan disembunyikan bertahap jika spriteHatiKosong tidak diisi.")]
    public GameObject[] objekNyawaHati;

    [Tooltip("Opsional: Daftar komponen UI Image ikon hati (3 hati) untuk mengganti sprite hati merah/abu.")]
    public Image[] gambarNyawaHati;
    public Sprite spriteHatiPenuh;
    public Sprite spriteHatiKosong;

    [Header("5. Pengaturan Tombol & Panel Pause")]
    public Button tombolPause;
    public GameObject panelPause;
    public Button tombolLanjutPause;
    public Image gambarTombolPause;
    public Sprite ikonPauseJalan;
    public Sprite ikonPauseBerhenti;

    [Header("6. Navigasi Scene Level 2")]
    [Tooltip("Nama scene Tahap 1 (Hemat Listrik)")]
    public string sceneHematListrik = "Level2_GameHematListrik";

    [Tooltip("Nama scene Tahap 2 (Hemat Air)")]
    public string sceneHematAir = "Level2_GameHematAir";

    [Tooltip("Nama scene tujuan setelah menang di Tahap 2 (Hemat Air)")]
    public string sceneKuis = "Level2_Kuis";

    [Tooltip("Nama scene tujuan saat menekan tombol Kembali ke Menu")]
    public string sceneMenu = "MenuUtama";

    [Tooltip("Nama scene yang dimuat saat tombol Ulangi di Panel Kalah ditekan (default: Level2_GameHematListrik untuk mengulang dari awal Level 2)")]
    public string sceneUlangiSaatKalah = "Level2_GameHematListrik";

    [Header("7. Panel Lanjut ke Hemat Air (Khusus Tahap 1 - Null-Safe)")]
    [Tooltip("Panel yang muncul saat target temuan listrik tercapai atau timer Tahap 1 habis dengan nyawa > 0 (otomatis mencari 'LanjutAirPanel').")]
    public GameObject panelLanjutAir;
    public TextMeshProUGUI teksSkorSementaraLanjutAir;
    public TextMeshProUGUI teksWaktuLanjutAir;
    public Button tombolLanjutKeAir;
    public Button tombolUlangiLanjutAir;
    public Button tombolMenuLanjutAir;

    [Header("8. Panel Menang (Khusus Tahap 2 - Null-Safe)")]
    public GameObject panelMenang;
    public TextMeshProUGUI teksSkorMenang;
    public TextMeshProUGUI teksWaktuMenang;
    public TextMeshProUGUI teksBintangMenang;

    [Tooltip("Opsional: 3 GameObject bintang pada PanelMenang yang diaktifkan sesuai jumlah bintang (1-3)")]
    public GameObject[] objekBintangMenang;

    [Tooltip("Opsional: 3 UI Image bintang pada PanelMenang yang diwarnai kuning/abu sesuai jumlah bintang (1-3)")]
    public Image[] gambarBintangMenang;
    public Color warnaBintangAktif = new Color(1f, 0.84f, 0f, 1f);
    public Color warnaBintangNonaktif = new Color(0.72f, 0.72f, 0.72f, 0.65f);

    public Button tombolLanjutMenang;
    public Button tombolUlangiMenang;
    public Button tombolMenuMenang;

    [Header("9. Panel Kalah / Game Over (Dipakai di Kedua Tahap - Null-Safe)")]
    public GameObject panelKalah;
    public TextMeshProUGUI teksSkorKalah;
    public TextMeshProUGUI teksAlasanKalah;
    public Button tombolUlangiKalah;
    public Button tombolMenuKalah;

    [Header("10. Feedback Karakter Gepi / Pendamping (Opsional & Null-Safe)")]
    public TextMeshProUGUI teksDialogGepi;
    [TextArea(1, 2)]
    public string pesanAwalListrik = "Matikan perangkat listrik yang menyala sia-sia di ruangan kosong!";
    [TextArea(1, 2)]
    public string pesanAwalAir = "Matikan semua keran air yang dibiarkan meluap tanpa dipakai!";
    public Image gambarEkspresiGepi;
    public Sprite spriteGepiDiam;
    public Sprite spriteGepiHore;
    public Sprite spriteGepiMenangis;
    public float durasiEkspresiReaksi = 1.8f;

    [Header("11. Audio Efek Suara / SFX (Opsional & Null-Safe)")]
    public AudioSource audioSourceSfx;
    public AudioClip sfxBenar;
    public AudioClip sfxSalah;
    public AudioClip sfxMenang;
    public AudioClip sfxKalah;

    [Header("12. Prefab Floating Text & Blur Background (Opsional)")]
    public FloatingFeedbackText prefabFloatingFeedback;

    [Tooltip("Opsional: Gambar background tahap aktif yang akan diblur saat Panel Lanjut / Menang / Kalah muncul (otomatis dicari jika kosong)")]
    public Image gambarBackgroundTahap;
    public Sprite spriteBackgroundTahap;
    public Image blurOverlayLanjutAir;
    public Image blurOverlayMenang;
    public Image blurOverlayKalah;
    public RawImage blurOverlayKalahRaw;

    [Header("Status Runtime (Read-Only)")]
    [SerializeField] private int skorSaatIni = 0;
    [SerializeField] private int nyawaSaatIni = 3;
    [SerializeField] private float sisaWaktu = 60f;
    [SerializeField] private int jumlahDitemukan = 0;
    [SerializeField] private int totalTargetPemborosan = 0;
    [SerializeField] private bool permainanBerakhir = false;
    [SerializeField] private bool berakhirKarenaKalah = false;
    [SerializeField] private bool sedangPause = false;

    private readonly List<EnergyHotspot> semuaHotspot = new List<EnergyHotspot>();
    private Coroutine coroutineResetEkspresiGepi;
    private Texture2D cacheTextureBgBlur;
    private Sprite cacheSpriteBgBlur;

    public int SkorSaatIni => skorSaatIni;
    public int NyawaSaatIni => nyawaSaatIni;
    public int JumlahDitemukan => jumlahDitemukan;
    public int TotalTargetPemborosan => totalTargetPemborosan;
    public bool PermainanBerakhir => permainanBerakhir;
    public bool BerakhirKarenaKalah => berakhirKarenaKalah;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Time.timeScale = 1f;

        DeteksiModeTahapJikaAktif();

        // Salin otomatis referensi UI (Skor, Timer, Nyawa, Panel Menang/Kalah, dll.) dari GameManager sebelumnya
        SalinReferensiDariGameManagerSebelumnya();
        CariReferensiUIOtomatisJikaKosong();
        PastikanAudioSourceSfxAda();

        // Matikan GameManager lama (Level 1) jika masih terbawa di scene hasil duplikasi agar timer/panel tidak bentrok
        NonaktifkanGameManagerLamaJikaAda();
    }

#if UNITY_EDITOR
    private void Reset()
    {
        DeteksiModeTahapJikaAktif();
        SalinReferensiDariGameManagerSebelumnya();
        CariReferensiUIOtomatisJikaKosong();
    }

    private void OnValidate()
    {
        if (!Application.isPlaying && deteksiModeOtomatisDariNamaScene)
        {
            DeteksiModeTahapJikaAktif();
        }
    }
#endif

    private void Start()
    {
        MulaiPermainanBaru();
    }

    private void Update()
    {
        if (permainanBerakhir || sedangPause || Time.timeScale <= 0f)
        {
            return;
        }

        if (sisaWaktu > 0f)
        {
            sisaWaktu -= Time.deltaTime;
            if (sisaWaktu <= 0f)
            {
                sisaWaktu = 0f;
                PerbaruiTampilanTimer();
                TanganiTimerHabis();
                return;
            }

            PerbaruiTampilanTimer();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        if (cacheSpriteBgBlur != null)
        {
            Destroy(cacheSpriteBgBlur);
            cacheSpriteBgBlur = null;
        }

        if (cacheTextureBgBlur != null)
        {
            Destroy(cacheTextureBgBlur);
            cacheTextureBgBlur = null;
        }
    }

    private void DeteksiModeTahapJikaAktif()
    {
        if (!deteksiModeOtomatisDariNamaScene)
        {
            return;
        }

        Scene sceneAktif = SceneManager.GetActiveScene();
        if (!sceneAktif.IsValid() || string.IsNullOrEmpty(sceneAktif.name))
        {
            return;
        }

        string namaScene = sceneAktif.name;
        if ((!string.IsNullOrEmpty(sceneHematAir) &&
             string.Equals(namaScene, sceneHematAir, System.StringComparison.OrdinalIgnoreCase)) ||
            namaScene.IndexOf("HematAir", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
            namaScene.IndexOf("Air", System.StringComparison.OrdinalIgnoreCase) >= 0)
        {
            modeTahap = ModeTahapLevel2.HematAir;
        }
        else if ((!string.IsNullOrEmpty(sceneHematListrik) &&
                  string.Equals(namaScene, sceneHematListrik, System.StringComparison.OrdinalIgnoreCase)) ||
                 namaScene.IndexOf("Listrik", System.StringComparison.OrdinalIgnoreCase) >= 0)
        {
            modeTahap = ModeTahapLevel2.HematListrik;
        }
    }

    // =====================================================
    // AUTO-WIRING REFERENSI UI DARI GAMEMANAGER SEBELUMNYA
    // =====================================================

    [ContextMenu("Salin Otomatis UI dari GameManager Sebelumnya")]
    public void SalinReferensiDariGameManagerSebelumnya()
    {
        GameManager gmLama = GetComponent<GameManager>();
        if (gmLama == null)
        {
            gmLama = FindFirstObjectByType<GameManager>(FindObjectsInactive.Include);
        }

        if (gmLama == null)
        {
            return;
        }

        // 1. UI HUD: Skor, Timer, Nyawa Hati
        if (teksSkor == null && gmLama.teksSkor != null)
        {
            teksSkor = gmLama.teksSkor;
        }

        if (teksTimer == null && gmLama.teksTimer != null)
        {
            teksTimer = gmLama.teksTimer;
        }

        if ((gambarNyawaHati == null || gambarNyawaHati.Length == 0) &&
            gmLama.slotHati != null && gmLama.slotHati.Length > 0)
        {
            gambarNyawaHati = (Image[])gmLama.slotHati.Clone();
        }

        if (spriteHatiPenuh == null && gmLama.spriteHatiMerah != null)
        {
            spriteHatiPenuh = gmLama.spriteHatiMerah;
        }

        if (spriteHatiKosong == null && gmLama.spriteHatiAbu != null)
        {
            spriteHatiKosong = gmLama.spriteHatiAbu;
        }

        // 2. Panel Menang & Tombolnya
        if (panelMenang == null && gmLama.winnerPanel != null)
        {
            panelMenang = gmLama.winnerPanel;
        }

        if (teksSkorMenang == null && gmLama.teksSkorWinner != null)
        {
            teksSkorMenang = gmLama.teksSkorWinner;
        }

        if (teksWaktuMenang == null && gmLama.teksSisaWaktuWinner != null)
        {
            teksWaktuMenang = gmLama.teksSisaWaktuWinner;
        }

        if ((gambarBintangMenang == null || gambarBintangMenang.Length == 0) &&
            gmLama.slotBintangWinner != null && gmLama.slotBintangWinner.Length > 0)
        {
            gambarBintangMenang = (Image[])gmLama.slotBintangWinner.Clone();
        }

        if (tombolLanjutMenang == null && gmLama.tombolLanjutKuis != null)
        {
            tombolLanjutMenang = gmLama.tombolLanjutKuis;
        }

        if (tombolUlangiMenang == null && gmLama.tombolReplyWinner != null)
        {
            tombolUlangiMenang = gmLama.tombolReplyWinner;
        }

        if (tombolMenuMenang == null && gmLama.tombolHomeWinner != null)
        {
            tombolMenuMenang = gmLama.tombolHomeWinner;
        }

        // 3. Panel Kalah & Tombolnya
        if (panelKalah == null && gmLama.gameOverPanel != null)
        {
            panelKalah = gmLama.gameOverPanel;
        }

        if (tombolUlangiKalah == null && gmLama.tombolRetry != null)
        {
            tombolUlangiKalah = gmLama.tombolRetry;
        }

        if (tombolMenuKalah == null && gmLama.tombolHome != null)
        {
            tombolMenuKalah = gmLama.tombolHome;
        }

        // 4. Karakter / Ekspresi & Audio (Opsional)
        if (gambarEkspresiGepi == null && gmLama.karakterImage != null)
        {
            gambarEkspresiGepi = gmLama.karakterImage;
        }

        bool pakaiFemale = string.Equals(
            PlayerPrefs.GetString("SelectedCharacter", "Male"),
            "Female",
            System.StringComparison.OrdinalIgnoreCase
        );

        if (spriteGepiDiam == null)
        {
            spriteGepiDiam = (pakaiFemale && gmLama.spriteSenyumFemale != null)
                ? gmLama.spriteSenyumFemale
                : gmLama.spriteSenyum;
        }

        if (spriteGepiHore == null)
        {
            spriteGepiHore = (pakaiFemale && gmLama.spriteHoreFemale != null)
                ? gmLama.spriteHoreFemale
                : gmLama.spriteHore;
        }

        if (spriteGepiMenangis == null)
        {
            spriteGepiMenangis = (pakaiFemale && gmLama.spriteNangisFemale != null)
                ? gmLama.spriteNangisFemale
                : gmLama.spriteNangis;
        }

        if (audioSourceSfx == null && gmLama.audioSourceEkspresi != null)
        {
            audioSourceSfx = gmLama.audioSourceEkspresi;
        }

        if (sfxBenar == null && gmLama.suaraHore != null)
        {
            sfxBenar = gmLama.suaraHore;
        }

        if (sfxSalah == null && gmLama.suaraNangis != null)
        {
            sfxSalah = gmLama.suaraNangis;
        }

        // 5. Overlay blur pada Panel Menang & Game Over
        if (blurOverlayMenang == null && gmLama.winnerBlurOverlayImage != null)
        {
            blurOverlayMenang = gmLama.winnerBlurOverlayImage;
        }

        if (blurOverlayKalah == null && gmLama.blurOverlayImage != null)
        {
            blurOverlayKalah = gmLama.blurOverlayImage;
        }

        if (blurOverlayKalahRaw == null && gmLama.blurOverlayRawImage != null)
        {
            blurOverlayKalahRaw = gmLama.blurOverlayRawImage;
        }
    }

    public void CariReferensiUIOtomatisJikaKosong()
    {
        if (panelLanjutAir == null)
        {
            panelLanjutAir = CariObjekDiSceneTermasukNonaktif("LanjutAirPanel")
                ?? CariObjekDiSceneTermasukNonaktif("PanelLanjutAir")
                ?? CariObjekDiSceneTermasukNonaktif("Panel_LanjutAir")
                ?? CariObjekDiSceneTermasukNonaktif("panelLanjutAir")
                ?? CariObjekDenganKataKunciTermasukNonaktif("lanjutair");
        }

        if (panelMenang == null)
        {
            panelMenang = CariObjekDiSceneTermasukNonaktif("WinnerPanel")
                ?? CariObjekDiSceneTermasukNonaktif("Panel_Menang")
                ?? CariObjekDiSceneTermasukNonaktif("PanelMenang");
        }

        if (panelKalah == null)
        {
            panelKalah = CariObjekDiSceneTermasukNonaktif("GameOverPanel")
                ?? CariObjekDiSceneTermasukNonaktif("panelGameOver")
                ?? CariObjekDiSceneTermasukNonaktif("PanelKalah");
        }

        if (panelLanjutAir != null)
        {
            Transform tBlurAir = panelLanjutAir.transform.Find("BlurOverlay");
            if (tBlurAir != null && blurOverlayLanjutAir == null)
            {
                blurOverlayLanjutAir = tBlurAir.GetComponent<Image>();
            }

            Button[] tombolAir = panelLanjutAir.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < tombolAir.Length; i++)
            {
                Button b = tombolAir[i];
                if (b == null) continue;
                string bn = b.gameObject.name.ToLowerInvariant();
                if (tombolLanjutKeAir == null && (bn.Contains("lanjut") || bn.Contains("next") || bn.Contains("air")))
                {
                    tombolLanjutKeAir = b;
                }
                else if (tombolUlangiLanjutAir == null && (bn.Contains("reply") || bn.Contains("retry") || bn.Contains("ulang")))
                {
                    tombolUlangiLanjutAir = b;
                }
                else if (tombolMenuLanjutAir == null && (bn.Contains("home") || bn.Contains("menu")))
                {
                    tombolMenuLanjutAir = b;
                }
            }

            if (teksSkorSementaraLanjutAir == null || teksWaktuLanjutAir == null)
            {
                TextMeshProUGUI[] teksAir = panelLanjutAir.GetComponentsInChildren<TextMeshProUGUI>(true);
                for (int i = 0; i < teksAir.Length; i++)
                {
                    TextMeshProUGUI tmp = teksAir[i];
                    if (tmp == null) continue;
                    string n = tmp.gameObject.name.ToLowerInvariant();
                    if (teksSkorSementaraLanjutAir == null && (n.Contains("skor") || n.Contains("score")))
                    {
                        teksSkorSementaraLanjutAir = tmp;
                    }
                    else if (teksWaktuLanjutAir == null && (n.Contains("waktu") || n.Contains("timer") || n.Contains("time") || n.Contains("sisa")))
                    {
                        teksWaktuLanjutAir = tmp;
                    }
                }
            }
        }

        if (panelMenang != null)
        {
            Transform tBlurWin = panelMenang.transform.Find("BlurOverlay");
            if (tBlurWin != null && blurOverlayMenang == null)
            {
                blurOverlayMenang = tBlurWin.GetComponent<Image>();
            }

            Button[] tombolMenang = panelMenang.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < tombolMenang.Length; i++)
            {
                Button b = tombolMenang[i];
                if (b == null) continue;
                string bn = b.gameObject.name.ToLowerInvariant();
                if (tombolUlangiMenang == null && (bn.Contains("reply") || bn.Contains("retry") || bn.Contains("ulang")))
                {
                    tombolUlangiMenang = b;
                }
                else if (tombolMenuMenang == null && (bn.Contains("home") || bn.Contains("menu")))
                {
                    tombolMenuMenang = b;
                }
                else if (tombolLanjutMenang == null && (bn.Contains("lanjut") || bn.Contains("kuis") || bn.Contains("quiz") || bn.Contains("next")))
                {
                    tombolLanjutMenang = b;
                }
            }

            if (teksSkorMenang == null || teksWaktuMenang == null)
            {
                TextMeshProUGUI[] teksWin = panelMenang.GetComponentsInChildren<TextMeshProUGUI>(true);
                for (int i = 0; i < teksWin.Length; i++)
                {
                    TextMeshProUGUI tmp = teksWin[i];
                    if (tmp == null) continue;
                    string n = tmp.gameObject.name.ToLowerInvariant();
                    if (teksSkorMenang == null && (n.Contains("skor") || n.Contains("score")))
                    {
                        teksSkorMenang = tmp;
                    }
                    else if (teksWaktuMenang == null && (n.Contains("waktu") || n.Contains("timer") || n.Contains("time") || n.Contains("sisa")))
                    {
                        teksWaktuMenang = tmp;
                    }
                }
            }
        }

        if (panelKalah != null)
        {
            Transform tBlurLose = panelKalah.transform.Find("BlurOverlay");
            if (tBlurLose != null)
            {
                if (blurOverlayKalah == null)
                {
                    blurOverlayKalah = tBlurLose.GetComponent<Image>();
                }
                if (blurOverlayKalahRaw == null)
                {
                    blurOverlayKalahRaw = tBlurLose.GetComponent<RawImage>();
                }
            }

            Button[] tombolKalah = panelKalah.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < tombolKalah.Length; i++)
            {
                Button b = tombolKalah[i];
                if (b == null) continue;
                string bn = b.gameObject.name.ToLowerInvariant();
                if (tombolUlangiKalah == null && (bn.Contains("retry") || bn.Contains("reply") || bn.Contains("ulang")))
                {
                    tombolUlangiKalah = b;
                }
                else if (tombolMenuKalah == null && (bn.Contains("home") || bn.Contains("menu")))
                {
                    tombolMenuKalah = b;
                }
            }
        }
    }

    private static GameObject CariObjekDiSceneTermasukNonaktif(string namaObjek)
    {
        if (string.IsNullOrEmpty(namaObjek)) return null;

        GameObject obj = GameObject.Find(namaObjek);
        if (obj != null) return obj;

        Transform[] semua = FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < semua.Length; i++)
        {
            Transform t = semua[i];
            if (t != null && t.gameObject.scene.isLoaded &&
                string.Equals(t.name.Trim(), namaObjek, System.StringComparison.OrdinalIgnoreCase))
            {
                return t.gameObject;
            }
        }
        return null;
    }

    private static GameObject CariObjekDenganKataKunciTermasukNonaktif(string kataKunci)
    {
        if (string.IsNullOrEmpty(kataKunci)) return null;

        Transform[] semua = FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < semua.Length; i++)
        {
            Transform t = semua[i];
            if (t != null && t.gameObject.scene.isLoaded &&
                t.name.IndexOf(kataKunci, System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return t.gameObject;
            }
        }
        return null;
    }

    private void NonaktifkanGameManagerLamaJikaAda()
    {
        GameManager gmLama = FindFirstObjectByType<GameManager>();
        if (gmLama != null)
        {
            gmLama.enabled = false;
        }
    }

    // =====================================================
    // INISIALISASI PERMAINAN PER TAHAP
    // =====================================================

    public void MulaiPermainanBaru()
    {
        Time.timeScale = 1f;
        permainanBerakhir = false;
        berakhirKarenaKalah = false;
        sedangPause = false;

        if (modeTahap == ModeTahapLevel2.HematListrik)
        {
            // Tahap 1: Reset data sesi Level 2, mulai skor 0, nyawa penuh, timer 60 detik
            Level2SessionData.ResetData(nyawaMaksimal);
            skorSaatIni = 0;
            nyawaSaatIni = Mathf.Max(1, nyawaMaksimal);
        }
        else
        {
            // Tahap 2 (Hemat Air): Bawa skor & sisa nyawa dari tahap Listrik TANPA menimpa/mereset Level2SessionData
            skorSaatIni = Mathf.Max(0, Level2SessionData.skorTersimpan);
            nyawaSaatIni = selaluBawaSisaNyawaDariListrik
                ? Mathf.Clamp(Level2SessionData.nyawaTersimpan, 1, Mathf.Max(1, nyawaMaksimal))
                : Mathf.Max(1, nyawaMaksimal);
        }

        sisaWaktu = Mathf.Max(5f, durasiWaktuDetik);
        jumlahDitemukan = 0;

        if (panelLanjutAir != null) panelLanjutAir.SetActive(false);
        if (panelMenang != null) panelMenang.SetActive(false);
        if (panelKalah != null) panelKalah.SetActive(false);
        if (panelPause != null) panelPause.SetActive(false);

        // Pastikan gambar UI background tahap aktif terisi
        CariTextureBackgroundTahapAktif();

        HitungTotalTargetPemborosanOtomatis();
        NonaktifkanRaycastTargetHudPenghalang();
        PasangListenerTombolNavigasi();

        PerbaruiTampilanSkor();
        PerbaruiTampilanProgres();
        PerbaruiTampilanTimer();
        PerbaruiTampilanNyawa();

        string pesanAwal = modeTahap == ModeTahapLevel2.HematListrik ? pesanAwalListrik : pesanAwalAir;
        TampilkanFeedbackGepi(pesanAwal, spriteGepiDiam, false);
    }

    public void HitungTotalTargetPemborosanOtomatis()
    {
        semuaHotspot.Clear();
        totalTargetPemborosan = 0;

        EnergyHotspot[] ditemukanDiScene = FindObjectsByType<EnergyHotspot>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        if (ditemukanDiScene == null)
        {
            return;
        }

        for (int i = 0; i < ditemukanDiScene.Length; i++)
        {
            EnergyHotspot hs = ditemukanDiScene[i];
            if (hs == null || !hs.gameObject.activeInHierarchy)
            {
                continue;
            }

            semuaHotspot.Add(hs);
            if (hs.isPemborosan)
            {
                totalTargetPemborosan++;
            }
        }
    }

    public bool BolehInteraksiHotspot()
    {
        return !permainanBerakhir && !sedangPause && Time.timeScale > 0f;
    }

    // =====================================================
    // LAPORAN KLIK DARI ENERGY HOTSPOT
    // =====================================================

    public void LaporHotspotPemborosanDitemukan(EnergyHotspot hotspot)
    {
        if (!BolehInteraksiHotspot() || hotspot == null)
        {
            return;
        }

        skorSaatIni += Mathf.Max(0, poinPemborosanBenar);
        jumlahDitemukan = Mathf.Min(totalTargetPemborosan, jumlahDitemukan + 1);

        PerbaruiTampilanSkor();
        PerbaruiTampilanProgres();
        PutarSfx(sfxBenar);

        string pesanBersih = AmbilPesanFeedbackAman(hotspot, true);
        string labelPoin = "+" + poinPemborosanBenar;
        string teksMelayang = string.IsNullOrWhiteSpace(pesanBersih)
            ? labelPoin
            : (labelPoin + "\n" + pesanBersih);

        FloatingFeedbackText.SpawnDariHotspot(hotspot.HotspotRect, teksMelayang, true, prefabFloatingFeedback);

        string dialog = !string.IsNullOrWhiteSpace(pesanBersih)
            ? pesanBersih
            : ("Bagus! " + hotspot.namaObjek + " berhasil dimatikan.");
        TampilkanFeedbackGepi(dialog, spriteGepiHore, true);

        if (modeTahap == ModeTahapLevel2.HematListrik)
        {
            // Tahap 1: Jika sudah menemukan minimal 5 objek pemborosan listrik (targetTemuanLanjutAir), langsung munculkan LanjutAirPanel
            if (targetTemuanLanjutAir > 0 && jumlahDitemukan >= targetTemuanLanjutAir)
            {
                PicuSelesaiTahapListrik();
                return;
            }

            if (lanjutLangsungJikaSemuaListrikKetemu && totalTargetPemborosan > 0 && jumlahDitemukan >= totalTargetPemborosan)
            {
                PicuSelesaiTahapListrik();
            }
        }
        else if (totalTargetPemborosan > 0 && jumlahDitemukan >= totalTargetPemborosan)
        {
            // Tahap 2: Semua pemborosan air ditemukan sebelum waktu habis & nyawa > 0 -> Menang!
            if (nyawaSaatIni > 0)
            {
                PicuKondisiMenang();
            }
        }
    }

    public void LaporHotspotJebakanDiklik(EnergyHotspot hotspot)
    {
        if (!BolehInteraksiHotspot() || hotspot == null)
        {
            return;
        }

        int pengurangan = Mathf.Max(0, penaltiKlikJebakan);
        skorSaatIni = Mathf.Max(0, skorSaatIni - pengurangan);
        nyawaSaatIni = Mathf.Max(0, nyawaSaatIni - 1);

        PerbaruiTampilanSkor();
        PerbaruiTampilanNyawa();
        PutarSfx(sfxSalah);

        string pesanPeringatan = AmbilPesanFeedbackAman(hotspot, false);
        string teksMelayang = "-" + pengurangan + "\n" + pesanPeringatan;
        FloatingFeedbackText.SpawnDariHotspot(hotspot.HotspotRect, teksMelayang, false, prefabFloatingFeedback);

        TampilkanFeedbackGepi(pesanPeringatan, spriteGepiMenangis, true);

        if (nyawaSaatIni <= 0)
        {
            string alasan = modeTahap == ModeTahapLevel2.HematListrik
                ? "Nyawa habis! Jangan mematikan listrik di ruangan yang sedang dipakai belajar."
                : "Nyawa habis! Jangan mematikan keran yang sedang dipakai siswa mencuci tangan.";
            PicuKondisiKalah(alasan);
        }
    }

    private string AmbilPesanFeedbackAman(EnergyHotspot hotspot, bool isPemborosanBenar)
    {
        string pesan = hotspot != null ? hotspot.pesanFeedback : string.Empty;

        // Cegah teks sisa tahap Listrik bocor ke tampilan tahap Hemat Air bila ada hotspot yang belum diedit di Inspector
        if (modeTahap == ModeTahapLevel2.HematAir && MengandungTeksSisaListrik(pesan))
        {
            return isPemborosanBenar
                ? "Bagus! Keran air yang meluap berhasil dimatikan!"
                : "Jangan dimatikan! Keran ini sedang dipakai siswa cuci tangan!";
        }

        if (!string.IsNullOrWhiteSpace(pesan))
        {
            return pesan;
        }

        if (modeTahap == ModeTahapLevel2.HematAir)
        {
            return isPemborosanBenar
                ? "Keran pemborosan air berhasil dimatikan!"
                : "Keran ini masih dipakai siswa cuci tangan!";
        }

        return isPemborosanBenar
            ? "Perangkat pemborosan listrik berhasil dimatikan!"
            : "Kelas 5A masih dipakai belajar!";
    }

    private static bool MengandungTeksSisaListrik(string teks)
    {
        if (string.IsNullOrWhiteSpace(teks))
        {
            return false;
        }

        string lower = teks.ToLowerInvariant();
        return lower.Contains("kelas 5a")
            || lower.Contains("kelas 5b")
            || lower.Contains("dikelas")
            || lower.Contains("lab komputer")
            || lower.Contains("lampu")
            || lower.Contains("kipas")
            || lower.Contains("proyektor")
            || lower.Contains("ac ")
            || lower.Contains("komputer");
    }

    // =====================================================
    // LOGIKA TIMER HABIS, TAHAP 1 SELESAI, MENANG, & KALAH
    // =====================================================

    private void TanganiTimerHabis()
    {
        if (permainanBerakhir)
        {
            return;
        }

        if (modeTahap == ModeTahapLevel2.HematListrik)
        {
            // Timer habis di tahap Hemat Listrik sebelum target ditemukan -> munculkan GameOverPanel
            PicuKondisiKalah("Waktu habis! Kamu belum menemukan semua titik pemborosan listrik.");
        }
        else
        {
            // Timer habis di tahap Hemat Air sebelum semua pemborosan air ditemukan -> munculkan GameOverPanel
            if (totalTargetPemborosan > 0 && jumlahDitemukan >= totalTargetPemborosan && nyawaSaatIni > 0)
            {
                PicuKondisiMenang();
            }
            else
            {
                PicuKondisiKalah("Waktu habis! Masih ada keran air yang dibiarkan meluap.");
            }
        }
    }

    private void PicuSelesaiTahapListrik()
    {
        if (permainanBerakhir)
        {
            return;
        }

        permainanBerakhir = true;
        berakhirKarenaKalah = false;

        // Simpan skor & sisa nyawa sementara untuk dibawa ke Tahap 2 (Hemat Air)
        Level2SessionData.SimpanHasilTahapListrik(skorSaatIni, nyawaSaatIni);

        // Pastikan WinnerPanel & GameOverPanel tidak ikut muncul di Tahap 1
        if (panelMenang != null) panelMenang.SetActive(false);
        if (panelKalah != null) panelKalah.SetActive(false);

        // Cari ulang LanjutAirPanel bila belum terhubung di Inspector
        if (panelLanjutAir == null)
        {
            CariReferensiUIOtomatisJikaKosong();
        }

        PutarSfx(sfxMenang);
        TampilkanFeedbackGepi("Hebat! Tahap Hemat Listrik selesai, ayo lanjut ke misi Hemat Air!", spriteGepiHore, false);

        if (panelLanjutAir != null)
        {
            if (teksSkorSementaraLanjutAir != null)
            {
                teksSkorSementaraLanjutAir.text = skorSaatIni.ToString();
            }

            if (teksWaktuLanjutAir != null)
            {
                teksWaktuLanjutAir.text = FormatWaktu(sisaWaktu);
            }

            if (tombolLanjutKeAir == null)
            {
                Button[] tombolDiPanel = panelLanjutAir.GetComponentsInChildren<Button>(true);
                for (int i = 0; i < tombolDiPanel.Length; i++)
                {
                    if (tombolDiPanel[i] != null &&
                        tombolDiPanel[i].gameObject.name.IndexOf("lanjut", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        tombolLanjutKeAir = tombolDiPanel[i];
                        break;
                    }
                }
            }

            if (tombolLanjutKeAir != null)
            {
                PasangKlikAman(tombolLanjutKeAir, LanjutKeHematAir);
            }

            TerapkanBgBlurPadaPanel(panelLanjutAir, blurOverlayLanjutAir, null);
            panelLanjutAir.SetActive(true);
        }
        else
        {
            Debug.LogWarning("[Level2GameManager] LanjutAirPanel tidak ditemukan di scene! Langsung memuat scene Hemat Air.");
            LanjutKeHematAir();
        }
    }

    public int HitungBintang(int skorAkhir)
    {
        if (skorAkhir >= minimalSkorBintang3)
        {
            return 3;
        }
        if (skorAkhir >= minimalSkorBintang2)
        {
            return 2;
        }
        return 1;
    }

    private void PicuKondisiMenang()
    {
        if (permainanBerakhir)
        {
            return;
        }

        permainanBerakhir = true;
        berakhirKarenaKalah = false;

        int bintang = HitungBintang(skorSaatIni);

        // Simpan rekor bintang Level 2 ke PlayerPrefs agar tampil di menu PilihLevel
        PlayerPrefs.SetInt("SkorTerakhirLevel2", skorSaatIni);
        LevelSelectController.SimpanBintangLevel(2, bintang);

        if (string.IsNullOrWhiteSpace(sceneKuis) || !Application.CanStreamedLevelBeLoaded(sceneKuis))
        {
            LevelSelectController.SelesaikanLevel(2);
        }

        PutarSfx(sfxMenang);
        TampilkanFeedbackGepi("Hore! Kamu berhasil menyelesaikan misi Hemat Listrik dan Hemat Air!", spriteGepiHore, false);

        if (teksSkorMenang != null)
        {
            teksSkorMenang.text = skorSaatIni.ToString();
        }

        if (teksWaktuMenang != null)
        {
            teksWaktuMenang.text = FormatWaktu(sisaWaktu);
        }

        if (teksBintangMenang != null)
        {
            teksBintangMenang.text = bintang + " Bintang";
        }

        TerapkanVisualBintangMenang(bintang);

        if (tombolLanjutMenang != null)
        {
            PasangKlikAman(tombolLanjutMenang, LanjutKeKuis);
        }

        if (panelMenang != null)
        {
            TerapkanBgBlurPadaPanel(panelMenang, blurOverlayMenang, null);
            panelMenang.SetActive(true);
        }
    }

    private void PicuKondisiKalah(string alasan)
    {
        if (permainanBerakhir)
        {
            return;
        }

        permainanBerakhir = true;
        berakhirKarenaKalah = true;

        PutarSfx(sfxKalah);
        TampilkanFeedbackGepi(alasan, spriteGepiMenangis, false);

        if (teksSkorKalah != null)
        {
            teksSkorKalah.text = skorSaatIni.ToString();
        }

        if (teksAlasanKalah != null)
        {
            teksAlasanKalah.text = alasan;
        }

        if (panelKalah != null)
        {
            TerapkanBgBlurPadaPanel(panelKalah, blurOverlayKalah, blurOverlayKalahRaw);
            panelKalah.SetActive(true);
        }
    }

    // =====================================================
    // BACKGROUND BLUR OTOMATIS UNTUK PANEL LANJUT, MENANG, & KALAH
    // =====================================================

    private void TerapkanBgBlurPadaPanel(GameObject targetPanel, Image overlayImgRef, RawImage overlayRawRef)
    {
        if (targetPanel == null)
        {
            return;
        }

        Sprite bgBlur = AmbilAtauBuatSpriteBgBlur();
        if (bgBlur == null || cacheTextureBgBlur == null)
        {
            return;
        }

        Transform tBlur = targetPanel.transform.Find("BlurOverlay");
        RawImage rawOverlay = overlayRawRef;
        Image imgOverlay = overlayImgRef;

        if (tBlur != null)
        {
            if (rawOverlay == null) rawOverlay = tBlur.GetComponent<RawImage>();
            if (imgOverlay == null) imgOverlay = tBlur.GetComponent<Image>();
        }

        if (rawOverlay == null && imgOverlay == null)
        {
            GameObject overlayGo = new GameObject("BlurOverlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            overlayGo.layer = targetPanel.layer;
            RectTransform rt = overlayGo.GetComponent<RectTransform>();
            rt.SetParent(targetPanel.transform, false);
            rt.SetAsFirstSibling();
            StretchFullRect(rt);

            imgOverlay = overlayGo.GetComponent<Image>();
            imgOverlay.raycastTarget = true;
        }

        if (rawOverlay != null)
        {
            rawOverlay.texture = cacheTextureBgBlur;
            rawOverlay.color = Color.white;
            rawOverlay.gameObject.SetActive(true);
            rawOverlay.transform.SetAsFirstSibling();
            StretchFullRect(rawOverlay.rectTransform);
        }

        if (imgOverlay != null)
        {
            imgOverlay.sprite = bgBlur;
            imgOverlay.type = Image.Type.Simple;
            imgOverlay.preserveAspect = false;
            imgOverlay.color = Color.white;
            imgOverlay.gameObject.SetActive(true);
            imgOverlay.transform.SetAsFirstSibling();
            StretchFullRect(imgOverlay.rectTransform);
        }
    }

    private static void StretchFullRect(RectTransform rt)
    {
        if (rt == null) return;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;
    }

    private Sprite AmbilAtauBuatSpriteBgBlur()
    {
        if (cacheSpriteBgBlur != null && cacheTextureBgBlur != null)
        {
            return cacheSpriteBgBlur;
        }

        Texture sumberTex = CariTextureBackgroundTahapAktif();
        if (sumberTex == null)
        {
            return null;
        }

        // Multi-pass bilinear pyramid blur pada GPU agar halus & bekerja walau texture tidak Read/Write enabled
        int wBase = Mathf.Clamp(sumberTex.width, 256, 1280);
        int hBase = Mathf.Clamp(sumberTex.height, 144, 720);

        int wHalf = Mathf.Max(160, wBase / 2);
        int hHalf = Mathf.Max(90, hBase / 2);
        int wQuarter = Mathf.Max(80, wBase / 4);
        int hQuarter = Mathf.Max(45, hBase / 4);
        int wEighth = Mathf.Max(40, wBase / 8);
        int hEighth = Mathf.Max(24, hBase / 8);

        RenderTexture rtHalf = RenderTexture.GetTemporary(wHalf, hHalf, 0, RenderTextureFormat.ARGB32);
        rtHalf.filterMode = FilterMode.Bilinear;
        RenderTexture rtQuarter = RenderTexture.GetTemporary(wQuarter, hQuarter, 0, RenderTextureFormat.ARGB32);
        rtQuarter.filterMode = FilterMode.Bilinear;
        RenderTexture rtEighth = RenderTexture.GetTemporary(wEighth, hEighth, 0, RenderTextureFormat.ARGB32);
        rtEighth.filterMode = FilterMode.Bilinear;

        Graphics.Blit(sumberTex, rtHalf);
        Graphics.Blit(rtHalf, rtQuarter);
        Graphics.Blit(rtQuarter, rtEighth);
        Graphics.Blit(rtEighth, rtQuarter);
        Graphics.Blit(rtQuarter, rtEighth);
        Graphics.Blit(rtEighth, rtQuarter);
        Graphics.Blit(rtQuarter, rtHalf);

        RenderTexture prevActive = RenderTexture.active;
        RenderTexture.active = rtHalf;

        cacheTextureBgBlur = new Texture2D(wHalf, hHalf, TextureFormat.RGB24, false);
        cacheTextureBgBlur.filterMode = FilterMode.Bilinear;
        cacheTextureBgBlur.wrapMode = TextureWrapMode.Clamp;
        cacheTextureBgBlur.ReadPixels(new Rect(0, 0, wHalf, hHalf), 0, 0);
        cacheTextureBgBlur.Apply();

        RenderTexture.active = prevActive;
        RenderTexture.ReleaseTemporary(rtHalf);
        RenderTexture.ReleaseTemporary(rtQuarter);
        RenderTexture.ReleaseTemporary(rtEighth);

        cacheSpriteBgBlur = Sprite.Create(
            cacheTextureBgBlur,
            new Rect(0, 0, cacheTextureBgBlur.width, cacheTextureBgBlur.height),
            new Vector2(0.5f, 0.5f),
            100f
        );
        cacheSpriteBgBlur.name = "BgLevel2TahapAktif_Blur";
        return cacheSpriteBgBlur;
    }

    private Texture CariTextureBackgroundTahapAktif()
    {
        if (gambarBackgroundTahap != null && gambarBackgroundTahap.sprite != null)
        {
            return gambarBackgroundTahap.sprite.texture;
        }

        if (spriteBackgroundTahap != null && spriteBackgroundTahap.texture != null)
        {
            return spriteBackgroundTahap.texture;
        }

        // 1. Cari UI Image background di scene (termasuk yang menjadi parent dari EnergyHotspot)
        Image uiBgTanpaSprite = null;
        Image[] semuaImage = FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < semuaImage.Length; i++)
        {
            Image img = semuaImage[i];
            if (img == null) continue;

            bool punyaChildHotspot = img.GetComponentInChildren<EnergyHotspot>(true) != null;
            if (img.sprite != null && (punyaChildHotspot || CocokNamaBgLevel2(img.gameObject.name)))
            {
                gambarBackgroundTahap = img;
                spriteBackgroundTahap = img.sprite;
                return img.sprite.texture;
            }

            if (img.sprite == null && (punyaChildHotspot || CocokNamaBgLevel2(img.gameObject.name)))
            {
                uiBgTanpaSprite = img;
            }
        }

        // 2. Fallback: cari SpriteRenderer background di scene (jika sprite baru dipasang pada SpriteRenderer)
        SpriteRenderer[] semuaSr = FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < semuaSr.Length; i++)
        {
            SpriteRenderer sr = semuaSr[i];
            if (sr == null || sr.sprite == null) continue;

            if (CocokNamaBgLevel2(sr.gameObject.name) || CocokNamaBgLevel2(sr.sprite.name))
            {
                spriteBackgroundTahap = sr.sprite;
                if (uiBgTanpaSprite != null)
                {
                    uiBgTanpaSprite.sprite = sr.sprite;
                    uiBgTanpaSprite.color = Color.white;
                    gambarBackgroundTahap = uiBgTanpaSprite;
                }
                return sr.sprite.texture;
            }
        }

        return null;
    }

    private static bool CocokNamaBgLevel2(string nama)
    {
        if (string.IsNullOrEmpty(nama)) return false;
        return nama.IndexOf("bg game level 2", System.StringComparison.OrdinalIgnoreCase) >= 0
            || nama.IndexOf("bg hemat air", System.StringComparison.OrdinalIgnoreCase) >= 0
            || nama.IndexOf("bg air", System.StringComparison.OrdinalIgnoreCase) >= 0
            || nama.IndexOf("32c3db3aadfffa4f", System.StringComparison.OrdinalIgnoreCase) >= 0
            || nama.IndexOf("94a6525e1162f72f", System.StringComparison.OrdinalIgnoreCase) >= 0;
    }

    // =====================================================
    // PEMBARUAN UI HUD, BINTANG, PAUSE, GEPI, & AUDIO
    // =====================================================

    private void TerapkanVisualBintangMenang(int jumlahBintang)
    {
        if (objekBintangMenang != null)
        {
            for (int i = 0; i < objekBintangMenang.Length; i++)
            {
                if (objekBintangMenang[i] != null)
                {
                    objekBintangMenang[i].SetActive(i < jumlahBintang);
                }
            }
        }

        if (gambarBintangMenang != null)
        {
            for (int i = 0; i < gambarBintangMenang.Length; i++)
            {
                if (gambarBintangMenang[i] != null)
                {
                    gambarBintangMenang[i].gameObject.SetActive(true);
                    gambarBintangMenang[i].color = (i < jumlahBintang) ? warnaBintangAktif : warnaBintangNonaktif;
                }
            }
        }
    }

    private void PerbaruiTampilanSkor()
    {
        if (teksSkor != null)
        {
            teksSkor.text = skorSaatIni.ToString();
        }
    }

    private void PerbaruiTampilanProgres()
    {
        if (teksProgres != null)
        {
            teksProgres.text = jumlahDitemukan + " / " + totalTargetPemborosan;
        }
    }

    private void PerbaruiTampilanTimer()
    {
        if (teksTimer != null)
        {
            teksTimer.text = FormatWaktu(sisaWaktu);
        }
    }

    private void PerbaruiTampilanNyawa()
    {
        if (gambarNyawaHati != null && gambarNyawaHati.Length > 0)
        {
            for (int i = 0; i < gambarNyawaHati.Length; i++)
            {
                Image imgHati = gambarNyawaHati[i];
                if (imgHati == null) continue;

                bool masihAda = i < nyawaSaatIni;
                if (spriteHatiKosong != null)
                {
                    if (masihAda && spriteHatiPenuh != null)
                    {
                        imgHati.sprite = spriteHatiPenuh;
                    }
                    else if (!masihAda)
                    {
                        imgHati.sprite = spriteHatiKosong;
                    }
                    imgHati.gameObject.SetActive(true);
                }
                else
                {
                    imgHati.gameObject.SetActive(masihAda);
                }
            }
        }

        if (objekNyawaHati != null && objekNyawaHati.Length > 0)
        {
            for (int i = 0; i < objekNyawaHati.Length; i++)
            {
                if (objekNyawaHati[i] != null)
                {
                    objekNyawaHati[i].SetActive(i < nyawaSaatIni);
                }
            }
        }
    }

    private static string FormatWaktu(float detik)
    {
        int bulat = Mathf.Max(0, Mathf.CeilToInt(detik));
        int menit = bulat / 60;
        int sisaDetik = bulat % 60;
        return string.Format("{0:00}:{1:00}", menit, sisaDetik);
    }

    private void TampilkanFeedbackGepi(string pesan, Sprite ekspresi, bool kembalikanKeDiamOtomatis)
    {
        if (teksDialogGepi != null && !string.IsNullOrEmpty(pesan))
        {
            teksDialogGepi.text = pesan;
        }

        if (gambarEkspresiGepi != null && ekspresi != null)
        {
            gambarEkspresiGepi.sprite = ekspresi;

            if (coroutineResetEkspresiGepi != null)
            {
                StopCoroutine(coroutineResetEkspresiGepi);
                coroutineResetEkspresiGepi = null;
            }

            if (kembalikanKeDiamOtomatis && spriteGepiDiam != null)
            {
                coroutineResetEkspresiGepi = StartCoroutine(KembalikanEkspresiGepiSetelahJeda());
            }
        }
    }

    private IEnumerator KembalikanEkspresiGepiSetelahJeda()
    {
        yield return new WaitForSeconds(Mathf.Max(0.4f, durasiEkspresiReaksi));

        if (!permainanBerakhir && gambarEkspresiGepi != null && spriteGepiDiam != null)
        {
            gambarEkspresiGepi.sprite = spriteGepiDiam;
        }

        coroutineResetEkspresiGepi = null;
    }

    private void PastikanAudioSourceSfxAda()
    {
        if (audioSourceSfx == null ||
            (AudioManager.Instance != null && audioSourceSfx == AudioManager.Instance.audioSource))
        {
            AudioSource existing = GetComponent<AudioSource>();
            if (existing == null ||
                (AudioManager.Instance != null && existing == AudioManager.Instance.audioSource))
            {
                existing = gameObject.AddComponent<AudioSource>();
            }
            audioSourceSfx = existing;
        }

        if (audioSourceSfx != null)
        {
            audioSourceSfx.playOnAwake = false;
            audioSourceSfx.loop = false;
            if (audioSourceSfx.volume <= 0.01f)
            {
                audioSourceSfx.volume = 1f;
            }
        }
    }

    /// <summary>
    /// Pastikan elemen HUD statis di bagian atas layar (PanelSkor, PanelTimer, Panel Nyawa, dan teks/ikonnya)
    /// tidak menghalangi klik pada hotspot lampu di belakangnya (seperti Hotspot_Lampu_5B dan Hotspot_Lampu_Lab).
    /// </summary>
    private void NonaktifkanRaycastTargetHudPenghalang()
    {
        MatikanRaycastJikaBukanTombol(teksSkor);
        MatikanRaycastJikaBukanTombol(teksTimer);
        MatikanRaycastJikaBukanTombol(teksProgres);

        if (teksSkor != null) MatikanRaycastPadaPanelIndukHud(teksSkor.transform.parent);
        if (teksTimer != null) MatikanRaycastPadaPanelIndukHud(teksTimer.transform.parent);
        if (teksProgres != null) MatikanRaycastPadaPanelIndukHud(teksProgres.transform.parent);

        if (gambarNyawaHati != null)
        {
            for (int i = 0; i < gambarNyawaHati.Length; i++)
            {
                if (gambarNyawaHati[i] == null) continue;
                MatikanRaycastJikaBukanTombol(gambarNyawaHati[i]);
                MatikanRaycastPadaPanelIndukHud(gambarNyawaHati[i].transform.parent);
            }
        }

        if (objekNyawaHati != null)
        {
            for (int i = 0; i < objekNyawaHati.Length; i++)
            {
                if (objekNyawaHati[i] == null) continue;
                Graphic g = objekNyawaHati[i].GetComponent<Graphic>();
                MatikanRaycastJikaBukanTombol(g);
                MatikanRaycastPadaPanelIndukHud(objekNyawaHati[i].transform.parent);
            }
        }

        if (gambarEkspresiGepi != null)
        {
            MatikanRaycastJikaBukanTombol(gambarEkspresiGepi);
        }
    }

    private static void MatikanRaycastPadaPanelIndukHud(Transform parent)
    {
        if (parent == null || parent.GetComponent<Canvas>() != null || parent.GetComponent<Button>() != null)
        {
            return;
        }

        Graphic[] semuaGrafik = parent.GetComponentsInChildren<Graphic>(true);
        for (int i = 0; i < semuaGrafik.Length; i++)
        {
            Graphic g = semuaGrafik[i];
            if (g != null && g.GetComponent<Button>() == null && g.GetComponentInParent<Button>() == null)
            {
                g.raycastTarget = false;
            }
        }
    }

    private static void MatikanRaycastJikaBukanTombol(Graphic g)
    {
        if (g != null && g.GetComponent<Button>() == null && g.GetComponentInParent<Button>() == null)
        {
            g.raycastTarget = false;
        }
    }

    private void PutarSfx(AudioClip klip)
    {
        if (klip == null)
        {
            return;
        }

        if (audioSourceSfx == null)
        {
            PastikanAudioSourceSfxAda();
        }

        if (audioSourceSfx != null)
        {
            audioSourceSfx.PlayOneShot(klip);
        }
        else if (AudioManager.Instance != null && AudioManager.Instance.audioSource != null)
        {
            AudioManager.Instance.audioSource.PlayOneShot(klip);
        }
    }

    // =====================================================
    // NAVIGASI TOMBOL & PAUSE
    // =====================================================

    private void PasangListenerTombolNavigasi()
    {
        // Hindari konflik apabila tombolPause sudah menggunakan komponen PauseManager bawaan scene
        if (tombolPause != null && !ApakahTombolSudahMemanggilPauseManager(tombolPause))
        {
            PasangKlikAman(tombolPause, TogglePause);
        }

        PasangKlikAman(tombolLanjutPause, LanjutkanDariPause);

        // Panel Lanjut Air (Tahap 1)
        PasangKlikAman(tombolLanjutKeAir, LanjutKeHematAir);
        PasangKlikAman(tombolUlangiLanjutAir, Ulangi);
        PasangKlikAman(tombolMenuLanjutAir, KembaliKeMenu);

        // Panel Menang (Tahap 2, atau fallback Tahap 1 jika panelLanjutAir kosong)
        if (modeTahap == ModeTahapLevel2.HematListrik && panelLanjutAir == null)
        {
            PasangKlikAman(tombolLanjutMenang, LanjutKeHematAir);
        }
        else
        {
            PasangKlikAman(tombolLanjutMenang, LanjutKeKuis);
        }
        PasangKlikAman(tombolUlangiMenang, Ulangi);
        PasangKlikAman(tombolMenuMenang, KembaliKeMenu);

        // Panel Kalah (Kedua tahap)
        PasangKlikAman(tombolUlangiKalah, Ulangi);
        PasangKlikAman(tombolMenuKalah, KembaliKeMenu);
    }

    private static bool ApakahTombolSudahMemanggilPauseManager(Button btn)
    {
        if (btn == null) return false;

        int jumlahEvent = btn.onClick.GetPersistentEventCount();
        for (int i = 0; i < jumlahEvent; i++)
        {
            Object target = btn.onClick.GetPersistentTarget(i);
            if (target is PauseManager)
            {
                return true;
            }
        }
        return false;
    }

    private static void PasangKlikAman(Button btn, UnityAction aksi)
    {
        if (btn == null || aksi == null)
        {
            return;
        }

        btn.onClick.RemoveListener(aksi);
        btn.onClick.AddListener(aksi);
    }

    public void TogglePause()
    {
        if (permainanBerakhir)
        {
            return;
        }

        sedangPause = !sedangPause;
        Time.timeScale = sedangPause ? 0f : 1f;

        if (panelPause != null)
        {
            panelPause.SetActive(sedangPause);
        }

        if (gambarTombolPause != null)
        {
            if (sedangPause && ikonPauseBerhenti != null)
            {
                gambarTombolPause.sprite = ikonPauseBerhenti;
            }
            else if (!sedangPause && ikonPauseJalan != null)
            {
                gambarTombolPause.sprite = ikonPauseJalan;
            }
        }
    }

    public void LanjutkanDariPause()
    {
        if (!sedangPause)
        {
            return;
        }

        TogglePause();
    }

    public void LanjutKeHematAir()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrWhiteSpace(sceneHematAir) && Application.CanStreamedLevelBeLoaded(sceneHematAir))
        {
            SceneManager.LoadScene(sceneHematAir);
        }
        else
        {
            Debug.LogWarning("[Level2GameManager] Scene '" + sceneHematAir + "' belum terdaftar di Build Settings! Tambahkan Assets/Scenes/Level2/Level2_GameHematAir.unity ke Scenes In Build.");
        }
    }

    public void LanjutKeKuis()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrWhiteSpace(sceneKuis) && Application.CanStreamedLevelBeLoaded(sceneKuis))
        {
            SceneLoader.LoadWithLoading(sceneKuis);
        }
        else
        {
            Debug.LogWarning("[Level2GameManager] Scene '" + sceneKuis + "' belum terdaftar di Build Settings. Membuka menu.");
            KembaliKeMenu();
        }
    }

    public void Ulangi()
    {
        Time.timeScale = 1f;
        Level2SessionData.ResetData(nyawaMaksimal);

        string targetUlangi = !string.IsNullOrWhiteSpace(sceneHematListrik)
            ? sceneHematListrik
            : sceneUlangiSaatKalah;

        if (!string.IsNullOrWhiteSpace(targetUlangi) &&
            Application.CanStreamedLevelBeLoaded(targetUlangi))
        {
            SceneManager.LoadScene(targetUlangi);
            return;
        }

        Scene sceneAktif = SceneManager.GetActiveScene();
        SceneManager.LoadScene(sceneAktif.name);
    }

    public void KembaliKeMenu()
    {
        if (!string.IsNullOrWhiteSpace(sceneMenu) && Application.CanStreamedLevelBeLoaded(sceneMenu))
        {
            SceneLoader.LoadWithLoading(sceneMenu);
        }
        else if (Application.CanStreamedLevelBeLoaded("PilihLevel"))
        {
            SceneLoader.LoadWithLoading("PilihLevel");
        }
    }

    // Alias kompatibilitas bila ada tombol lama di scene yang sudah terhubung ke nama method sebelumnya
    public void UlangiPermainan()
    {
        Ulangi();
    }

    public void LanjutKeSceneBerikutnya()
    {
        if (modeTahap == ModeTahapLevel2.HematListrik)
        {
            LanjutKeHematAir();
        }
        else
        {
            LanjutKeKuis();
        }
    }
}
