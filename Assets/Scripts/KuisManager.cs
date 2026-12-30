using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

[System.Serializable]
public class DataSoalKuis
{
    public int idSoal;

    [TextArea(2, 4)]
    public string pertanyaan;

    [Tooltip("4 Pilihan Jawaban: Index 0 = A, 1 = B, 2 = C, 3 = D")]
    public string[] pilihanJawaban = new string[4];

    [Tooltip("Index Jawaban Benar: 0 = A, 1 = B, 2 = C, 3 = D")]
    [Range(0, 3)]
    public int indexJawabanBenar;
}

public class KuisManager : MonoBehaviour
{
    [Header("1. Referensi UI Soal & Banner")]
    public Image bannerNomorSoal;
    public Sprite[] spriteNomorSoal = new Sprite[5];
    public TextMeshProUGUI teksPertanyaan;

    [Header("2. Referensi 4 Tombol Pilihan (A - D)")]
    public Button[] tombolPilihan = new Button[4];
    public TextMeshProUGUI[] teksPilihan = new TextMeshProUGUI[4];
    public Image[] blinkOverlayPilihan = new Image[4];

    [Header("3. Referensi UI Skor & Timer")]
    public TextMeshProUGUI teksSkor;
    public TextMeshProUGUI teksTimer;

    [Header("4. Pengaturan Waktu & Skor")]
    public float waktuPerSoal = 30f;
    public int poinPerSoal = 20;

    [Header("5. Pengaturan Animasi Jawaban (Halus & Modern)")]
    public Color warnaTeksBenar = new Color32(20, 140, 40, 255);     // Hijau tegas untuk teks jawaban benar
    public Color warnaTeksSalah = new Color32(200, 30, 30, 255);     // Merah tegas untuk teks jawaban salah
    [Range(0.1f, 0.9f)]
    public float alphaTombolRedup = 0.45f;
    public float skalaPopBenar = 1.07f;
    public float durasiAnimasiBenar = 0.45f;
    public float amplitudoShakeSalah = 10f;
    public float durasiShakeSalah = 0.35f;
    public float jedaSebelumSoalBerikutnya = 0.45f;

    [Header("6. Panel Hasil Akhir (Opsional)")]
    public GameObject panelHasil;
    public TextMeshProUGUI teksSkorAkhir;

    [Header("Panel Hasil Kuis")]
    [SerializeField] public GameObject panelMenang;
    [SerializeField] public GameObject panelKalah;
    [SerializeField] public Sprite spritePapanMenang;
    [SerializeField] public Sprite spritePapanKalah;
    [SerializeField] public Image imgIsiSkorMenang;
    [SerializeField] public Image imgIsiBenarMenang;
    [SerializeField] public Image imgIsiSkorKalah;
    [SerializeField] public Image imgIsiSalahKalah;
    [SerializeField] public Button btnUlangiMenang;
    [SerializeField] public Button btnLanjutLevel;
    [SerializeField] public Button btnUlangiKalah;
    [SerializeField] public string namaSceneLevelBerikutnya = "PilihLevel";

    [Header("Pengaturan Level Kuis")]
    [Tooltip("1 = Level 1 (Pemilahan Sampah), 2 = Level 2 (Hemat Listrik dan Air), 3 = Level 3 (Hijaukan Taman Sekolah)")]
    [SerializeField] private int levelKuis = 1;

    [Header("Progress Level (0 = Otomatis dari Nama Scene)")]
    [SerializeField] public int nomorLevel = 0;

    [Header("Sprite Skor")]
    [SerializeField] public Sprite spriteSkor0;
    [SerializeField] public Sprite spriteSkor20;
    [SerializeField] public Sprite spriteSkor40;
    [SerializeField] public Sprite spriteSkor60;
    [SerializeField] public Sprite spriteSkor80;
    [SerializeField] public Sprite spriteSkor100;

    [Header("Sprite Pecahan Benar/Salah")]
    [SerializeField] private Sprite spritePecahan0_5;
    [SerializeField] public Sprite spritePecahan1_5;
    [SerializeField] public Sprite spritePecahan2_5;
    [SerializeField] public Sprite spritePecahan3_5;
    [SerializeField] public Sprite spritePecahan4_5;
    [SerializeField] public Sprite spritePecahan5_5;

    [Header("Pengaturan Karakter AI")]
    public Image karakterAI;
    public Sprite spriteAIDiam;
    public Sprite spriteAIHore;
    public Sprite spriteAIBerfikir;
    public Sprite spriteAIMenangis;
    public float durasiTungguBerfikir = 10f;
    public float tinggiLoncatAI = 30f;
    public float turunSedihAI = 12f;

    [Header("Audio Efek Kuis")]
    [SerializeField] public AudioSource audioSourceKuis;
    [SerializeField] public AudioClip suaraSoalBenar;
    [SerializeField] public AudioClip suaraSoalSalah;
    [SerializeField] public AudioClip suaraAIBerfikir;
    [SerializeField] public AudioClip suaraMenang;
    [SerializeField] public AudioClip suaraKalah;
    [SerializeField] [Range(0f, 1f)] public float volumeSuaraKuis = 1f;

    [Header("7. Daftar 5 Soal Aktif (Acak dari 15 Bank Soal)")]
    public List<DataSoalKuis> daftarSoal = new List<DataSoalKuis>();

    // Bank Soal 15 Soal, Blacklist Soal Salah, & Riwayat 5 Soal Sesi Terakhir
    private List<DataSoalKuis> bankSoal = new List<DataSoalKuis>();
    private readonly HashSet<int> daftarIdSoalSalah = new HashSet<int>();
    private readonly HashSet<int> daftarIdSoalTerakhir = new HashSet<int>();

    // Variabel internal
    private int indexSoalSaatIni = 0;
    private int skorSaatIni = 0;
    private int jumlahBenar = 0;
    private float sisaWaktu = 30f;
    private bool timerAktif = false;
    private bool sedangMenjawab = false;
    private bool kuisSelesai = false;
    private bool sudahModeBerfikir = false;

    // Cache transform, image, & warna teks awal agar tidak pernah berubah permanen
    private readonly RectTransform[] rectTombol = new RectTransform[4];
    private readonly Image[] imageTombol = new Image[4];
    private readonly Vector2[] posisiAwalTombol = new Vector2[4];
    private readonly Color[] warnaAwalTeks = new Color[4];
    private RectTransform rectKarakterAI;
    private Vector2 posisiAwalAI;
    private bool posisiAwalTersimpan = false;

    private void Reset()
    {
        InisialisasiBankSoal();
        SusunSoalSesiAcak();
        CariReferensiOtomatis();
    }

    private void Awake()
    {
        InisialisasiBankSoal();
        InisialisasiAudioKuis();
        CariReferensiOtomatis();
        PasangListenerTombol();
        MatikanSemuaBlinkOverlay();
    }

    private void Start()
    {
        Time.timeScale = 1f;
        skorSaatIni = 0;
        jumlahBenar = 0;
        indexSoalSaatIni = 0;
        kuisSelesai = false;
        sedangMenjawab = false;

        InisialisasiBankSoal();
        InisialisasiAudioKuis();
        SusunSoalSesiAcak();
        SimpanPosisiAwalUI();

        if (panelHasil != null)
        {
            panelHasil.SetActive(false);
        }

        if (panelMenang != null)
        {
            RapikanLatarPanel(panelMenang);
            panelMenang.SetActive(false);
        }

        if (panelKalah != null)
        {
            RapikanLatarPanel(panelKalah);
            panelKalah.SetActive(false);
        }

        PasangListenerTombolHasil();

        UpdateSkorUI();
        TampilkanSoal(indexSoalSaatIni);
    }

    private void Update()
    {
        if (kuisSelesai || !timerAktif || sedangMenjawab)
            return;

        if (sisaWaktu > 0f)
        {
            sisaWaktu -= Time.deltaTime;

            // Cek jika pemain belum menjawab setelah durasiTungguBerfikir (10 detik berjalan / timer <= 20 detik)
            float waktuBerjalan = waktuPerSoal - sisaWaktu;
            if (!sudahModeBerfikir && waktuBerjalan >= durasiTungguBerfikir)
            {
                sudahModeBerfikir = true;
                UbahEkspresiAI(spriteAIBerfikir);
                PutarSuaraKuis(suaraAIBerfikir);
            }

            if (sisaWaktu <= 0f)
            {
                sisaWaktu = 0f;
                timerAktif = false;
                UpdateTimerUI();
                WaktuHabisPerSoal();
                return;
            }

            UpdateTimerUI();
        }
    }

    // =====================================================
    // SIMPAN POSISI AWAL TOMBOL & KARAKTER AI
    // =====================================================

    private void SimpanPosisiAwalUI()
    {
        for (int i = 0; i < 4; i++)
        {
            if (tombolPilihan != null && i < tombolPilihan.Length && tombolPilihan[i] != null)
            {
                rectTombol[i] = tombolPilihan[i].GetComponent<RectTransform>();
                imageTombol[i] = tombolPilihan[i].GetComponent<Image>();

                if (rectTombol[i] != null)
                {
                    posisiAwalTombol[i] = rectTombol[i].anchoredPosition;
                }

                // Pastikan warna disabled pada komponen Button tetap putih bersih
                ColorBlock cb = tombolPilihan[i].colors;
                cb.disabledColor = Color.white;
                tombolPilihan[i].colors = cb;
            }

            if (teksPilihan != null && i < teksPilihan.Length && teksPilihan[i] != null)
            {
                warnaAwalTeks[i] = teksPilihan[i].color;
            }
            else
            {
                warnaAwalTeks[i] = new Color32(40, 40, 40, 255);
            }
        }

        if (karakterAI != null)
        {
            rectKarakterAI = karakterAI.GetComponent<RectTransform>();
            if (rectKarakterAI != null)
            {
                posisiAwalAI = rectKarakterAI.anchoredPosition;
            }
        }

        posisiAwalTersimpan = true;
    }

    private void ResetTampilanTombolDanAI()
    {
        if (!posisiAwalTersimpan)
        {
            SimpanPosisiAwalUI();
        }

        for (int i = 0; i < 4; i++)
        {
            if (rectTombol[i] != null)
            {
                rectTombol[i].localScale = Vector3.one;
                rectTombol[i].anchoredPosition = posisiAwalTombol[i];
            }

            if (imageTombol[i] != null)
            {
                imageTombol[i].color = Color.white;
            }

            if (teksPilihan != null && i < teksPilihan.Length && teksPilihan[i] != null)
            {
                teksPilihan[i].color = warnaAwalTeks[i];
            }
        }

        if (rectKarakterAI != null)
        {
            rectKarakterAI.anchoredPosition = posisiAwalAI;
        }

        MatikanSemuaBlinkOverlay();
    }

    // =====================================================
    // SISTEM BANK SOAL (15 SOAL -> 5 SOAL ACAK & BLACKLIST)
    // =====================================================

    private void InisialisasiBankSoal()
    {
        switch (levelKuis)
        {
            case 1:
                bankSoal = BuatBankSoalLevel1();
                break;

            case 2:
                bankSoal = BuatBankSoalLevel2();
                break;

            case 3:
                bankSoal = BuatBankSoalLevel3();
                break;

            default:
                Debug.LogWarning("[KuisManager] levelKuis (" + levelKuis + ") belum memiliki bank soal. Menggunakan Bank Soal Level 1 sebagai cadangan.");
                bankSoal = BuatBankSoalLevel1();
                break;
        }
    }

    private List<DataSoalKuis> BuatBankSoalLevel1()
    {
        return new List<DataSoalKuis>
        {
            new DataSoalKuis
            {
                idSoal = 1,
                pertanyaan = "Sampah yang berasal dari sisa makhluk hidup dan mudah membusuk disebut sampah...",
                pilihanJawaban = new string[] { "Anorganik", "Organik", "Plastik", "Berbahaya" },
                indexJawabanBenar = 1
            },
            new DataSoalKuis
            {
                idSoal = 2,
                pertanyaan = "Manakah kelompok sampah berikut yang termasuk sampah organik?",
                pilihanJawaban = new string[]
                {
                    "Bungkus makanan ringan dan kaleng",
                    "Botol plastik dan styrofoam",
                    "Kulit pisang, daun kering, dan cangkang telur",
                    "Kantong plastik dan gelas plastik"
                },
                indexJawabanBenar = 2
            },
            new DataSoalKuis
            {
                idSoal = 3,
                pertanyaan = "Mengapa botol plastik dan kaleng harus dibuang ke tempat sampah anorganik?",
                pilihanJawaban = new string[]
                {
                    "Karena sangat sulit terurai oleh tanah",
                    "Karena cepat membusuk dalam satu hari",
                    "Karena dapat langsung menjadi pupuk",
                    "Karena berasal dari sisa makanan"
                },
                indexJawabanBenar = 0
            },
            new DataSoalKuis
            {
                idSoal = 4,
                pertanyaan = "Kelompok sampah berikut yang semuanya termasuk sampah anorganik adalah...",
                pilihanJawaban = new string[]
                {
                    "Tulang ikan, tomat, dan kulit jeruk",
                    "Sisa apel, tulang ayam, dan daun kering",
                    "Botol plastik, kaleng merah, dan styrofoam",
                    "Cangkang telur, semangka, dan bungkus makanan"
                },
                indexJawabanBenar = 2
            },
            new DataSoalKuis
            {
                idSoal = 5,
                pertanyaan = "Setelah makan buah jeruk dan minum dengan gelas plastik, bagaimana cara membuang sampahnya?",
                pilihanJawaban = new string[]
                {
                    "Buang keduanya ke tempat sampah organik",
                    "Buang keduanya ke tempat sampah anorganik",
                    "Kulit jeruk ke anorganik, gelas plastik ke organik",
                    "Kulit jeruk ke organik, gelas plastik ke anorganik"
                },
                indexJawabanBenar = 3
            },
            new DataSoalKuis
            {
                idSoal = 6,
                pertanyaan = "Sawi kering, potongan tomat, dan kulit semangka termasuk jenis sampah...",
                pilihanJawaban = new string[] { "Anorganik", "Organik", "Logam", "Kaca" },
                indexJawabanBenar = 1
            },
            new DataSoalKuis
            {
                idSoal = 7,
                pertanyaan = "Sendok plastik, garpu plastik, dan wadah plastik termasuk jenis sampah...",
                pilihanJawaban = new string[] { "Anorganik", "Organik", "Daun kering", "Sisa makanan" },
                indexJawabanBenar = 0
            },
            new DataSoalKuis
            {
                idSoal = 8,
                pertanyaan = "Daun kering dan sisa sayuran dapat diolah kembali menjadi...",
                pilihanJawaban = new string[]
                {
                    "Botol plastik baru",
                    "Pupuk kompos untuk tanaman",
                    "Kaleng minuman",
                    "Kantong belanja"
                },
                indexJawabanBenar = 1
            },
            new DataSoalKuis
            {
                idSoal = 9,
                pertanyaan = "Membawa botol minum sendiri dari rumah ke sekolah bertujuan untuk...",
                pilihanJawaban = new string[]
                {
                    "Mengurangi sampah plastik (Reduce)",
                    "Menambah sampah botol plastik",
                    "Membuang sampah sembarangan",
                    "Mengotori halaman sekolah"
                },
                indexJawabanBenar = 0
            },
            new DataSoalKuis
            {
                idSoal = 10,
                pertanyaan = "Botol plastik bekas dan kaleng minuman dapat dimanfaatkan kembali (Reuse) menjadi...",
                pilihanJawaban = new string[]
                {
                    "Pot tanaman atau kerajinan tangan",
                    "Pupuk kompos untuk tanaman",
                    "Makanan untuk hewan peliharaan",
                    "Campuran tanah agar subur"
                },
                indexJawabanBenar = 0
            },
            new DataSoalKuis
            {
                idSoal = 11,
                pertanyaan = "Apa yang terjadi jika sampah sisa makanan dicampur dengan sampah plastik?",
                pilihanJawaban = new string[]
                {
                    "Plastik ikut cepat membusuk",
                    "Tanah langsung menjadi subur",
                    "Menimbulkan bau tidak sedap dan sulit didaur ulang",
                    "Sampah akan hilang dengan sendirinya"
                },
                indexJawabanBenar = 2
            },
            new DataSoalKuis
            {
                idSoal = 12,
                pertanyaan = "Bungkus makanan ringan dan botol minuman plastik bekas harus dibuang ke tempat sampah...",
                pilihanJawaban = new string[] { "Organik", "Pupuk kompos", "Sisa dapur", "Anorganik" },
                indexJawabanBenar = 3
            },
            new DataSoalKuis
            {
                idSoal = 13,
                pertanyaan = "Apa akibatnya jika kantong plastik dan styrofoam dibuang sembarangan ke tanah?",
                pilihanJawaban = new string[]
                {
                    "Akan terurai dalam satu minggu",
                    "Menyuburkan tanaman di sekolah",
                    "Berubah menjadi air yang bersih",
                    "Mencemari tanah karena sulit terurai"
                },
                indexJawabanBenar = 3
            },
            new DataSoalKuis
            {
                idSoal = 14,
                pertanyaan = "Sampah yang bukan berasal dari makhluk hidup dan sulit terurai seperti plastik disebut sampah...",
                pilihanJawaban = new string[] { "Organik basah", "Organik kering", "Anorganik", "Kompos" },
                indexJawabanBenar = 2
            },
            new DataSoalKuis
            {
                idSoal = 15,
                pertanyaan = "Mengapa kita harus membuang sampah sesuai jenisnya di sekolah?",
                pilihanJawaban = new string[]
                {
                    "Agar tempat sampah cepat penuh",
                    "Agar bersih dan sampah mudah didaur ulang",
                    "Agar petugas kebersihan tidak bekerja",
                    "Agar sampah dapat dibakar di kelas"
                },
                indexJawabanBenar = 1
            }
        };
    }

    private List<DataSoalKuis> BuatBankSoalLevel2()
    {
        return new List<DataSoalKuis>
        {
            new DataSoalKuis
            {
                idSoal = 1,
                pertanyaan = "Kelas sudah terang oleh cahaya matahari. Lampu kelas sebaiknya...",
                pilihanJawaban = new string[] { "Dinyalakan terus", "Dimatikan", "Ditambah lagi", "Dibiarkan saja" },
                indexJawabanBenar = 1
            },
            new DataSoalKuis
            {
                idSoal = 2,
                pertanyaan = "Sebelum keluar dari kelas yang kosong, lampu dan kipas angin harus...",
                pilihanJawaban = new string[] { "Dimatikan", "Dinyalakan", "Dibiarkan berputar", "Diputar lebih kencang" },
                indexJawabanBenar = 0
            },
            new DataSoalKuis
            {
                idSoal = 3,
                pertanyaan = "Pelajaran sudah selesai. Komputer dan proyektor di kelas harus...",
                pilihanJawaban = new string[] { "Dibiarkan menyala", "Ditutup kain saja", "Dimatikan", "Ditinggal pergi" },
                indexJawabanBenar = 2
            },
            new DataSoalKuis
            {
                idSoal = 4,
                pertanyaan = "Charger HP yang sudah tidak dipakai sebaiknya...",
                pilihanJawaban = new string[] { "Dibiarkan menancap", "Disiram air", "Ditutup bantal", "Dicabut dari stopkontak" },
                indexJawabanBenar = 3
            },
            new DataSoalKuis
            {
                idSoal = 5,
                pertanyaan = "Agar kelas terang pada siang hari tanpa lampu, kita bisa...",
                pilihanJawaban = new string[]
                {
                    "Membuka jendela dan tirai",
                    "Menutup semua pintu",
                    "Mematikan kipas angin",
                    "Menutup jendela kelas"
                },
                indexJawabanBenar = 0
            },
            new DataSoalKuis
            {
                idSoal = 6,
                pertanyaan = "Jika baterai HP sudah penuh 100%, apa yang harus dilakukan?",
                pilihanJawaban = new string[]
                {
                    "Terus mengecas seharian",
                    "Mencabut chargernya",
                    "Menambah kabel listrik",
                    "Membiarkannya tercolok"
                },
                indexJawabanBenar = 1
            },
            new DataSoalKuis
            {
                idSoal = 7,
                pertanyaan = "Benda yang ditempel di dekat saklar agar kita ingat mematikan lampu adalah...",
                pilihanJawaban = new string[] { "Kertas ulangan", "Bungkus jajan", "Daun kering", "Stiker pengingat" },
                indexJawabanBenar = 3
            },
            new DataSoalKuis
            {
                idSoal = 8,
                pertanyaan = "Setelah selesai mencuci tangan, keran air harus...",
                pilihanJawaban = new string[] { "Dibiarkan menetes", "Dibuka lebih besar", "Ditutup sampai rapat", "Ditinggal mengalir" },
                indexJawabanBenar = 2
            },
            new DataSoalKuis
            {
                idSoal = 9,
                pertanyaan = "Keran air di sekolah bocor dan menetes terus. Kita harus...",
                pilihanJawaban = new string[] { "Membiarkannya saja", "Bermain air di sana", "Melapor ke guru", "Menutupnya pakai kertas" },
                indexJawabanBenar = 2
            },
            new DataSoalKuis
            {
                idSoal = 10,
                pertanyaan = "Saat sedang menggosok gigi, keran air sebaiknya...",
                pilihanJawaban = new string[] { "Dibiarkan mengalir deras", "Dimatikan dulu", "Dibuka paling besar", "Dinyalakan terus" },
                indexJawabanBenar = 1
            },
            new DataSoalKuis
            {
                idSoal = 11,
                pertanyaan = "Jika keran air terus mengalir saat menyikat gigi, air yang terbuang bisa mencapai...",
                pilihanJawaban = new string[] { "1 sendok", "1 gelas", "Tidak ada", "18 liter" },
                indexJawabanBenar = 3
            },
            new DataSoalKuis
            {
                idSoal = 12,
                pertanyaan = "Cara mandi yang lebih hemat air adalah...",
                pilihanJawaban = new string[]
                {
                    "Mandi pakai shower secukupnya",
                    "Berendam lama di bak penuh",
                    "Membuang-buang air bersih",
                    "Menyalakan keran terus"
                },
                indexJawabanBenar = 0
            },
            new DataSoalKuis
            {
                idSoal = 13,
                pertanyaan = "Air bekas wudu yang masih bersih bisa dipakai lagi untuk...",
                pilihanJawaban = new string[] { "Diminum langsung", "Menyiram tanaman", "Mencuci piring", "Dibuang ke jalan" },
                indexJawabanBenar = 1
            },
            new DataSoalKuis
            {
                idSoal = 14,
                pertanyaan = "Di sekolah, kita harus saling mengingatkan untuk hemat listrik dan air bersama...",
                pilihanJawaban = new string[] { "Teman dan guru", "Orang lewat di jalan", "Penjaga toko", "Tidak ada yang diingatkan" },
                indexJawabanBenar = 0
            },
            new DataSoalKuis
            {
                idSoal = 15,
                pertanyaan = "Supaya listrik dan air tidak cepat habis, sikap hemat harus dilakukan...",
                pilihanJawaban = new string[]
                {
                    "Saat ada guru saja",
                    "Saat lomba saja",
                    "Setiap hari di sekolah dan rumah",
                    "Setahun sekali"
                },
                indexJawabanBenar = 2
            }
        };
    }

    private List<DataSoalKuis> BuatBankSoalLevel3()
    {
        return new List<DataSoalKuis>
        {
            new DataSoalKuis
            {
                idSoal = 1,
                pertanyaan = "Petak tanah penuh rumput liar. Sebelum menanam, tanah harus...",
                pilihanJawaban = new string[]
                {
                    "Dibiarkan saja",
                    "Dibersihkan dari rumput liar",
                    "Ditutup plastik",
                    "Langsung disiram air"
                },
                indexJawabanBenar = 1
            },
            new DataSoalKuis
            {
                idSoal = 2,
                pertanyaan = "Kamu boleh memilih bibit sendiri. Apa untungnya?",
                pilihanJawaban = new string[]
                {
                    "Tidak perlu disiram",
                    "Hama tidak datang",
                    "Lebih semangat merawatnya",
                    "Tanaman cepat besar"
                },
                indexJawabanBenar = 2
            },
            new DataSoalKuis
            {
                idSoal = 3,
                pertanyaan = "Bibit sudah ditanam di petak. Apa yang dilakukan berikutnya?",
                pilihanJawaban = new string[]
                {
                    "Menyiram tanaman",
                    "Mencabut bibit",
                    "Membakar tanah",
                    "Menutup dengan plastik"
                },
                indexJawabanBenar = 0
            },
            new DataSoalKuis
            {
                idSoal = 4,
                pertanyaan = "Tanaman layu karena kurang air. Alat mana yang tepat?",
                pilihanJawaban = new string[] { "Bibit", "Pupuk", "Gunting", "Gembor" },
                indexJawabanBenar = 3
            },
            new DataSoalKuis
            {
                idSoal = 5,
                pertanyaan = "Agar tumbuh sehat, tanaman butuh...",
                pilihanJawaban = new string[]
                {
                    "Air saja tanpa cahaya",
                    "Tanah kering dan batu",
                    "Air, sinar matahari, dan pupuk",
                    "Pasir pantai saja"
                },
                indexJawabanBenar = 2
            },
            new DataSoalKuis
            {
                idSoal = 6,
                pertanyaan = "Waktu yang baik untuk menyiram tanaman adalah...",
                pilihanJawaban = new string[]
                {
                    "Tengah malam",
                    "Pagi dan sore hari",
                    "Saat hujan lebat",
                    "Setahun sekali"
                },
                indexJawabanBenar = 1
            },
            new DataSoalKuis
            {
                idSoal = 7,
                pertanyaan = "Hujan deras baru turun dan tanah sudah basah. Apa yang tepat?",
                pilihanJawaban = new string[]
                {
                    "Tidak perlu menyiram dulu",
                    "Menyiram lebih banyak",
                    "Mencabut tanaman",
                    "Membuang bibit"
                },
                indexJawabanBenar = 0
            },
            new DataSoalKuis
            {
                idSoal = 8,
                pertanyaan = "Pupuk organik dibuat dari...",
                pilihanJawaban = new string[]
                {
                    "Botol plastik bekas",
                    "Kaleng minuman",
                    "Kantong kresek",
                    "Daun kering dan sisa sayur"
                },
                indexJawabanBenar = 3
            },
            new DataSoalKuis
            {
                idSoal = 9,
                pertanyaan = "Pupuk organik berguna untuk...",
                pilihanJawaban = new string[]
                {
                    "Menyuburkan tanah",
                    "Membuat tanah keras",
                    "Menghalangi matahari",
                    "Membuat tanaman layu"
                },
                indexJawabanBenar = 0
            },
            new DataSoalKuis
            {
                idSoal = 10,
                pertanyaan = "Daun kering di taman sebaiknya...",
                pilihanJawaban = new string[]
                {
                    "Dibakar",
                    "Dibuat kompos",
                    "Dibuang ke selokan",
                    "Dibiarkan menumpuk"
                },
                indexJawabanBenar = 1
            },
            new DataSoalKuis
            {
                idSoal = 11,
                pertanyaan = "Tanah di pot sebaiknya dicampur dengan...",
                pilihanJawaban = new string[]
                {
                    "Kerikil saja",
                    "Pasir pantai",
                    "Kompos",
                    "Serpihan plastik"
                },
                indexJawabanBenar = 2
            },
            new DataSoalKuis
            {
                idSoal = 12,
                pertanyaan = "Rumput liar (gulma) tumbuh di dekat tanaman. Apa yang dilakukan?",
                pilihanJawaban = new string[] { "Disiram", "Dipupuk", "Dibiarkan", "Dibersihkan" },
                indexJawabanBenar = 3
            },
            new DataSoalKuis
            {
                idSoal = 13,
                pertanyaan = "Ada ulat memakan daun tanaman. Apa yang sebaiknya dilakukan?",
                pilihanJawaban = new string[]
                {
                    "Mengambil ulatnya",
                    "Membiarkannya",
                    "Mencabut tanamannya",
                    "Menyiram banyak air"
                },
                indexJawabanBenar = 0
            },
            new DataSoalKuis
            {
                idSoal = 14,
                pertanyaan = "Tanaman yang sudah mekar bisa mengundang...",
                pilihanJawaban = new string[] { "Tikus got", "Kupu-kupu", "Nyamuk", "Kecoa" },
                indexJawabanBenar = 1
            },
            new DataSoalKuis
            {
                idSoal = 15,
                pertanyaan = "Merawat tanaman setiap hari melatih sikap...",
                pilihanJawaban = new string[] { "Malas", "Boros", "Tanggung jawab", "Tidak peduli" },
                indexJawabanBenar = 2
            }
        };
    }

    private string GetKeyBlacklist()
    {
        string namaScene = SceneManager.GetActiveScene().name;
        if (string.IsNullOrEmpty(namaScene))
        {
            namaScene = "Level" + Mathf.Max(1, levelKuis) + "_Kuis";
        }
        return "KuisSalah_" + namaScene;
    }

    private string GetKeySoalTerakhir()
    {
        string namaScene = SceneManager.GetActiveScene().name;
        if (string.IsNullOrEmpty(namaScene))
        {
            namaScene = "Level" + Mathf.Max(1, levelKuis) + "_Kuis";
        }
        return "KuisTerakhir_" + namaScene;
    }

    private void IsiHashSetDariString(HashSet<int> targetSet, string dataTersimpan)
    {
        targetSet.Clear();
        if (string.IsNullOrEmpty(dataTersimpan))
            return;

        string[] potongan = dataTersimpan.Split(',');
        foreach (string s in potongan)
        {
            if (int.TryParse(s.Trim(), out int id) && id > 0)
            {
                targetSet.Add(id);
            }
        }
    }

    private void MuatBlacklistSoalSalah()
    {
        string dataSalah = PlayerPrefs.GetString(GetKeyBlacklist(), "");
        IsiHashSetDariString(daftarIdSoalSalah, dataSalah);

        string dataTerakhir = PlayerPrefs.GetString(GetKeySoalTerakhir(), "");
        IsiHashSetDariString(daftarIdSoalTerakhir, dataTerakhir);
    }

    private void CatatSoalSalahKeBlacklist(int idSoalSalah)
    {
        if (idSoalSalah <= 0)
            return;

        MuatBlacklistSoalSalah();
        if (daftarIdSoalSalah.Add(idSoalSalah))
        {
            List<string> listId = new List<string>();
            foreach (int id in daftarIdSoalSalah)
            {
                listId.Add(id.ToString());
            }

            PlayerPrefs.SetString(GetKeyBlacklist(), string.Join(",", listId));
            PlayerPrefs.Save();
        }
    }

    private void SusunSoalSesiAcak()
    {
        if (bankSoal == null || bankSoal.Count == 0)
        {
            InisialisasiBankSoal();
        }

        MuatBlacklistSoalSalah();

        List<DataSoalKuis> soalTersedia = new List<DataSoalKuis>();

        // Prioritas 1: Filter bankSoal dengan membuang ID di keySoalSalah DAN ID di keySoalTerakhir
        foreach (DataSoalKuis soal in bankSoal)
        {
            if (soal != null &&
                !daftarIdSoalSalah.Contains(soal.idSoal) &&
                !daftarIdSoalTerakhir.Contains(soal.idSoal))
            {
                soalTersedia.Add(soal);
            }
        }

        // Prioritas 2 (Fallback jika sisa soal < 5): Reset keySoalSalah dulu,
        // lalu tetap buang ID di keySoalTerakhir agar 5 soal baru DIJAMIN berbeda dari sesi sebelumnya
        if (soalTersedia.Count < 5)
        {
            PlayerPrefs.DeleteKey(GetKeyBlacklist());
            PlayerPrefs.Save();
            daftarIdSoalSalah.Clear();

            soalTersedia.Clear();
            foreach (DataSoalKuis soal in bankSoal)
            {
                if (soal != null && !daftarIdSoalTerakhir.Contains(soal.idSoal))
                {
                    soalTersedia.Add(soal);
                }
            }
        }

        // Prioritas 3 (Fallback keamanan): Jika masih < 5, gunakan seluruh bankSoal
        if (soalTersedia.Count < 5)
        {
            soalTersedia.Clear();
            soalTersedia.AddRange(bankSoal);
        }

        // Fisher-Yates Shuffle menggunakan seed unik berbasis Guid.NewGuid() agar tiap perangkat & sesi berbeda
        System.Random rng = new System.Random(System.Guid.NewGuid().GetHashCode());
        for (int i = soalTersedia.Count - 1; i > 0; i--)
        {
            int j = rng.Next(0, i + 1);
            DataSoalKuis temp = soalTersedia[i];
            soalTersedia[i] = soalTersedia[j];
            soalTersedia[j] = temp;
        }

        // Ambil 5 soal pertama ke dalam daftarSoal & simpan 5 ID terpilih ke keySoalTerakhir
        int jumlahAmbil = Mathf.Min(5, soalTersedia.Count);
        daftarSoal = new List<DataSoalKuis>(jumlahAmbil);
        List<string> idSesiIni = new List<string>(jumlahAmbil);

        for (int i = 0; i < jumlahAmbil; i++)
        {
            daftarSoal.Add(soalTersedia[i]);
            idSesiIni.Add(soalTersedia[i].idSoal.ToString());
        }

        PlayerPrefs.SetString(GetKeySoalTerakhir(), string.Join(",", idSesiIni));
        PlayerPrefs.Save();
    }

    // =====================================================
    // AUTO-BIND REFERENSI HIERARCHY & SPRITE
    // =====================================================

    private void CariReferensiOtomatis()
    {
#if UNITY_EDITOR
        if (spriteNomorSoal == null || spriteNomorSoal.Length < 5)
        {
            spriteNomorSoal = new Sprite[5];
        }
        for (int i = 0; i < 5; i++)
        {
            if (spriteNomorSoal[i] == null)
            {
                spriteNomorSoal[i] = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(
                    "Assets/Sprites/Button/no" + (i + 1) + ".png"
                );
            }
        }

        if (spriteAIDiam == null)
            spriteAIDiam = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Characters/AI/Diam.png");

        if (spriteAIHore == null)
            spriteAIHore = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Characters/AI/hore.png");

        if (spriteAIBerfikir == null)
            spriteAIBerfikir = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Characters/AI/berfikir.png");

        if (spriteAIMenangis == null)
            spriteAIMenangis = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Characters/AI/menangis.png");

        // Auto-load Sprite Skor (20, 40, 60, 80, 100) jika belum di-assign di Inspector
        if (spriteSkor20 == null)
            spriteSkor20 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/20.png");
        if (spriteSkor40 == null)
            spriteSkor40 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/40.png");
        if (spriteSkor60 == null)
            spriteSkor60 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/60.png");
        if (spriteSkor80 == null)
            spriteSkor80 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/80.png");
        if (spriteSkor100 == null)
            spriteSkor100 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/100.png");

        // Auto-load Sprite Pecahan (1/5 sampai 5/5) jika belum di-assign di Inspector
        if (spritePecahan1_5 == null)
            spritePecahan1_5 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/15.png");
        if (spritePecahan2_5 == null)
            spritePecahan2_5 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/25.png");
        if (spritePecahan3_5 == null)
            spritePecahan3_5 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/35.png");
        if (spritePecahan4_5 == null)
            spritePecahan4_5 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/45.png");
        if (spritePecahan5_5 == null)
            spritePecahan5_5 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/55.png");
#endif

        if (karakterAI == null)
        {
            GameObject objAI = CariObjek("KarakterAI");
            if (objAI != null) karakterAI = objAI.GetComponent<Image>();
        }

        if (bannerNomorSoal == null)
        {
            GameObject obj = CariObjek("BannerNomorSoal");
            if (obj != null) bannerNomorSoal = obj.GetComponent<Image>();
        }

        if (teksPertanyaan == null)
        {
            GameObject obj = CariObjek("TeksPertanyaan");
            if (obj != null) teksPertanyaan = obj.GetComponent<TextMeshProUGUI>();
        }

        if (teksSkor == null)
        {
            GameObject obj = CariObjek("TeksSkor");
            if (obj != null) teksSkor = obj.GetComponent<TextMeshProUGUI>();
        }

        if (teksTimer == null)
        {
            GameObject obj = CariObjek("TeksTimer");
            if (obj != null) teksTimer = obj.GetComponent<TextMeshProUGUI>();
        }

        string[] namaTombol = { "Btn_PilihanA", "Btn_PilihanB", "Btn_PilihanC", "Btn_PilihanD" };

        if (tombolPilihan == null || tombolPilihan.Length < 4)
            tombolPilihan = new Button[4];

        if (teksPilihan == null || teksPilihan.Length < 4)
            teksPilihan = new TextMeshProUGUI[4];

        if (blinkOverlayPilihan == null || blinkOverlayPilihan.Length < 4)
            blinkOverlayPilihan = new Image[4];

        for (int i = 0; i < 4; i++)
        {
            if (tombolPilihan[i] == null)
            {
                GameObject btnObj = CariObjek(namaTombol[i]);
                if (btnObj != null)
                {
                    tombolPilihan[i] = btnObj.GetComponent<Button>();
                }
            }

            if (tombolPilihan[i] != null)
            {
                if (teksPilihan[i] == null)
                {
                    Transform tText = tombolPilihan[i].transform.Find("Text (TMP)");
                    if (tText != null)
                        teksPilihan[i] = tText.GetComponent<TextMeshProUGUI>();
                    else
                        teksPilihan[i] = tombolPilihan[i].GetComponentInChildren<TextMeshProUGUI>(true);
                }

                if (blinkOverlayPilihan[i] == null)
                {
                    Transform tBlink = tombolPilihan[i].transform.Find("BlinkOverlay");
                    if (tBlink != null)
                    {
                        blinkOverlayPilihan[i] = tBlink.GetComponent<Image>();
                    }
                }
            }
        }

        // Auto-find PanelMenang & PanelKalah beserta komponen di dalamnya
        PastikanReferensiPanelHasil(false);
    }

    private void PastikanReferensiPanelHasil(bool tampilkanLogError)
    {
#if UNITY_EDITOR
        if (spritePapanMenang == null)
            spritePapanMenang = MuatSpriteTerbesarDiPath("Assets/Sprites/Panel/Level 1/Menang! Hore, Kamu Lulus!.png");
        if (spritePapanKalah == null)
            spritePapanKalah = MuatSpriteTerbesarDiPath("Assets/Sprites/Panel/Level 1/Colorful KALAH! Game Dialog.png");

        if (spriteSkor0 == null)
            spriteSkor0 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/0.png");
        if (spriteSkor20 == null)
            spriteSkor20 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/20.png");
        if (spriteSkor40 == null)
            spriteSkor40 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/40.png");
        if (spriteSkor60 == null)
            spriteSkor60 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/60.png");
        if (spriteSkor80 == null)
            spriteSkor80 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/80.png");
        if (spriteSkor100 == null)
            spriteSkor100 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/100.png");

        if (spritePecahan0_5 == null)
            spritePecahan0_5 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/05.png");
        if (spritePecahan1_5 == null)
            spritePecahan1_5 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/15.png");
        if (spritePecahan2_5 == null)
            spritePecahan2_5 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/25.png");
        if (spritePecahan3_5 == null)
            spritePecahan3_5 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/35.png");
        if (spritePecahan4_5 == null)
            spritePecahan4_5 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/45.png");
        if (spritePecahan5_5 == null)
            spritePecahan5_5 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/55.png");
#endif

        // 1. Cari Canvas di scene untuk Transform.Find("PanelMenang") dan Transform.Find("PanelKalah")
        Canvas[] daftarCanvas = FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        if (panelMenang == null)
        {
            foreach (Canvas c in daftarCanvas)
            {
                if (c == null) continue;
                Transform tMenang = c.transform.Find("PanelMenang");
                if (tMenang == null) tMenang = CariChildRekursif(c.transform, "PanelMenang");
                if (tMenang != null)
                {
                    panelMenang = tMenang.gameObject;
                    break;
                }
            }

            if (panelMenang == null)
            {
                panelMenang = CariObjek("PanelMenang");
            }
        }

        if (panelMenang != null)
        {
            PerbaikiTampilanPanelDanPapan(panelMenang, "PapanMenang", spritePapanMenang, new Vector2(455f, 360f));
            Transform papanMenang = panelMenang.transform.Find("PapanMenang");
            Transform rootCariMenang = (papanMenang != null) ? papanMenang : panelMenang.transform;

            if (imgIsiSkorMenang == null)
            {
                Transform t = rootCariMenang.Find("ImgIsiSkor");
                if (t == null) t = CariChildRekursif(panelMenang.transform, "ImgIsiSkor");
                if (t != null) imgIsiSkorMenang = t.GetComponent<Image>();
            }

            if (imgIsiBenarMenang == null)
            {
                Transform t = rootCariMenang.Find("ImgIsiBenar");
                if (t == null) t = CariChildRekursif(panelMenang.transform, "ImgIsiBenar");
                if (t != null) imgIsiBenarMenang = t.GetComponent<Image>();
            }

            if (btnUlangiMenang == null)
            {
                Transform t = rootCariMenang.Find("BtnUlangi");
                if (t == null) t = CariChildRekursif(panelMenang.transform, "BtnUlangi");
                if (t != null) btnUlangiMenang = t.GetComponent<Button>();
            }

            if (btnLanjutLevel == null)
            {
                Transform t = rootCariMenang.Find("BtnLanjutLevel");
                if (t == null) t = CariChildRekursif(panelMenang.transform, "BtnLanjutLevel");
                if (t != null) btnLanjutLevel = t.GetComponent<Button>();
            }
        }
        else if (tampilkanLogError)
        {
            Debug.LogError("[KuisManager] Objek 'PanelMenang' tidak ditemukan di dalam Canvas maupun Inspector! Pastikan nama objek di Hierarchy adalah 'PanelMenang'.");
        }

        if (panelKalah == null)
        {
            foreach (Canvas c in daftarCanvas)
            {
                if (c == null) continue;
                Transform tKalah = c.transform.Find("PanelKalah");
                if (tKalah == null) tKalah = CariChildRekursif(c.transform, "PanelKalah");
                if (tKalah != null)
                {
                    panelKalah = tKalah.gameObject;
                    break;
                }
            }

            if (panelKalah == null)
            {
                panelKalah = CariObjek("PanelKalah");
            }
        }

        if (panelKalah != null)
        {
            PerbaikiTampilanPanelDanPapan(panelKalah, "PapanKalah", spritePapanKalah, new Vector2(472f, 368f));
            Transform papanKalah = panelKalah.transform.Find("PapanKalah");
            Transform rootCariKalah = (papanKalah != null) ? papanKalah : panelKalah.transform;

            if (imgIsiSkorKalah == null)
            {
                Transform t = rootCariKalah.Find("ImgIsiSkor");
                if (t == null) t = CariChildRekursif(panelKalah.transform, "ImgIsiSkor");
                if (t != null) imgIsiSkorKalah = t.GetComponent<Image>();
            }

            if (imgIsiSalahKalah == null)
            {
                Transform t = rootCariKalah.Find("ImgIsiSalah");
                if (t == null) t = CariChildRekursif(panelKalah.transform, "ImgIsiSalah");
                if (t != null) imgIsiSalahKalah = t.GetComponent<Image>();
            }

            if (btnUlangiKalah == null)
            {
                Transform t = rootCariKalah.Find("BtnUlangi");
                if (t == null) t = CariChildRekursif(panelKalah.transform, "BtnUlangi");
                if (t != null) btnUlangiKalah = t.GetComponent<Button>();
            }
        }
        else if (tampilkanLogError)
        {
            Debug.LogError("[KuisManager] Objek 'PanelKalah' tidak ditemukan di dalam Canvas maupun Inspector! Pastikan nama objek di Hierarchy adalah 'PanelKalah'.");
        }

        PasangListenerTombolHasil();
    }

    private GameObject CariObjek(string nama)
    {
        if (string.IsNullOrEmpty(nama)) return null;

        GameObject obj = GameObject.Find(nama);
        if (obj != null) return obj;

        string namaTrim = nama.Trim();
        Transform[] semuaTransform = Resources.FindObjectsOfTypeAll<Transform>();
        foreach (Transform t in semuaTransform)
        {
            if (t != null && t.hideFlags == HideFlags.None && t.gameObject.scene.isLoaded)
            {
                if (t.name == nama || t.name.Trim().Equals(namaTrim, System.StringComparison.OrdinalIgnoreCase))
                {
                    return t.gameObject;
                }
            }
        }
        return null;
    }

    private Transform CariChildRekursif(Transform induk, string namaChild)
    {
        if (induk == null || string.IsNullOrEmpty(namaChild)) return null;

        string namaTrim = namaChild.Trim();
        foreach (Transform child in induk)
        {
            if (child.name == namaChild || child.name.Trim().Equals(namaTrim, System.StringComparison.OrdinalIgnoreCase))
                return child;

            Transform hasil = CariChildRekursif(child, namaChild);
            if (hasil != null)
                return hasil;
        }
        return null;
    }

    private void PasangListenerTombol()
    {
        if (tombolPilihan == null) return;

        for (int i = 0; i < tombolPilihan.Length; i++)
        {
            if (tombolPilihan[i] == null) continue;

            int indexPilihan = i;
            tombolPilihan[i].onClick.RemoveAllListeners();
            tombolPilihan[i].onClick.AddListener(() => PilihJawaban(indexPilihan));
        }
    }

    private void PasangListenerTombolHasil()
    {
        if (btnUlangiMenang != null)
        {
            btnUlangiMenang.onClick.RemoveListener(UlangiKuis);
            btnUlangiMenang.onClick.AddListener(UlangiKuis);
        }

        if (btnUlangiKalah != null)
        {
            btnUlangiKalah.onClick.RemoveListener(UlangiKuis);
            btnUlangiKalah.onClick.AddListener(UlangiKuis);
        }

        if (btnLanjutLevel != null)
        {
            btnLanjutLevel.onClick.RemoveListener(LanjutLevel);
            btnLanjutLevel.onClick.AddListener(LanjutLevel);
        }
    }

    // =====================================================
    // MENAMPILKAN SOAL & BANNER NOMOR SOAL
    // =====================================================

    private void TampilkanSoal(int index)
    {
        if (daftarSoal == null || daftarSoal.Count == 0)
        {
            timerAktif = false;
            AturInteraksiTombol(false);
            Debug.LogWarning("[KuisManager] Daftar soal kosong untuk levelKuis = " + levelKuis + ".");
            return;
        }

        if (index < 0 || index >= daftarSoal.Count)
        {
            SelesaiKuis();
            return;
        }

        sedangMenjawab = false;
        sudahModeBerfikir = false;

        // Reset bersih posisi, skala, dan warna tombol serta posisi & ekspresi Karakter AI
        ResetTampilanTombolDanAI();
        AturInteraksiTombol(true);
        UbahEkspresiAI(spriteAIDiam);

        DataSoalKuis soal = daftarSoal[index];

        // 1. Ganti gambar BannerNomorSoal (SOAL 1/5 sampai SOAL 5/5)
        if (bannerNomorSoal != null && spriteNomorSoal != null &&
            index < spriteNomorSoal.Length && spriteNomorSoal[index] != null)
        {
            bannerNomorSoal.sprite = spriteNomorSoal[index];
        }

        // 2. Tampilkan teks pertanyaan
        if (teksPertanyaan != null)
        {
            teksPertanyaan.text = soal.pertanyaan;
        }

        // 3. Tampilkan keempat pilihan jawaban (A - D)
        for (int i = 0; i < 4; i++)
        {
            if (teksPilihan != null && i < teksPilihan.Length && teksPilihan[i] != null)
            {
                string isiPilihan = (soal.pilihanJawaban != null && i < soal.pilihanJawaban.Length)
                    ? soal.pilihanJawaban[i]
                    : "";
                teksPilihan[i].text = isiPilihan;
            }
        }

        // 4. Reset timer ke 30 detik untuk soal ini
        sisaWaktu = waktuPerSoal;
        timerAktif = true;
        UpdateTimerUI();
    }

    // =====================================================
    // LOGIKA MEMILIH JAWABAN & ANIMASI HALUS
    // =====================================================

    public void PilihJawaban(int indexPilihan)
    {
        if (kuisSelesai || sedangMenjawab)
            return;

        if (daftarSoal == null || indexSoalSaatIni >= daftarSoal.Count)
            return;

        sedangMenjawab = true;
        timerAktif = false; // Hentikan timer sementara saat animasi jawaban berjalan

        // Nonaktifkan semua tombol agar tidak bisa double-click
        AturInteraksiTombol(false);

        // Putar suara klik dari AudioManager dengan aman (jika ada)
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayKlik();
        }

        DataSoalKuis soalAktif = daftarSoal[indexSoalSaatIni];
        int indexBenar = soalAktif.indexJawabanBenar;
        bool jawabanBenar = (indexPilihan == indexBenar);

        if (jawabanBenar)
        {
            jumlahBenar++;
            skorSaatIni += poinPerSoal;
            UpdateSkorUI();
            UbahEkspresiAI(spriteAIHore);
            PutarSuaraKuis(suaraSoalBenar);
            StartCoroutine(AnimasiJawabanBenar(indexPilihan));
        }
        else
        {
            CatatSoalSalahKeBlacklist(soalAktif.idSoal);
            UbahEkspresiAI(spriteAIMenangis);
            PutarSuaraKuis(suaraSoalSalah);
            StartCoroutine(AnimasiJawabanSalah(indexPilihan, indexBenar));
        }
    }

    private IEnumerator AnimasiJawabanBenar(int indexDiklik)
    {
        // 1. Biarkan Image.color tombol yang benar tetap Color.white (alpha 1f), redupkan 3 tombol lain,
        //    dan ubah warna teks tombol yang benar menjadi hijau tegas
        for (int i = 0; i < 4; i++)
        {
            if (i == indexDiklik)
            {
                if (imageTombol[i] != null)
                    imageTombol[i].color = Color.white;

                if (teksPilihan != null && i < teksPilihan.Length && teksPilihan[i] != null)
                {
                    teksPilihan[i].color = warnaTeksBenar;
                }
            }
            else
            {
                if (imageTombol[i] != null)
                    imageTombol[i].color = new Color(1f, 1f, 1f, alphaTombolRedup);
            }
        }

        RectTransform rtTombol = (indexDiklik >= 0 && indexDiklik < 4) ? rectTombol[indexDiklik] : null;
        float durasi = Mathf.Max(0.15f, durasiAnimasiBenar);
        float waktu = 0f;

        // 2. Animasi Pop/Bounce halus pada tombol (1f -> 1.07f -> 1f) + Loncat senang kecil pada Karakter AI (+30f)
        while (waktu < durasi)
        {
            waktu += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(waktu / durasi);

            // Kurva sinus halus (0 -> 1 -> 0)
            float gelombang = Mathf.Sin(t * Mathf.PI);

            if (rtTombol != null)
            {
                float skala = Mathf.Lerp(1f, skalaPopBenar, gelombang);
                rtTombol.localScale = new Vector3(skala, skala, 1f);
            }

            if (rectKarakterAI != null)
            {
                float offsetLoncat = gelombang * tinggiLoncatAI;
                rectKarakterAI.anchoredPosition = posisiAwalAI + new Vector2(0f, offsetLoncat);
            }

            yield return null;
        }

        if (rtTombol != null)
            rtTombol.localScale = Vector3.one;

        if (rectKarakterAI != null)
            rectKarakterAI.anchoredPosition = posisiAwalAI;

        if (jedaSebelumSoalBerikutnya > 0f)
        {
            yield return new WaitForSecondsRealtime(jedaSebelumSoalBerikutnya);
        }

        LanjutKeSoalBerikutnya();
    }

    private IEnumerator AnimasiJawabanSalah(int indexDiklik, int indexBenar)
    {
        // 1. Biarkan Image.color tombol yang diklik & tombol yang benar tetap Color.white (alpha 1f),
        //    redupkan 2 tombol sisanya, dan tandai warna teksnya (merah untuk salah, hijau untuk benar)
        for (int i = 0; i < 4; i++)
        {
            if (i == indexDiklik)
            {
                if (imageTombol[i] != null)
                    imageTombol[i].color = Color.white;

                if (teksPilihan != null && i < teksPilihan.Length && teksPilihan[i] != null)
                {
                    teksPilihan[i].color = warnaTeksSalah;
                }
            }
            else if (i == indexBenar)
            {
                if (imageTombol[i] != null)
                    imageTombol[i].color = Color.white;

                if (teksPilihan != null && i < teksPilihan.Length && teksPilihan[i] != null)
                {
                    teksPilihan[i].color = warnaTeksBenar;
                }
            }
            else
            {
                if (imageTombol[i] != null)
                    imageTombol[i].color = new Color(1f, 1f, 1f, alphaTombolRedup);
            }
        }

        RectTransform rtSalah = (indexDiklik >= 0 && indexDiklik < 4) ? rectTombol[indexDiklik] : null;
        Vector2 posAwalSalah = (indexDiklik >= 0 && indexDiklik < 4) ? posisiAwalTombol[indexDiklik] : Vector2.zero;

        float durasi = Mathf.Max(0.15f, durasiShakeSalah);
        float waktu = 0f;

        // 2. Animasi Horizontal Shake pada tombol yang salah + Karakter AI menunduk sedih pelan (-12f)
        while (waktu < durasi)
        {
            waktu += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(waktu / durasi);

            // Redaman bertahap agar getaran berhenti secara halus
            float redaman = 1f - t;
            float geserX = Mathf.Sin(t * Mathf.PI * 6f) * amplitudoShakeSalah * redaman;

            if (rtSalah != null)
            {
                rtSalah.anchoredPosition = posAwalSalah + new Vector2(geserX, 0f);
            }

            if (rectKarakterAI != null)
            {
                float turunY = -Mathf.SmoothStep(0f, turunSedihAI, Mathf.Clamp01(t * 1.8f));
                float getarHalusAI = Mathf.Sin(t * Mathf.PI * 4f) * 2.5f * redaman;
                rectKarakterAI.anchoredPosition = posisiAwalAI + new Vector2(getarHalusAI, turunY);
            }

            yield return null;
        }

        if (rtSalah != null)
            rtSalah.anchoredPosition = posAwalSalah;

        if (jedaSebelumSoalBerikutnya > 0f)
        {
            yield return new WaitForSecondsRealtime(jedaSebelumSoalBerikutnya);
        }

        if (rectKarakterAI != null)
            rectKarakterAI.anchoredPosition = posisiAwalAI;

        LanjutKeSoalBerikutnya();
    }

    private void WaktuHabisPerSoal()
    {
        if (kuisSelesai || sedangMenjawab)
            return;

        // Waktu habis (00:00) sebelum dijawab -> otomatis dianggap salah, catat ke blacklist, tunjukkan jawaban benar, AI menangis
        sedangMenjawab = true;
        AturInteraksiTombol(false);
        UbahEkspresiAI(spriteAIMenangis);
        PutarSuaraKuis(suaraSoalSalah);

        int indexBenar = -1;
        if (daftarSoal != null && indexSoalSaatIni < daftarSoal.Count && daftarSoal[indexSoalSaatIni] != null)
        {
            indexBenar = daftarSoal[indexSoalSaatIni].indexJawabanBenar;
            CatatSoalSalahKeBlacklist(daftarSoal[indexSoalSaatIni].idSoal);
        }

        StartCoroutine(AnimasiJawabanSalah(-1, indexBenar));
    }

    private void LanjutKeSoalBerikutnya()
    {
        indexSoalSaatIni++;

        if (daftarSoal != null && indexSoalSaatIni < daftarSoal.Count)
        {
            TampilkanSoal(indexSoalSaatIni);
        }
        else
        {
            SelesaiKuis();
        }
    }

    // =====================================================
    // SELESAI KUIS (TAMPILKAN PANEL MENANG / PANEL KALAH)
    // =====================================================

    private void SelesaiKuis()
    {
        kuisSelesai = true;
        timerAktif = false;
        sedangMenjawab = false;

        AturInteraksiTombol(false);
        ResetTampilanTombolDanAI();

        int totalSoal = (daftarSoal != null && daftarSoal.Count > 0) ? daftarSoal.Count : 5;
        jumlahBenar = Mathf.Clamp(skorSaatIni / Mathf.Max(1, poinPerSoal), 0, totalSoal);
        int jumlahSalah = Mathf.Clamp(totalSoal - jumlahBenar, 0, totalSoal);

        int levelAktif = DapatkanNomorLevelAktif();
        PlayerPrefs.SetInt("SkorKuisLevel" + levelAktif, skorSaatIni);
        PlayerPrefs.Save();

        Debug.Log("Kuis Selesai! Benar: " + jumlahBenar + "/5 | Salah: " + jumlahSalah + "/5 | Skor: " + skorSaatIni);

        // Panggil langsung fungsi untuk menampilkan PanelMenang atau PanelKalah
        TampilkanPanelHasil();
    }

    public void TampilkanPanelHasil()
    {
        // Hentikan timer & matikan interaksi tombol pilihan A-D
        timerAktif = false;
        kuisSelesai = true;
        AturInteraksiTombol(false);

        // Pastikan referensi PanelMenang, PanelKalah, Image, dan Button sudah terhubung
        PastikanReferensiPanelHasil(true);

        if (teksSkorAkhir != null)
        {
            teksSkorAkhir.text = skorSaatIni.ToString();
        }

        if (panelHasil != null && panelHasil != panelMenang && panelHasil != panelKalah)
        {
            // Aktifkan panelHasil hanya jika PanelMenang/PanelKalah berada di dalamnya
            bool indukDariPanelHasil =
                (panelMenang != null && panelMenang.transform.IsChildOf(panelHasil.transform)) ||
                (panelKalah != null && panelKalah.transform.IsChildOf(panelHasil.transform));

            if (indukDariPanelHasil || (panelMenang == null && panelKalah == null))
            {
                panelHasil.SetActive(true);
            }
        }

        // Aturan kelulusan berbasis SKOR: Lulus jika skor >= 80 (skor 80 atau 100)
        if (skorSaatIni >= 80)
        {
            // Buka level selanjutnya & simpan perolehan bintang karena pemain telah lulus level ini
            int levelAktif = DapatkanNomorLevelAktif();
            LevelSelectController.SelesaikanLevel(levelAktif);
            int bintangKuis = (skorSaatIni >= 100) ? 3 : 2;
            LevelSelectController.SimpanBintangLevel(levelAktif, bintangKuis);

            if (suaraMenang != null)
            {
                PutarSuaraKuis(suaraMenang);
            }

            if (panelKalah != null)
            {
                panelKalah.SetActive(false);
            }

            if (panelMenang != null)
            {
                AktifkanPanelDiPalingDepan(panelMenang);
            }
            else
            {
                Debug.LogError("[KuisManager] Gagal menampilkan PanelMenang karena referensi panelMenang masih kosong (null)!");
            }

            if (imgIsiSkorMenang != null)
            {
                imgIsiSkorMenang.gameObject.SetActive(true);
                imgIsiSkorMenang.sprite = (skorSaatIni >= 100) ? spriteSkor100 : spriteSkor80;
                imgIsiSkorMenang.preserveAspect = true;
            }

            if (imgIsiBenarMenang != null)
            {
                imgIsiBenarMenang.gameObject.SetActive(true);
                imgIsiBenarMenang.sprite = (skorSaatIni >= 100) ? spritePecahan5_5 : spritePecahan4_5;
                imgIsiBenarMenang.preserveAspect = true;
            }
        }
        // Jika skor < 80 (skor 60, 40, 20, atau 0) -> Tampilkan PanelKalah
        else
        {
            if (suaraKalah != null)
            {
                PutarSuaraKuis(suaraKalah);
            }

            if (panelMenang != null)
            {
                panelMenang.SetActive(false);
            }

            if (panelKalah != null)
            {
                AktifkanPanelDiPalingDepan(panelKalah);
            }
            else
            {
                Debug.LogError("[KuisManager] Gagal menampilkan PanelKalah karena referensi panelKalah masih kosong (null)!");
            }

            if (imgIsiSkorKalah != null)
            {
                imgIsiSkorKalah.gameObject.SetActive(true);

                if (skorSaatIni == 60)
                {
                    imgIsiSkorKalah.sprite = spriteSkor60;
                }
                else if (skorSaatIni == 40)
                {
                    imgIsiSkorKalah.sprite = spriteSkor40;
                }
                else if (skorSaatIni == 20)
                {
                    imgIsiSkorKalah.sprite = spriteSkor20;
                }
                else // skor == 0
                {
                    imgIsiSkorKalah.sprite = spriteSkor0;
                }

                imgIsiSkorKalah.preserveAspect = true;
            }

            if (imgIsiSalahKalah != null)
            {
                imgIsiSalahKalah.gameObject.SetActive(true);

                if (skorSaatIni == 60)
                {
                    imgIsiSalahKalah.sprite = spritePecahan3_5;
                }
                else if (skorSaatIni == 40)
                {
                    imgIsiSalahKalah.sprite = spritePecahan2_5;
                }
                else if (skorSaatIni == 20)
                {
                    imgIsiSalahKalah.sprite = spritePecahan1_5;
                }
                else // skor == 0
                {
                    imgIsiSalahKalah.sprite = spritePecahan0_5;
                }

                imgIsiSalahKalah.preserveAspect = true;
            }
        }
    }

    private void AktifkanPanelDiPalingDepan(GameObject targetPanel)
    {
        if (targetPanel == null) return;

        // Pastikan seluruh parent/induk dari panel (sampai ke Canvas) juga dalam keadaan aktif
        Transform t = targetPanel.transform;
        while (t != null)
        {
            if (!t.gameObject.activeSelf)
            {
                t.gameObject.SetActive(true);
            }
            if (t.GetComponent<Canvas>() != null)
            {
                break;
            }
            t = t.parent;
        }

        targetPanel.SetActive(true);
        targetPanel.transform.SetAsLastSibling();

        // Pastikan seluruh child langsung (seperti PapanMenang / PapanKalah) aktif & tampil utuh
        if (targetPanel == panelMenang)
        {
            PerbaikiTampilanPanelDanPapan(panelMenang, "PapanMenang", spritePapanMenang, new Vector2(455f, 360f));
        }
        else if (targetPanel == panelKalah)
        {
            PerbaikiTampilanPanelDanPapan(panelKalah, "PapanKalah", spritePapanKalah, new Vector2(472f, 368f));
        }

        for (int i = 0; i < targetPanel.transform.childCount; i++)
        {
            Transform child = targetPanel.transform.GetChild(i);
            if (child != null && (child.name.Contains("Papan") || !child.gameObject.activeSelf))
            {
                child.gameObject.SetActive(true);
            }
        }
    }

#if UNITY_EDITOR
    private Sprite MuatSpriteTerbesarDiPath(string assetPath)
    {
        Object[] semuaAsset = UnityEditor.AssetDatabase.LoadAllAssetsAtPath(assetPath);
        Sprite terbaik = null;
        float luasTerbesar = -1f;

        if (semuaAsset != null)
        {
            foreach (Object asset in semuaAsset)
            {
                if (asset is Sprite sp)
                {
                    float luas = sp.rect.width * sp.rect.height;
                    if (luas > luasTerbesar)
                    {
                        luasTerbesar = luas;
                        terbaik = sp;
                    }
                }
            }
        }

        if (terbaik == null)
        {
            terbaik = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        return terbaik;
    }
#endif

    private void RapikanLatarPanel(GameObject panelInduk)
    {
        if (panelInduk == null) return;

        RectTransform rtPanel = panelInduk.GetComponent<RectTransform>();
        if (rtPanel != null)
        {
            rtPanel.anchorMin = Vector2.zero;
            rtPanel.anchorMax = Vector2.one;
            rtPanel.pivot = new Vector2(0.5f, 0.5f);
            rtPanel.offsetMin = Vector2.zero;
            rtPanel.offsetMax = Vector2.zero;
            rtPanel.localScale = Vector3.one;
        }

        Image imgPanel = panelInduk.GetComponent<Image>();
        if (imgPanel != null)
        {
            imgPanel.enabled = true;
            imgPanel.sprite = null;
            if (imgPanel.color.a <= 0.05f)
            {
                imgPanel.color = new Color(0f, 0f, 0f, 0.78f);
            }
        }
    }

    private void PerbaikiTampilanPanelDanPapan(GameObject panelInduk, string namaPapan, Sprite spriteFallback, Vector2 ukuranDefaultPapan)
    {
        if (panelInduk == null) return;

        RapikanLatarPanel(panelInduk);

        Transform tPapan = panelInduk.transform.Find(namaPapan);
        if (tPapan == null)
        {
            tPapan = CariChildRekursif(panelInduk.transform, namaPapan);
        }
        if (tPapan == null) return;

        RectTransform rtPapan = tPapan.GetComponent<RectTransform>();
        if (rtPapan != null)
        {
            // Ubah dari Stretch negatif (yang menyusut <= 0 di layar kecil) ke Anchor tengah dengan ukuran eksplisit positif
            if (rtPapan.anchorMin != rtPapan.anchorMax || rtPapan.sizeDelta.x < 100f || rtPapan.sizeDelta.y < 100f)
            {
                rtPapan.anchorMin = new Vector2(0.5f, 0.5f);
                rtPapan.anchorMax = new Vector2(0.5f, 0.5f);
                rtPapan.pivot = new Vector2(0.5f, 0.5f);
                rtPapan.anchoredPosition = Vector2.zero;
                rtPapan.sizeDelta = ukuranDefaultPapan;
            }

            Vector3 s = rtPapan.localScale;
            float sx = Mathf.Approximately(s.x, 0f) ? 2.5f : s.x;
            float sy = Mathf.Approximately(s.y, 0f) ? 2.5f : s.y;
            rtPapan.localScale = new Vector3(sx, sy, 1f);
        }

        Image imgPapan = tPapan.GetComponent<Image>();
        if (imgPapan != null)
        {
            imgPapan.enabled = true;
            if ((imgPapan.sprite == null || imgPapan.sprite.rect.width < 80f || imgPapan.sprite.rect.height < 80f) && spriteFallback != null)
            {
                imgPapan.sprite = spriteFallback;
            }

            imgPapan.color = Color.white;
            imgPapan.preserveAspect = true;
            imgPapan.canvasRenderer.SetColor(Color.white);
            imgPapan.canvasRenderer.SetAlpha(1f);
        }

        // Pastikan seluruh elemen gambar anak di dalam papan tidak memiliki skala Z=0 atau alpha 0
        Image[] gambarAnak = tPapan.GetComponentsInChildren<Image>(true);
        foreach (Image img in gambarAnak)
        {
            if (img == null || img == imgPapan) continue;
            img.enabled = true;
            if (img.color.a <= 0.05f)
            {
                img.color = Color.white;
            }
            img.canvasRenderer.SetAlpha(1f);

            RectTransform rtAnak = img.rectTransform;
            if (rtAnak != null && Mathf.Approximately(rtAnak.localScale.z, 0f))
            {
                rtAnak.localScale = new Vector3(rtAnak.localScale.x, rtAnak.localScale.y, 1f);
            }
        }
    }

    // =====================================================
    // FUNGSI TOMBOL PANEL MENANG & PANEL KALAH
    // =====================================================

    public void UlangiKuis()
    {
        Time.timeScale = 1f;
        StopAllCoroutines();

        // Reset seluruh state kuis ke awal (SOAL 1/5, skor 0, timer 30 detik) dan muat ulang scene
        indexSoalSaatIni = 0;
        skorSaatIni = 0;
        jumlahBenar = 0;
        sisaWaktu = waktuPerSoal;
        kuisSelesai = false;
        sedangMenjawab = false;
        timerAktif = false;

        if (panelMenang != null) panelMenang.SetActive(false);
        if (panelKalah != null) panelKalah.SetActive(false);
        if (panelHasil != null) panelHasil.SetActive(false);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private int DapatkanNomorLevelAktif()
    {
        if (nomorLevel >= 1)
        {
            return nomorLevel;
        }

        int terdeteksi = LevelSelectController.DeteksiNomorLevelDariNamaScene(SceneManager.GetActiveScene().name);
        if (terdeteksi >= 1)
        {
            return terdeteksi;
        }

        return levelKuis >= 1 ? levelKuis : 1;
    }

    public void LanjutLevel()
    {
        Time.timeScale = 1f;

        int levelAktif = DapatkanNomorLevelAktif();
        LevelSelectController.SelesaikanLevel(levelAktif);

        string sceneTujuan = string.IsNullOrWhiteSpace(namaSceneLevelBerikutnya)
            ? "PilihLevel"
            : namaSceneLevelBerikutnya.Trim();

        // Pastikan alur selalu melewati PilihLevel terlebih dahulu (abaikan nilai lama *_Materi / *_Cutscene)
        if (sceneTujuan.EndsWith("_Cutscene", System.StringComparison.OrdinalIgnoreCase) ||
            sceneTujuan.EndsWith("_Materi", System.StringComparison.OrdinalIgnoreCase) ||
            !Application.CanStreamedLevelBeLoaded(sceneTujuan))
        {
            sceneTujuan = "PilihLevel";
        }

        SceneLoader.LoadWithLoading(sceneTujuan);
    }

    // =====================================================
    // HELPER UI (SKOR, TIMER, TOMBOL, OVERLAY)
    // =====================================================

    private void UpdateSkorUI()
    {
        if (teksSkor != null)
        {
            teksSkor.text = skorSaatIni.ToString();
        }
    }

    private void UpdateTimerUI()
    {
        if (teksTimer != null)
        {
            int totalDetik = Mathf.CeilToInt(sisaWaktu);
            if (totalDetik < 0) totalDetik = 0;

            int menit = totalDetik / 60;
            int detik = totalDetik % 60;

            teksTimer.text = string.Format("{0:00}:{1:00}", menit, detik);
        }
    }

    private void AturInteraksiTombol(bool aktif)
    {
        if (tombolPilihan == null) return;

        for (int i = 0; i < tombolPilihan.Length; i++)
        {
            if (tombolPilihan[i] != null)
            {
                tombolPilihan[i].interactable = aktif;
            }
        }
    }

    private void UbahEkspresiAI(Sprite spriteTarget)
    {
        if (karakterAI != null && spriteTarget != null)
        {
            karakterAI.sprite = spriteTarget;
        }
    }

    private void MatikanSemuaBlinkOverlay()
    {
        if (blinkOverlayPilihan == null) return;

        for (int i = 0; i < blinkOverlayPilihan.Length; i++)
        {
            if (blinkOverlayPilihan[i] != null)
            {
                Color c = blinkOverlayPilihan[i].color;
                blinkOverlayPilihan[i].color = new Color(c.r, c.g, c.b, 0f);
                blinkOverlayPilihan[i].raycastTarget = false;
            }
        }
    }

    // =====================================================
    // PENGELOLA AUDIO EFEK KUIS
    // =====================================================

    private void InisialisasiAudioKuis()
    {
        if (audioSourceKuis == null ||
            (AudioManager.Instance != null && audioSourceKuis == AudioManager.Instance.audioSource))
        {
            audioSourceKuis = GetComponent<AudioSource>();
            if (audioSourceKuis == null ||
                (AudioManager.Instance != null && audioSourceKuis == AudioManager.Instance.audioSource))
            {
                audioSourceKuis = gameObject.AddComponent<AudioSource>();
            }
        }

        if (audioSourceKuis != null)
        {
            audioSourceKuis.playOnAwake = false;
            audioSourceKuis.loop = false;
        }
    }

    private void PutarSuaraKuis(AudioClip clip)
    {
        if (audioSourceKuis == null)
        {
            InisialisasiAudioKuis();
        }

        if (audioSourceKuis != null && clip != null)
        {
            audioSourceKuis.Stop();
            audioSourceKuis.clip = clip;
            audioSourceKuis.volume = volumeSuaraKuis;
            audioSourceKuis.Play();
        }
    }

    private void HentikanSuaraKuis()
    {
        if (audioSourceKuis != null && audioSourceKuis.isPlaying)
        {
            audioSourceKuis.Stop();
        }
    }

    private void OnDisable()
    {
        HentikanSuaraKuis();
    }

    private void OnDestroy()
    {
        HentikanSuaraKuis();
    }
}
