using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Level4Game1Manager : MonoBehaviour
{
    public const string PREF_SKOR_GAME1 = "Level4_SkorGame1";
    public const string PREF_SKOR_GAME2 = "Level4_SkorGame2";
    public const string PREF_SKOR_GAME3 = "Level4_SkorGame3";
    public enum LangkahKerajinan
    {
        CuciBotol,
        PotongBotol,
        CatDanKuas,
        LemDanHiasan,
        PasangAlatTulis,
        Selesai
    }

    [Header("1. Referensi GameManager & Petunjuk")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private RectTransform workspaceDropArea;
    [SerializeField] private GameObject bannerLangkah1;
    [SerializeField] private GameObject bannerLangkah2;
    [SerializeField] private GameObject bannerLangkah3a;
    [SerializeField] private GameObject bannerLangkah3b;
    [SerializeField] private GameObject bannerLangkah4;
    [SerializeField] private Image redFlashOverlay;

    [Header("2. Storage Bar & Pop-up Drawer")]
    [SerializeField] private Button btnStorageAlat;
    [SerializeField] private Button btnStorageCat;
    [SerializeField] private Button btnStorageKuas;
    [SerializeField] private Button btnStorageHiasan;
    [SerializeField] private Button[] btnClosePopups;
    [SerializeField] private GameObject popupAlat;
    [SerializeField] private GameObject popupCat;
    [SerializeField] private GameObject popupKuas;
    [SerializeField] private GameObject popupHiasan;

    [Header("2b. Sub-Menu Popup_Hiasan (Kelinci & Beruang)")]
    [SerializeField] [Range(0.2f, 1f)] private float alphaKartuTemaTerkunci = 0.6f;
    [SerializeField] private Button btnPilihKelinci;
    [SerializeField] private Button btnPilihBeruang;
    [SerializeField] private Button btnKembaliSet;
    [SerializeField] private GameObject setKelinci;
    [SerializeField] private GameObject setBeruang;
    [SerializeField] private GameObject itemPopupMataKelinci;
    [SerializeField] private GameObject itemPopupMulutKelinci;
    [SerializeField] private GameObject itemPopupTelingaKelinci;
    [SerializeField] private GameObject itemPopupMataBeruang;
    [SerializeField] private GameObject itemPopupMulutBeruang;
    [SerializeField] private GameObject itemPopupTelingaBeruang;

    [Header("3a. Workspace - Tahap 1 & 2 (Cuci & Potong)")]
    [SerializeField] private GameObject botolBersih;
    [SerializeField] private GameObject labelBotol;
    [SerializeField] private GameObject nodaContainer;
    [SerializeField] private GameObject garisPotong;
    [SerializeField] private GameObject botolPotonganAtas;
    [SerializeField] private GameObject botolPotonganBawah;
    [SerializeField] private GameObject serpihanPlastik;

    [Header("3b. Workspace - Tahap 3a (Cat)")]
    [SerializeField] private GameObject botolBeningTegak;
    [SerializeField] private GameObject botolWarnaCoklat;
    [SerializeField] private GameObject botolWarnaKuning;
    [SerializeField] private GameObject botolWarnaPink;
    [SerializeField] private GameObject botolWarnaPutih;
    [SerializeField] private GameObject kalengMejaCoklat;
    [SerializeField] private GameObject kalengMejaKuning;
    [SerializeField] private GameObject kalengMejaPink;
    [SerializeField] private GameObject kalengMejaPutih;

    [Header("3b-2. Contoh Preview_Meja (Opsional, Terpisah dari Preview_Jadi)")]
    [SerializeField] private GameObject previewMejaBeruangCoklat;
    [SerializeField] private GameObject previewMejaBeruangKuning;
    [SerializeField] private GameObject previewMejaKelinciPink;
    [SerializeField] private GameObject previewMejaKelinciPutih;

    [Header("3b-3. Preview Jadi di Popup_Cat (Bisa Diklik)")]
    [SerializeField] private GameObject previewJadiKelinciPink;
    [SerializeField] private GameObject previewJadiKelinciPutih;
    [SerializeField] private GameObject previewJadiBeruangCoklat;
    [SerializeField] private GameObject previewJadiBeruangKuning;

    [Header("3c. Workspace - Tahap 3b (Hiasan)")]
    [SerializeField] private GameObject hiasanTerpasangMata;
    [SerializeField] private GameObject hiasanTerpasangMulut;
    [SerializeField] private GameObject hiasanTerpasangTelinga;
    [SerializeField] private GameObject hiasanMataBeruangTerpasang;
    [SerializeField] private GameObject hiasanMulutBeruangTerpasang;
    [SerializeField] private GameObject hiasanTelingaBeruangTerpasang;

    [Header("3d. Workspace - Tahap 4 (Finishing)")]
    [SerializeField] private GameObject alatTulisIsi;

    [Header("3e. Workspace - Efek Visual")]
    [SerializeField] private GameObject efekBusaSabun;
    [SerializeField] private GameObject efekLem;
    [SerializeField] private GameObject efekKilauTegak;
    [SerializeField] private GameObject efekKilauMiring;
    [SerializeField] private float durasiKilauAksi = 0.85f;

    [Header("4. Pengaturan Durasi & Penalti")]
    [SerializeField] private float cooldownPenalti = 0.6f;
    [SerializeField] private int penguranganSkorPenalti = 10;
    [SerializeField] private float durasiEfekCuci = 1f;
    [SerializeField] private float durasiEfekPotong = 1f;
    [SerializeField] private float durasiAnimasiCat = 0.8f;
    [SerializeField] private float alphaMaksimalFlashMerah = 0.38f;
    [SerializeField] private float durasiFlashMerah = 0.35f;

    [Header("5. Pengaturan Gosok Spons & Audio (Opsional)")]
    [SerializeField] private AudioSource audioSourceGosok;
    [SerializeField] private AudioClip sfxGosokSabun;
    [SerializeField] [Range(0f, 1f)] private float volumeGosok = 0.8f;
    [SerializeField] private float kecepatanGosokNoda = 2.5f;
    [SerializeField] private float radiusGosokTambahan = 65f;
    [SerializeField] private float radiusMunculBusa = 150f;
    [SerializeField] private float radiusCekNodaBusa = 140f;
    [SerializeField] private float jedaHilangBusaLokal = 0.2f;
    [SerializeField] private float durasiHilangBusa = 0.3f;
    [SerializeField] private float penguranganAlphaLabel = 0.14f;
    [SerializeField] private float jedaGosokLabel = 0.12f;
    [SerializeField] private float jarakMinGosokLabel = 24f;
    [SerializeField] private float batasHilangLabel = 0.15f;

    [Header("5b. Animasi Showcase Tempat Pensil (Opsional)")]
    [SerializeField] private float skalaShowcaseAkhir = 1.38f;
    [SerializeField] private float durasiZoomShowcase = 0.95f;
    [SerializeField] private float durasiTahanShowcase = 2.6f;
    [SerializeField] private bool autoFitShowcaseBawahHud = true;
    [SerializeField] private float paddingAtasShowcase = 28f;
    [SerializeField] private float paddingBawahShowcase = 32f;
    [SerializeField] private float maxSkalaAutoFit = 1.18f;
    [SerializeField] private float minSkalaAutoFit = 0.80f;
    [SerializeField] private bool pakaiModeShowcaseWow = true;
    [SerializeField] private float skalaShowcaseWow = 1.30f;
    [SerializeField] private Vector2 targetCenterShowcaseWow = new Vector2(28f, -5f);
    [SerializeField] private bool sembunyikanHudSaatShowcase = true;
    [SerializeField] private float faktorSkalaKilauShowcase = 1.25f;
    [Tooltip("Opsional. Jika kosong, otomatis memakai tengah Canvas + offsetTengahShowcase.")]
    [SerializeField] private RectTransform titikTengahShowcase;
    [Tooltip("Offset piksel UI dari pusat Canvas agar tempat pensil tidak menabrak HUD atas.")]
    [SerializeField] private Vector2 offsetTengahShowcase = new Vector2(0f, -35f);
    [SerializeField] private AudioSource audioSourceEfek;
    [SerializeField] private AudioClip sfxCringShowcase;
    [SerializeField] [Range(0f, 1f)] private float volumeEfek = 1f;
    [SerializeField] private GameObject panelAlatUtama;

    [Header("6. Skor Maksimal, Bintang & Transisi Game 2")]
    [SerializeField] private int skorMaksimalGame1 = 100;
    [SerializeField] private int batasBintang3 = 80;
    [SerializeField] private int batasBintang2 = 50;
    [SerializeField] private Button btnLanjutGame2;
    [SerializeField] private string namaSceneGame2 = "Level4_Game2_Celengan";

    private enum SetHiasan
    {
        None,
        Kelinci,
        Beruang
    }

    // Status langkah internal
    private LangkahKerajinan langkahSaatIni = LangkahKerajinan.CuciBotol;
    private bool sedangProsesAnimasi = false;
    private readonly List<Image> daftarNoda = new List<Image>();

    // Cache label botol agar ikut pudar saat digosok spons
    private Image[] labelImages;
    private Color[] warnaAsliLabelImages;
    private RectTransform labelRect;
    private bool labelSudahDicache = false;
    private float waktuGosokLabelTerakhir = 0f;
    private Vector2 posisiGosokLabelTerakhir = Vector2.zero;
    private bool sudahAdaPosisiGosokLabel = false;

    // Cache child bubble di dalam efekBusaSabun (1..19+) dan Image induk (jika ada)
    private class DataBusaSabun
    {
        public GameObject obj;
        public RectTransform rect;
        public Transform transform;
        public Vector3 skalaAsli;
        public Image[] images;
        public Color[] warnaAsliImages;
        public Coroutine coroutineAktif;
        public bool sedangFadeOut;
    }

    private readonly List<DataBusaSabun> daftarBusaSabun = new List<DataBusaSabun>();
    private Image parentBusaImage;
    private RectTransform parentBusaRect;
    private Color warnaAsliParentBusa = Color.white;
    private Coroutine coroutineParentBusa;
    private bool parentBusaSedangFadeOut = false;
    private Coroutine coroutineHilangBusa;
    private bool busaSabunSudahDicache = false;
    private float timerEvaluasiBusa = 0f;

    // Cache 2 efek kilau di belakang botol (tegak & miring)
    private class DataKilau
    {
        public GameObject obj;
        public Vector3 posisiAsli;
        public Vector3 skalaAsli;
        public Quaternion rotasiAsli;
        public Graphic[] grafik;
        public Color[] warnaAsliGrafik;
    }

    private DataKilau dataKilauTegak;
    private DataKilau dataKilauMiring;
    private bool kilauSudahDicache = false;
    private Coroutine coroutineKilauAksi;

    // Data transform awal showcase akhir tempat pensil
    private struct TransformAwalShowcase
    {
        public Transform target;
        public Vector3 posisiAwal;
        public Vector3 skalaAwal;
    }

    private readonly List<TransformAwalShowcase> dataShowcaseAktif = new List<TransformAwalShowcase>();
    private readonly List<GameObject> hudDisembunyikanShowcase = new List<GameObject>();
    private Coroutine coroutineShowcase;

    // Status drawer, tema aktif & progres tahap 3
    private int popupAktifIndex = -1;
    private bool sudahPilihSetHiasan = false;
    private SetHiasan setHiasanTerakhir = SetHiasan.None;
    private SetHiasan temaAktif = SetHiasan.None;
    private string warnaCatTerpilih = "";
    private bool sudahDilem = false;
    private SetHiasan setHiasanTerpilih = SetHiasan.None;
    private bool mataTerpasang = false;
    private bool mulutTerpasang = false;
    private bool telingaTerpasang = false;

    // Cooldown penalti & coroutine efek
    private float waktuPenaltiTerakhir = -10f;
    private Coroutine coroutineFlashMerah;

    public LangkahKerajinan LangkahSaatIni => langkahSaatIni;

    private void Awake()
    {
        if (gameManager == null)
        {
            gameManager = GetComponent<GameManager>();
        }

        CacheLabelBotolJikaBelum();
        CacheBusaSabunJikaBelum();
        CacheSemuaEfekKilauJikaBelum();
    }

    private void Start()
    {
        // Reset skor kumulatif 3 gameplay Level 4 ke 0 setiap memulai dari Gameplay 1
        ResetSkorKumulatifLevel4();

        if (gameManager == null)
        {
            gameManager = GameManager.instance != null
                ? GameManager.instance
                : FindFirstObjectByType<GameManager>();
        }

        if (gameManager != null)
        {
            if (!string.IsNullOrWhiteSpace(namaSceneGame2))
            {
                gameManager.namaSceneKuis = namaSceneGame2.Trim();
            }

            gameManager.MulaiGameManager();
        }
        else
        {
            Debug.LogWarning("[Level4Game1Manager] Komponen GameManager tidak ditemukan di scene!");
        }

        InisialisasiAudioGosok();
        PasangListenerStorageOtomatis();
        SiapkanKondisiAwalWorkspace();
    }

    private void Update()
    {
        // Jika game berakhir dari GameManager (waktu habis / kalah / menang), tutup semua popup & hentikan efek gosok
        if (IsGameSelesai())
        {
            if (AdaPopupTerbuka() || popupAktifIndex != -1)
            {
                CloseAllPopups();
            }

            StopSpongeScrub();

            if (AdaBusaSabunAktif())
            {
                ResetSemuaBusaSabun();
            }

            // Pada GameOver / waktu habis (bukan saat showcase menang sedang berlangsung), matikan efek kilau & preview
            if (coroutineShowcase == null && langkahSaatIni != LangkahKerajinan.Selesai)
            {
                MatikanSemuaEfekKilau();
                MatikanSemuaPreviewMeja();
            }

            return;
        }

        if (langkahSaatIni == LangkahKerajinan.CuciBotol && AdaBusaSabunAktif())
        {
            timerEvaluasiBusa += Time.deltaTime;
            if (timerEvaluasiBusa >= 0.1f)
            {
                timerEvaluasiBusa = 0f;
                EvaluasiBusaTerhadapNoda();
            }
        }
    }

    private void OnDisable()
    {
        StopSpongeScrub();
    }

    private void OnDestroy()
    {
        StopSpongeScrub();
    }

    // =====================================================
    // INISIALISASI WORKSPACE & STORAGE
    // =====================================================

    private void SiapkanKondisiAwalWorkspace()
    {
        if (coroutineShowcase != null)
        {
            StopCoroutine(coroutineShowcase);
            coroutineShowcase = null;
        }

        CacheLabelBotolJikaBelum();
        CacheBusaSabunJikaBelum();
        CacheSemuaEfekKilauJikaBelum();
        KembalikanTransformShowcase();
        MatikanSemuaEfekKilau();

        langkahSaatIni = LangkahKerajinan.CuciBotol;
        sedangProsesAnimasi = false;
        timerEvaluasiBusa = 0f;

        warnaCatTerpilih = "";
        temaAktif = SetHiasan.None;
        sudahDilem = false;
        setHiasanTerpilih = SetHiasan.None;
        sudahPilihSetHiasan = false;
        setHiasanTerakhir = SetHiasan.None;
        mataTerpasang = false;
        mulutTerpasang = false;
        telingaTerpasang = false;
        waktuPenaltiTerakhir = -10f;

        CloseAllPopups();
        if (AdaKonfigurasiSubMenuHiasan())
        {
            TampilkanMenuPilihSetHiasan();
        }

        if (redFlashOverlay != null)
        {
            redFlashOverlay.raycastTarget = false;
            Color c = redFlashOverlay.color;
            redFlashOverlay.color = new Color(c.r, c.g, c.b, 0f);
            redFlashOverlay.gameObject.SetActive(false);
        }

        // Kondisi awal workspace (Langkah 1: Botol kotor dengan label & noda)
        SetObjekAktif(botolBersih, true);
        ResetLabelBotol();
        SetObjekAktif(nodaContainer, true);
        SiapkanDaftarNoda();

        SetObjekAktif(garisPotong, false);
        SetObjekAktif(botolPotonganAtas, false);
        SetObjekAktif(botolPotonganBawah, false);
        SetObjekAktif(serpihanPlastik, false);

        SetObjekAktif(botolBeningTegak, false);
        MatikanSemuaBotolWarna();
        MatikanSemuaKalengMeja();

        SetObjekAktif(hiasanTerpasangMata, false);
        SetObjekAktif(hiasanTerpasangMulut, false);
        SetObjekAktif(hiasanTerpasangTelinga, false);
        SetObjekAktif(hiasanMataBeruangTerpasang, false);
        SetObjekAktif(hiasanMulutBeruangTerpasang, false);
        SetObjekAktif(hiasanTelingaBeruangTerpasang, false);

        // Pastikan seluruh 6 ikon item hiasan di Popup_Hiasan kembali aktif di awal permainan
        TampilkanSemuaItemPopupHiasan();

        SetObjekAktif(alatTulisIsi, false);

        MatikanRaycastPadaEfek(efekBusaSabun);
        MatikanRaycastPadaEfek(efekLem);
        MatikanRaycastPadaEfek(efekKilauTegak);
        MatikanRaycastPadaEfek(efekKilauMiring);
        MatikanRaycastPadaEfek(previewMejaBeruangCoklat);
        MatikanRaycastPadaEfek(previewMejaBeruangKuning);
        MatikanRaycastPadaEfek(previewMejaKelinciPink);
        MatikanRaycastPadaEfek(previewMejaKelinciPutih);

        // Sembunyikan keempat Preview_Meja di Start, Cuci, dan Potong (baru muncul saat pemain pilih cat)
        MatikanSemuaPreviewMeja();

        StopSpongeScrub();
        ResetSemuaBusaSabun();
        SetObjekAktif(efekLem, false);
        SetObjekAktif(panelAlatUtama, true);

        TampilkanBanner(bannerLangkah1);
    }

    private void SiapkanDaftarNoda()
    {
        daftarNoda.Clear();
        if (nodaContainer == null)
            return;

        Image[] semuaImageNoda = nodaContainer.GetComponentsInChildren<Image>(true);
        for (int i = 0; i < semuaImageNoda.Length; i++)
        {
            Image img = semuaImageNoda[i];
            if (img == null || img.gameObject == nodaContainer)
                continue;

            Color c = img.color;
            img.color = new Color(c.r, c.g, c.b, 1f);
            img.gameObject.SetActive(true);
            daftarNoda.Add(img);
        }

        // Fallback jika nodaContainer tidak memiliki child Image melainkan Image langsung pada dirinya
        if (daftarNoda.Count == 0)
        {
            Image imgSendiri = nodaContainer.GetComponent<Image>();
            if (imgSendiri != null)
            {
                Color c = imgSendiri.color;
                imgSendiri.color = new Color(c.r, c.g, c.b, 1f);
                daftarNoda.Add(imgSendiri);
            }
        }
    }

    private void InisialisasiAudioGosok()
    {
        if (audioSourceGosok == null && sfxGosokSabun != null)
        {
            audioSourceGosok = gameObject.AddComponent<AudioSource>();
        }

        if (audioSourceGosok != null)
        {
            audioSourceGosok.playOnAwake = false;
            audioSourceGosok.loop = true;
        }

        if (audioSourceEfek == null && sfxCringShowcase != null)
        {
            audioSourceEfek = gameObject.AddComponent<AudioSource>();
        }

        if (audioSourceEfek != null)
        {
            audioSourceEfek.playOnAwake = false;
            audioSourceEfek.loop = false;
        }
    }

    private void PutarSuaraEfek(AudioClip clip)
    {
        if (clip == null) return;

        if (audioSourceEfek == null)
        {
            audioSourceEfek = gameObject.AddComponent<AudioSource>();
            audioSourceEfek.playOnAwake = false;
            audioSourceEfek.loop = false;
        }

        audioSourceEfek.PlayOneShot(clip, volumeEfek);
    }

    private void MatikanRaycastPadaEfek(GameObject efekObj)
    {
        if (efekObj == null) return;

        Graphic[] semuaGraphic = efekObj.GetComponentsInChildren<Graphic>(true);
        for (int i = 0; i < semuaGraphic.Length; i++)
        {
            if (semuaGraphic[i] != null)
            {
                semuaGraphic[i].raycastTarget = false;
            }
        }
    }

    private void PasangListenerStorageOtomatis()
    {
        // Pasang listener otomatis hanya jika belum dihubungkan via OnClick di Inspector (mencegah double-toggle)
        PasangListenerJikaKosong(btnStorageAlat, () => TogglePopup(0));
        PasangListenerJikaKosong(btnStorageCat, () => TogglePopup(1));
        PasangListenerJikaKosong(btnStorageKuas, () => TogglePopup(2));
        PasangListenerJikaKosong(btnStorageHiasan, () => TogglePopup(3));
        PasangListenerJikaKosong(btnLanjutGame2, LanjutKeGameplay2);

        if (btnClosePopups != null)
        {
            for (int i = 0; i < btnClosePopups.Length; i++)
            {
                Button tombolClose = btnClosePopups[i];
                if (tombolClose == null) continue;

                tombolClose.onClick.RemoveListener(TutupPopupDariTombolClose);
                tombolClose.onClick.AddListener(TutupPopupDariTombolClose);
            }
        }

        if (btnPilihKelinci != null)
        {
            btnPilihKelinci.onClick.RemoveListener(PilihSubMenuKelinci);
            btnPilihKelinci.onClick.AddListener(PilihSubMenuKelinci);
        }

        if (btnPilihBeruang != null)
        {
            btnPilihBeruang.onClick.RemoveListener(PilihSubMenuBeruang);
            btnPilihBeruang.onClick.AddListener(PilihSubMenuBeruang);
        }

        if (btnKembaliSet != null)
        {
            btnKembaliSet.onClick.RemoveListener(KembaliKePilihSetHiasan);
            btnKembaliSet.onClick.AddListener(KembaliKePilihSetHiasan);
        }

        SiapkanKlikPreviewJadi();
    }

    private void SiapkanKlikPreviewJadi()
    {
        PasangKlikPreviewJadi(previewJadiKelinciPink, PilihCatDariPreviewPink);
        PasangKlikPreviewJadi(previewJadiKelinciPutih, PilihCatDariPreviewPutih);
        PasangKlikPreviewJadi(previewJadiBeruangCoklat, PilihCatDariPreviewCoklat);
        PasangKlikPreviewJadi(previewJadiBeruangKuning, PilihCatDariPreviewKuning);
    }

    private void PasangKlikPreviewJadi(GameObject previewObj, UnityEngine.Events.UnityAction aksiKlik)
    {
        if (previewObj == null || aksiKlik == null) return;

        Image imgUtama = previewObj.GetComponent<Image>();
        if (imgUtama != null)
        {
            imgUtama.raycastTarget = true;
        }
        else
        {
            Image imgChild = previewObj.GetComponentInChildren<Image>(true);
            if (imgChild != null)
            {
                imgChild.raycastTarget = true;
            }
        }

        Button btn = previewObj.GetComponent<Button>();
        if (btn == null)
        {
            btn = previewObj.AddComponent<Button>();
            if (btn.targetGraphic == null && imgUtama != null)
            {
                btn.targetGraphic = imgUtama;
            }
        }

        if (btn.onClick.GetPersistentEventCount() == 0)
        {
            btn.onClick.RemoveListener(aksiKlik);
            btn.onClick.AddListener(aksiKlik);
        }
    }

    private void PilihCatDariPreviewPink()
    {
        PilihCat("pink");
    }

    private void PilihCatDariPreviewPutih()
    {
        PilihCat("putih");
    }

    private void PilihCatDariPreviewCoklat()
    {
        PilihCat("coklat");
    }

    private void PilihCatDariPreviewKuning()
    {
        PilihCat("kuning");
    }

    private void PasangListenerJikaKosong(Button tombol, UnityEngine.Events.UnityAction aksi)
    {
        if (tombol == null || aksi == null) return;

        if (tombol.onClick.GetPersistentEventCount() == 0)
        {
            tombol.onClick.AddListener(aksi);
        }
    }

    // =====================================================
    // SISTEM STORAGE BAR & POP-UP DRAWER
    // =====================================================

    private bool AdaPopupTerbuka()
    {
        GameObject[] daftarPopup = DapatkanDaftarPopup();
        for (int i = 0; i < daftarPopup.Length; i++)
        {
            if (daftarPopup[i] != null && daftarPopup[i].activeSelf)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 0 = Popup_Alat, 1 = Popup_Cat, 2 = Popup_Kuas, 3 = Popup_Hiasan
    /// </summary>
    public void TogglePopup(int index)
    {
        if (!BisaAksiPemain())
            return;

        // Wajib tekan tombol X dulu sebelum membuka pop-up lain (tombol menu tetap interactable agar warna cerah)
        if (AdaPopupTerbuka())
            return;

        GameObject[] daftarPopup = DapatkanDaftarPopup();
        if (index < 0 || index >= daftarPopup.Length)
            return;

        ResetIdleKarakter();

        if (daftarPopup[index] != null)
        {
            daftarPopup[index].SetActive(true);
            popupAktifIndex = index;

            if (index == 3 && AdaKonfigurasiSubMenuHiasan())
            {
                SetHiasan temaTerkunci = DapatkanTemaTerkunciSaatIni();
                if (sudahPilihSetHiasan &&
                    setHiasanTerakhir != SetHiasan.None &&
                    (temaTerkunci == SetHiasan.None || setHiasanTerakhir == temaTerkunci))
                {
                    TampilkanPanelSetHiasan(setHiasanTerakhir);
                }
                else
                {
                    TampilkanMenuPilihSetHiasan();
                }
            }
        }
    }

    private bool AdaKonfigurasiSubMenuHiasan()
    {
        return btnPilihKelinci != null || btnPilihBeruang != null || btnKembaliSet != null ||
               setKelinci != null || setBeruang != null;
    }

    public void PilihSubMenuKelinci()
    {
        PilihSubMenuSetHiasan(SetHiasan.Kelinci);
    }

    public void PilihSubMenuBeruang()
    {
        PilihSubMenuSetHiasan(SetHiasan.Beruang);
    }

    public void KembaliKePilihSetHiasan()
    {
        AudioManager.Instance?.PutarSuaraKlik();
        TampilkanMenuPilihSetHiasan();
    }

    private SetHiasan DapatkanTemaTerkunciSaatIni()
    {
        if (temaAktif != SetHiasan.None)
            return temaAktif;

        return PetakanWarnaKeTema(warnaCatTerpilih);
    }

    private void PilihSubMenuSetHiasan(SetHiasan setDipilih)
    {
        if (!BisaAksiPemain() || setDipilih == SetHiasan.None) return;

        // Sentuhan pada kartu tema yang terkunci diabaikan tanpa memicu penalti
        SetHiasan temaTerkunci = DapatkanTemaTerkunciSaatIni();
        if (temaTerkunci != SetHiasan.None && setDipilih != temaTerkunci)
            return;

        AudioManager.Instance?.PutarSuaraKlik();
        ResetIdleKarakter();

        sudahPilihSetHiasan = true;
        setHiasanTerakhir = setDipilih;
        TampilkanPanelSetHiasan(setDipilih);
    }

    private void TampilkanMenuPilihSetHiasan()
    {
        SetTombolAktif(btnPilihKelinci, true);
        SetTombolAktif(btnPilihBeruang, true);
        PerbaruiVisualTombolSetHiasan();

        SetTombolAktif(btnKembaliSet, false);

        SetObjekAktif(setKelinci, false);
        SetObjekAktif(setBeruang, false);
    }

    private void PerbaruiVisualTombolSetHiasan()
    {
        SetHiasan temaTerkunci = DapatkanTemaTerkunciSaatIni();
        bool kunciAktif = temaTerkunci != SetHiasan.None;

        AturStatusKartuTema(btnPilihKelinci, !kunciAktif || temaTerkunci == SetHiasan.Kelinci);
        AturStatusKartuTema(btnPilihBeruang, !kunciAktif || temaTerkunci == SetHiasan.Beruang);
    }

    private void AturStatusKartuTema(Button tombol, bool aktifTerbuka)
    {
        if (tombol == null) return;

        // Jaga targetGraphic & disabledColor tetap putih agar tidak dobel gelap dengan CanvasGroup.alpha
        Graphic target = tombol.targetGraphic != null ? tombol.targetGraphic : tombol.GetComponent<Image>();
        if (target != null)
        {
            target.color = Color.white;
        }

        ColorBlock cb = tombol.colors;
        cb.disabledColor = Color.white;
        tombol.colors = cb;

        tombol.interactable = aktifTerbuka;

        CanvasGroup cg = tombol.GetComponent<CanvasGroup>();
        if (cg == null)
        {
            cg = tombol.gameObject.AddComponent<CanvasGroup>();
        }

        cg.alpha = aktifTerbuka ? 1f : alphaKartuTemaTerkunci;
        cg.blocksRaycasts = aktifTerbuka;
    }

    private void TampilkanPanelSetHiasan(SetHiasan setAktif)
    {
        SetTombolAktif(btnPilihKelinci, false);
        SetTombolAktif(btnPilihBeruang, false);
        SetTombolAktif(btnKembaliSet, true);

        SetObjekAktif(setKelinci, setAktif == SetHiasan.Kelinci);
        SetObjekAktif(setBeruang, setAktif == SetHiasan.Beruang);
    }

    private void SetTombolAktif(Button tombol, bool aktif)
    {
        if (tombol != null)
        {
            tombol.gameObject.SetActive(aktif);
        }
    }

    public void TutupPopupDariTombolClose()
    {
        AudioManager.Instance?.PutarSuaraKlik();
        CloseAllPopups();
    }

    public void CloseAllPopups()
    {
        GameObject[] daftarPopup = DapatkanDaftarPopup();
        for (int i = 0; i < daftarPopup.Length; i++)
        {
            SetObjekAktif(daftarPopup[i], false);
        }

        popupAktifIndex = -1;
    }

    private GameObject[] DapatkanDaftarPopup()
    {
        return new GameObject[] { popupAlat, popupCat, popupKuas, popupHiasan };
    }

    // =====================================================
    // SISTEM DRAG & DROP WORKSPACE
    // =====================================================

    public bool BisaMulaiDrag()
    {
        return BisaAksiPemain();
    }

    public void MulaiDragItem()
    {
        if (gameManager != null && !gameManager.gameSelesai)
        {
            gameManager.MulaiSentuhSampah();
        }
    }

    public void SelesaiDragItem()
    {
        if (gameManager != null && !gameManager.gameSelesai)
        {
            gameManager.SelesaiSentuhSampah();
        }
    }

    public bool IsOverWorkspace(Vector2 screenPosition, Camera cam = null)
    {
        if (Screen.width <= 0 || Screen.height <= 0)
            return false;

        float normX = screenPosition.x / Screen.width;
        float normY = screenPosition.y / Screen.height;

        bool diAreaMeja = normX >= 0.15f && normX <= 0.80f && normY >= 0.08f && normY <= 0.85f;
        Debug.Log($"[Level4Game1Manager] IsOverWorkspace | norm=({normX:F2}, {normY:F2}) | hasil={diAreaMeja}");
        return diAreaMeja;
    }

    private Camera DapatkanKameraUI(RectTransform targetRect, Camera eventCamera)
    {
        if (targetRect == null) return eventCamera;

        Canvas canvas = targetRect.GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            Canvas root = canvas.rootCanvas;
            if (root.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                return null;
            }

            if (eventCamera != null)
            {
                return eventCamera;
            }

            return root.worldCamera != null ? root.worldCamera : Camera.main;
        }

        return eventCamera;
    }

    private bool CekTitikDalamRect(RectTransform targetRect, Vector2 screenPosition, Camera eventCamera)
    {
        if (targetRect == null) return false;

        Camera cam = DapatkanKameraUI(targetRect, eventCamera);
        return RectTransformUtility.RectangleContainsScreenPoint(targetRect, screenPosition, cam);
    }

    private bool CekDekatDenganRect(RectTransform targetRect, Vector2 screenPosition, Camera eventCamera, float radiusPixel)
    {
        if (targetRect == null) return false;

        if (CekTitikDalamRect(targetRect, screenPosition, eventCamera))
            return true;

        if (radiusPixel <= 0f)
            return false;

        Camera cam = DapatkanKameraUI(targetRect, eventCamera);
        Vector3 worldCenter = targetRect.TransformPoint(targetRect.rect.center);
        Vector2 screenCenter = RectTransformUtility.WorldToScreenPoint(cam, worldCenter);

        Canvas canvas = targetRect.GetComponentInParent<Canvas>();
        float scale = (canvas != null && canvas.rootCanvas.scaleFactor > 0f) ? canvas.rootCanvas.scaleFactor : 1f;

        return Vector2.Distance(screenPosition, screenCenter) <= (radiusPixel * scale);
    }

    private bool CekDekatDenganBoundsRect(RectTransform targetRect, Vector2 screenPosition, Camera eventCamera, float radiusPixel)
    {
        if (targetRect == null) return false;

        Camera cam = DapatkanKameraUI(targetRect, eventCamera);
        if (RectTransformUtility.RectangleContainsScreenPoint(targetRect, screenPosition, cam))
            return true;

        if (radiusPixel <= 0f)
            return false;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(targetRect, screenPosition, cam, out Vector2 ptLocal))
        {
            Rect r = targetRect.rect;
            Vector2 closestLocal = new Vector2(
                Mathf.Clamp(ptLocal.x, r.xMin, r.xMax),
                Mathf.Clamp(ptLocal.y, r.yMin, r.yMax));

            Vector3 closestWorld = targetRect.TransformPoint(new Vector3(closestLocal.x, closestLocal.y, 0f));
            Vector2 closestScreen = RectTransformUtility.WorldToScreenPoint(cam, closestWorld);

            Canvas canvas = targetRect.GetComponentInParent<Canvas>();
            float scale = (canvas != null && canvas.rootCanvas.scaleFactor > 0f) ? canvas.rootCanvas.scaleFactor : 1f;

            return Vector2.Distance(screenPosition, closestScreen) <= (radiusPixel * scale);
        }

        return CekDekatDenganRect(targetRect, screenPosition, eventCamera, radiusPixel);
    }

    // =====================================================
    // MEKANIK GOSOK NODA & LABEL (LANGKAH 1 - SPONS)
    // =====================================================

    public void HandleSpongeScrub(Vector2 screenPos, Camera cam)
    {
        if (IsGameSelesai() || sedangProsesAnimasi || Time.timeScale <= 0f || langkahSaatIni != LangkahKerajinan.CuciBotol)
        {
            StopSpongeScrub();
            return;
        }

        bool menyentuhAreaBotol = false;

        if (botolBersih != null && botolBersih.activeInHierarchy)
        {
            RectTransform rtBotol = botolBersih.GetComponent<RectTransform>();
            if (CekTitikDalamRect(rtBotol, screenPos, cam))
            {
                menyentuhAreaBotol = true;
            }
        }

        if (!menyentuhAreaBotol && labelBotol != null && labelBotol.activeInHierarchy &&
            CekDekatDenganBoundsRect(labelRect, screenPos, cam, radiusGosokTambahan))
        {
            menyentuhAreaBotol = true;
        }

        if (!menyentuhAreaBotol && nodaContainer != null && nodaContainer.activeInHierarchy)
        {
            RectTransform rtNodaContainer = nodaContainer.GetComponent<RectTransform>();
            if (CekTitikDalamRect(rtNodaContainer, screenPos, cam))
            {
                menyentuhAreaBotol = true;
            }
        }

        // Cek juga jika pointer langsung dekat dengan salah satu noda aktif
        if (!menyentuhAreaBotol)
        {
            for (int i = 0; i < daftarNoda.Count; i++)
            {
                Image noda = daftarNoda[i];
                if (noda != null && noda.gameObject.activeInHierarchy &&
                    CekDekatDenganRect(noda.rectTransform, screenPos, cam, radiusGosokTambahan))
                {
                    menyentuhAreaBotol = true;
                    break;
                }
            }
        }

        if (!menyentuhAreaBotol)
        {
            StopSpongeScrub();
            return;
        }

        // 1. Pastikan induk efekBusaSabun aktif di posisi aslinya & munculkan child bubble di area gosokan spons
        if (efekBusaSabun != null)
        {
            SetObjekAktif(efekBusaSabun, true);
            MunculkanBusaDiSekitarSpons(screenPos, cam);
        }

        // 2. Putar audio gosok secara loop jika sudah diisi dan belum berbunyi
        if (sfxGosokSabun != null)
        {
            if (audioSourceGosok == null)
            {
                InisialisasiAudioGosok();
            }

            if (audioSourceGosok != null)
            {
                if (audioSourceGosok.clip != sfxGosokSabun)
                {
                    audioSourceGosok.clip = sfxGosokSabun;
                }

                audioSourceGosok.loop = true;
                audioSourceGosok.volume = volumeGosok;

                if (!audioSourceGosok.isPlaying)
                {
                    audioSourceGosok.Play();
                }
            }
        }

        // 3. Kurangi alpha setiap noda yang tergosok; matikan jika alpha <= 0.05f
        int sisaNodaAktif = 0;
        for (int i = 0; i < daftarNoda.Count; i++)
        {
            Image noda = daftarNoda[i];
            if (noda == null || !noda.gameObject.activeSelf)
                continue;

            if (CekDekatDenganRect(noda.rectTransform, screenPos, cam, radiusGosokTambahan))
            {
                Color c = noda.color;
                c.a = Mathf.Max(0f, c.a - (Time.deltaTime * kecepatanGosokNoda));

                if (c.a <= 0.05f)
                {
                    c.a = 0f;
                    noda.color = c;
                    noda.gameObject.SetActive(false);
                    continue;
                }

                noda.color = c;
            }

            if (noda.gameObject.activeSelf)
            {
                sisaNodaAktif++;
            }
        }

        // 4. Label botol ikut memudar bertahap saat area label digosok spons; matikan saat alpha <= 0.15f
        bool labelMasihAktif = ProsesGosokLabelBotol(screenPos, cam);

        // 5. Jika SEMUA noda dan label sudah bersih -> selesaikan Langkah 1 dan lanjut ke Langkah 2
        if (sisaNodaAktif == 0 && !labelMasihAktif)
        {
            SelesaikanCuciBotolDariGosok();
        }
        else
        {
            EvaluasiBusaTerhadapNoda();
        }
    }

    public void StopSpongeScrub()
    {
        sudahAdaPosisiGosokLabel = false;

        if (audioSourceGosok != null && audioSourceGosok.isPlaying)
        {
            audioSourceGosok.Stop();
        }
    }

    private void CacheLabelBotolJikaBelum()
    {
        if (labelSudahDicache) return;
        labelSudahDicache = true;
        labelImages = null;
        warnaAsliLabelImages = null;
        labelRect = null;

        if (labelBotol == null) return;

        labelRect = labelBotol.GetComponent<RectTransform>();
        labelImages = labelBotol.GetComponentsInChildren<Image>(true);
        warnaAsliLabelImages = new Color[labelImages.Length];
        for (int i = 0; i < labelImages.Length; i++)
        {
            if (labelImages[i] != null)
            {
                Color c = labelImages[i].color;
                // Pastikan warna asli label tersimpan penuh (alpha = 1f) untuk reset
                warnaAsliLabelImages[i] = new Color(c.r, c.g, c.b, c.a > 0.05f ? c.a : 1f);
            }
            else
            {
                warnaAsliLabelImages[i] = Color.white;
            }
        }
    }

    private void ResetLabelBotol()
    {
        CacheLabelBotolJikaBelum();
        waktuGosokLabelTerakhir = 0f;
        posisiGosokLabelTerakhir = Vector2.zero;
        sudahAdaPosisiGosokLabel = false;

        if (labelBotol == null) return;

        labelBotol.SetActive(true);
        if (labelImages != null && warnaAsliLabelImages != null)
        {
            int count = Mathf.Min(labelImages.Length, warnaAsliLabelImages.Length);
            for (int i = 0; i < count; i++)
            {
                if (labelImages[i] != null)
                {
                    Color c = warnaAsliLabelImages[i];
                    c.a = 1f;
                    labelImages[i].color = c;
                }
            }
        }
    }

    private bool ProsesGosokLabelBotol(Vector2 screenPos, Camera cam)
    {
        if (labelBotol == null || !labelBotol.activeSelf)
            return false;

        if (!CekDekatDenganBoundsRect(labelRect, screenPos, cam, radiusGosokTambahan))
            return true;

        bool lewatJeda = (Time.unscaledTime - waktuGosokLabelTerakhir) >= Mathf.Max(0f, jedaGosokLabel);
        bool cukupBergerak = !sudahAdaPosisiGosokLabel ||
            Vector2.Distance(screenPos, posisiGosokLabelTerakhir) >= Mathf.Max(0f, jarakMinGosokLabel);

        if (!lewatJeda || !cukupBergerak)
            return true;

        waktuGosokLabelTerakhir = Time.unscaledTime;
        posisiGosokLabelTerakhir = screenPos;
        sudahAdaPosisiGosokLabel = true;

        if (labelImages == null || labelImages.Length == 0)
        {
            labelBotol.SetActive(false);
            return false;
        }

        float maxAlpha = 0f;
        float pengurangan = Mathf.Max(0.01f, penguranganAlphaLabel);

        for (int i = 0; i < labelImages.Length; i++)
        {
            Image img = labelImages[i];
            if (img == null) continue;

            Color c = img.color;
            c.a = Mathf.Max(0f, c.a - pengurangan);
            img.color = c;
            if (c.a > maxAlpha)
            {
                maxAlpha = c.a;
            }
        }

        if (maxAlpha <= batasHilangLabel)
        {
            for (int i = 0; i < labelImages.Length; i++)
            {
                if (labelImages[i] != null)
                {
                    Color c = labelImages[i].color;
                    c.a = 0f;
                    labelImages[i].color = c;
                }
            }
            labelBotol.SetActive(false);
            return false;
        }

        return labelBotol.activeSelf;
    }

    private float HitungAlphaEfektifLabel()
    {
        if (labelBotol == null || !labelBotol.activeInHierarchy)
            return 0f;

        float maxAlpha = 1f;
        if (labelImages != null && labelImages.Length > 0)
        {
            maxAlpha = 0f;
            for (int i = 0; i < labelImages.Length; i++)
            {
                if (labelImages[i] != null)
                {
                    float a = HitungAlphaEfektif(labelImages[i], labelBotol.transform.parent);
                    if (a > maxAlpha)
                    {
                        maxAlpha = a;
                    }
                }
            }
        }

        return maxAlpha;
    }

    private bool ApakahLabelMasihAktif()
    {
        return labelBotol != null && labelBotol.activeInHierarchy && HitungAlphaEfektifLabel() > 0.20f;
    }

    private void CacheBusaSabunJikaBelum()
    {
        if (busaSabunSudahDicache) return;
        busaSabunSudahDicache = true;
        daftarBusaSabun.Clear();
        parentBusaImage = null;
        parentBusaRect = null;
        warnaAsliParentBusa = Color.white;
        parentBusaSedangFadeOut = false;

        if (efekBusaSabun == null) return;

        MatikanRaycastPadaEfek(efekBusaSabun);

        parentBusaImage = efekBusaSabun.GetComponent<Image>();
        parentBusaRect = efekBusaSabun.GetComponent<RectTransform>();
        if (parentBusaImage != null)
        {
            warnaAsliParentBusa = parentBusaImage.color;
        }

        Transform parentBusa = efekBusaSabun.transform;
        int childCount = parentBusa.childCount;
        for (int i = 0; i < childCount; i++)
        {
            Transform child = parentBusa.GetChild(i);
            if (child == null) continue;

            Image[] imgs = child.GetComponentsInChildren<Image>(true);
            Color[] warnaAsli = new Color[imgs.Length];
            for (int j = 0; j < imgs.Length; j++)
            {
                warnaAsli[j] = imgs[j] != null ? imgs[j].color : Color.white;
            }

            daftarBusaSabun.Add(new DataBusaSabun
            {
                obj = child.gameObject,
                rect = child.GetComponent<RectTransform>(),
                transform = child,
                skalaAsli = child.localScale,
                images = imgs,
                warnaAsliImages = warnaAsli,
                coroutineAktif = null,
                sedangFadeOut = false
            });
        }
    }

    private void HentikanSemuaCoroutineBusa()
    {
        for (int i = 0; i < daftarBusaSabun.Count; i++)
        {
            DataBusaSabun item = daftarBusaSabun[i];
            if (item == null) continue;

            if (item.coroutineAktif != null)
            {
                StopCoroutine(item.coroutineAktif);
                item.coroutineAktif = null;
            }
            item.sedangFadeOut = false;
        }

        if (coroutineParentBusa != null)
        {
            StopCoroutine(coroutineParentBusa);
            coroutineParentBusa = null;
        }
        parentBusaSedangFadeOut = false;

        if (coroutineHilangBusa != null)
        {
            StopCoroutine(coroutineHilangBusa);
            coroutineHilangBusa = null;
        }
    }

    private bool AdaBusaSabunAktif()
    {
        if (parentBusaImage != null && parentBusaImage.enabled)
            return true;

        for (int i = 0; i < daftarBusaSabun.Count; i++)
        {
            if (daftarBusaSabun[i] != null && daftarBusaSabun[i].obj != null && daftarBusaSabun[i].obj.activeSelf)
                return true;
        }
        return false;
    }

    private void PulihkanVisualBusa(DataBusaSabun item)
    {
        if (item == null) return;

        if (item.transform != null)
        {
            item.transform.localScale = item.skalaAsli;
        }

        if (item.images != null && item.warnaAsliImages != null)
        {
            int count = Mathf.Min(item.images.Length, item.warnaAsliImages.Length);
            for (int j = 0; j < count; j++)
            {
                if (item.images[j] != null)
                {
                    item.images[j].color = item.warnaAsliImages[j];
                }
            }
        }
    }

    private void ResetSemuaBusaSabun()
    {
        HentikanSemuaCoroutineBusa();
        CacheBusaSabunJikaBelum();

        if (efekBusaSabun == null) return;

        MatikanRaycastPadaEfek(efekBusaSabun);
        // Jangan matikan GameObject induk efekBusaSabun agar child tetap rapi; tampil/sembunyi induk pakai enabled & alpha
        efekBusaSabun.SetActive(true);

        if (parentBusaImage != null)
        {
            parentBusaImage.color = warnaAsliParentBusa;
            parentBusaImage.enabled = false;
        }
        parentBusaSedangFadeOut = false;

        for (int i = 0; i < daftarBusaSabun.Count; i++)
        {
            DataBusaSabun item = daftarBusaSabun[i];
            if (item == null) continue;

            item.sedangFadeOut = false;
            PulihkanVisualBusa(item);
            if (item.obj != null)
            {
                item.obj.SetActive(false);
            }
        }
    }

    private Camera DapatkanKameraScreenSpace(Transform target, Camera eventCamera)
    {
        if (target == null) return null;

        Canvas canvas = target.GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            Canvas rootCanvas = canvas.rootCanvas;
            if (rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
                return null;

            return rootCanvas.worldCamera != null
                ? rootCanvas.worldCamera
                : (eventCamera != null ? eventCamera : Camera.main);
        }

        return eventCamera;
    }

    private Vector2 DapatkanPosisiScreenBusa(RectTransform rect, Transform tr, Camera cam)
    {
        Vector3 worldPos = rect != null
            ? rect.TransformPoint(rect.rect.center)
            : (tr != null ? tr.position : Vector3.zero);
        return RectTransformUtility.WorldToScreenPoint(cam, worldPos);
    }

    private Transform DapatkanRuangReferensiBusa()
    {
        if (workspaceDropArea != null)
            return workspaceDropArea;

        if (efekBusaSabun != null)
        {
            Canvas canvas = efekBusaSabun.GetComponentInParent<Canvas>();
            if (canvas != null && canvas.rootCanvas != null)
                return canvas.rootCanvas.transform;

            if (efekBusaSabun.transform.parent != null)
                return efekBusaSabun.transform.parent;

            return efekBusaSabun.transform;
        }

        return null;
    }

    private Vector2 DapatkanPosisiLokalReferensi(RectTransform rect, Transform tr, Transform refSpace)
    {
        Vector3 worldPos = rect != null
            ? rect.TransformPoint(rect.rect.center)
            : (tr != null ? tr.position : Vector3.zero);

        if (refSpace != null)
        {
            Vector3 localPos = refSpace.InverseTransformPoint(worldPos);
            return new Vector2(localPos.x, localPos.y);
        }

        return new Vector2(worldPos.x, worldPos.y);
    }

    private float JarakTitikLokalKeBoundsRect(Vector2 titikLokalRef, RectTransform targetRect, Transform refSpace)
    {
        if (targetRect == null) return float.MaxValue;

        Vector3 worldTitik = refSpace != null
            ? refSpace.TransformPoint(new Vector3(titikLokalRef.x, titikLokalRef.y, 0f))
            : new Vector3(titikLokalRef.x, titikLokalRef.y, 0f);

        // Konversi ke ruang lokal targetRect agar rotasi (botol miring) & panjang label terhitung akurat
        Vector3 ptInTarget = targetRect.InverseTransformPoint(worldTitik);
        Rect r = targetRect.rect;
        Vector3 closestInTarget = new Vector3(
            Mathf.Clamp(ptInTarget.x, r.xMin, r.xMax),
            Mathf.Clamp(ptInTarget.y, r.yMin, r.yMax),
            0f);

        Vector3 closestWorld = targetRect.TransformPoint(closestInTarget);
        if (refSpace != null)
        {
            Vector3 closestRef = refSpace.InverseTransformPoint(closestWorld);
            return Vector2.Distance(titikLokalRef, new Vector2(closestRef.x, closestRef.y));
        }

        return Vector2.Distance(titikLokalRef, new Vector2(closestWorld.x, closestWorld.y));
    }

    private float HitungAlphaEfektif(Graphic graphic, Transform batasParent)
    {
        if (graphic == null) return 0f;

        float alpha = graphic.color.a;
        Transform cur = graphic.transform;
        while (cur != null && cur != batasParent)
        {
            CanvasGroup cg = cur.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                alpha *= cg.alpha;
            }
            cur = cur.parent;
        }

        return alpha;
    }

    private bool ApakahNodaMasihAktif(Image noda)
    {
        Transform batas = nodaContainer != null ? nodaContainer.transform.parent : null;
        return noda != null && noda.gameObject.activeInHierarchy && HitungAlphaEfektif(noda, batas) > 0.20f;
    }

    private bool AdaNodaAktifDiSekitar(Vector2 posisiBusaLokal, float radius, Transform refSpace)
    {
        float batasJarak = Mathf.Max(0f, radius);

        // 1. Cek seluruh noda aktif di dalam nodaContainer
        if (nodaContainer != null && daftarNoda.Count > 0)
        {
            for (int i = 0; i < daftarNoda.Count; i++)
            {
                Image noda = daftarNoda[i];
                if (!ApakahNodaMasihAktif(noda))
                    continue;

                Vector2 posisiNodaLokal = DapatkanPosisiLokalReferensi(noda.rectTransform, noda.transform, refSpace);
                if (Vector2.Distance(posisiBusaLokal, posisiNodaLokal) <= batasJarak)
                    return true;
            }
        }

        // 2. Cek area/bounds RectTransform Label botol yang memanjang (jarak ke titik terdekat pada rect label)
        if (ApakahLabelMasihAktif())
        {
            float jarakLabel = labelRect != null
                ? JarakTitikLokalKeBoundsRect(posisiBusaLokal, labelRect, refSpace)
                : Vector2.Distance(posisiBusaLokal, DapatkanPosisiLokalReferensi(null, labelBotol.transform, refSpace));

            if (jarakLabel <= batasJarak)
                return true;
        }

        return false;
    }

    private void MunculkanBusaDiSekitarSpons(Vector2 screenPos, Camera eventCamera)
    {
        if (efekBusaSabun == null) return;
        if (parentBusaImage == null && daftarBusaSabun.Count == 0) return;

        Camera camBusa = DapatkanKameraScreenSpace(efekBusaSabun.transform, eventCamera);
        Transform refSpace = DapatkanRuangReferensiBusa();
        float radiusMuncul = Mathf.Max(0f, radiusMunculBusa);
        float radiusNoda = Mathf.Max(0f, radiusCekNodaBusa);
        bool pakaiCekNoda = (nodaContainer != null && daftarNoda.Count > 0) || labelBotol != null;

        // Cek Image pada GameObject induk efekBusaSabun (fade-in alpha tanpa mengubah localScale induk)
        if (parentBusaImage != null && !parentBusaImage.enabled)
        {
            Vector2 parentScreenPos = DapatkanPosisiScreenBusa(parentBusaRect, efekBusaSabun.transform, camBusa);
            Vector2 parentLokalPos = DapatkanPosisiLokalReferensi(parentBusaRect, efekBusaSabun.transform, refSpace);

            if (Vector2.Distance(screenPos, parentScreenPos) <= radiusMuncul &&
                (!pakaiCekNoda || AdaNodaAktifDiSekitar(parentLokalPos, radiusNoda, refSpace)))
            {
                if (coroutineParentBusa != null)
                {
                    StopCoroutine(coroutineParentBusa);
                    coroutineParentBusa = null;
                }

                parentBusaSedangFadeOut = false;
                Color cMulai = warnaAsliParentBusa;
                cMulai.a = 0f;
                parentBusaImage.color = cMulai;
                parentBusaImage.enabled = true;
                coroutineParentBusa = StartCoroutine(CoroutineFadeInParentBusa());
            }
        }

        // Cek semua direct child bubble (1..19+) di dalam efekBusaSabun
        for (int i = 0; i < daftarBusaSabun.Count; i++)
        {
            DataBusaSabun item = daftarBusaSabun[i];
            if (item == null || item.obj == null || item.obj.activeSelf)
                continue;

            Vector2 childScreenPos = DapatkanPosisiScreenBusa(item.rect, item.transform, camBusa);
            Vector2 childLokalPos = DapatkanPosisiLokalReferensi(item.rect, item.transform, refSpace);

            if (Vector2.Distance(screenPos, childScreenPos) <= radiusMuncul &&
                (!pakaiCekNoda || AdaNodaAktifDiSekitar(childLokalPos, radiusNoda, refSpace)))
            {
                if (item.coroutineAktif != null)
                {
                    StopCoroutine(item.coroutineAktif);
                    item.coroutineAktif = null;
                }

                item.sedangFadeOut = false;
                PulihkanVisualBusa(item);
                item.obj.SetActive(true);
                item.coroutineAktif = StartCoroutine(CoroutinePopInBusa(item));
            }
        }
    }

    private void EvaluasiBusaTerhadapNoda()
    {
        if (efekBusaSabun == null)
            return;

        bool adaTargetCuci = (nodaContainer != null && daftarNoda.Count > 0) || labelBotol != null;
        if (!adaTargetCuci)
            return;

        Transform refSpace = DapatkanRuangReferensiBusa();
        float radiusNoda = Mathf.Max(0f, radiusCekNodaBusa);

        // Cek Image induk jika sedang tampil & belum fade-out (tetap jalan meski fade-in masih berlangsung)
        if (parentBusaImage != null && parentBusaImage.enabled && !parentBusaSedangFadeOut)
        {
            Vector2 parentLokalPos = DapatkanPosisiLokalReferensi(parentBusaRect, efekBusaSabun.transform, refSpace);
            if (!AdaNodaAktifDiSekitar(parentLokalPos, radiusNoda, refSpace))
            {
                if (coroutineParentBusa != null)
                {
                    StopCoroutine(coroutineParentBusa);
                    coroutineParentBusa = null;
                }

                parentBusaSedangFadeOut = true;
                coroutineParentBusa = StartCoroutine(CoroutineFadeOutParentBusaLokal());
            }
        }

        // Cek seluruh child yang sedang tampil & belum fade-out (tetap jalan meski pop-in masih berlangsung)
        for (int i = 0; i < daftarBusaSabun.Count; i++)
        {
            DataBusaSabun item = daftarBusaSabun[i];
            if (item == null || item.obj == null || !item.obj.activeSelf || item.sedangFadeOut)
                continue;

            Vector2 childLokalPos = DapatkanPosisiLokalReferensi(item.rect, item.transform, refSpace);
            if (!AdaNodaAktifDiSekitar(childLokalPos, radiusNoda, refSpace))
            {
                if (item.coroutineAktif != null)
                {
                    StopCoroutine(item.coroutineAktif);
                    item.coroutineAktif = null;
                }

                item.sedangFadeOut = true;
                item.coroutineAktif = StartCoroutine(CoroutineFadeOutChildBusaLokal(item));
            }
        }
    }

    private IEnumerator CoroutineFadeInParentBusa()
    {
        if (parentBusaImage == null)
        {
            coroutineParentBusa = null;
            yield break;
        }

        const float durasiFadeIn = 0.18f;
        float elapsed = 0f;

        while (elapsed < durasiFadeIn)
        {
            if (parentBusaImage == null || !parentBusaImage.enabled)
            {
                coroutineParentBusa = null;
                yield break;
            }

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / durasiFadeIn);
            Color c = warnaAsliParentBusa;
            c.a = Mathf.Lerp(0f, warnaAsliParentBusa.a, t);
            parentBusaImage.color = c;
            yield return null;
        }

        if (parentBusaImage != null)
        {
            parentBusaImage.color = warnaAsliParentBusa;
        }

        coroutineParentBusa = null;
    }

    private IEnumerator CoroutineFadeOutParentBusaLokal()
    {
        if (parentBusaImage == null)
        {
            parentBusaSedangFadeOut = false;
            coroutineParentBusa = null;
            yield break;
        }

        float jeda = Mathf.Max(0f, jedaHilangBusaLokal);
        if (jeda > 0f)
        {
            float alphaAwalJeda = parentBusaImage.color.a;
            float elapsedJeda = 0f;
            while (elapsedJeda < jeda)
            {
                if (parentBusaImage == null || !parentBusaImage.enabled)
                {
                    parentBusaSedangFadeOut = false;
                    coroutineParentBusa = null;
                    yield break;
                }

                elapsedJeda += Time.deltaTime;
                if (alphaAwalJeda < warnaAsliParentBusa.a)
                {
                    float tj = Mathf.Clamp01(elapsedJeda / Mathf.Min(jeda, 0.18f));
                    Color cj = warnaAsliParentBusa;
                    cj.a = Mathf.Lerp(alphaAwalJeda, warnaAsliParentBusa.a, tj);
                    parentBusaImage.color = cj;
                }
                yield return null;
            }
        }

        float durasi = Mathf.Max(0.05f, durasiHilangBusa);
        float alphaMulaiFade = parentBusaImage != null ? parentBusaImage.color.a : warnaAsliParentBusa.a;
        float elapsed = 0f;

        while (elapsed < durasi)
        {
            if (parentBusaImage == null || !parentBusaImage.enabled)
            {
                parentBusaSedangFadeOut = false;
                coroutineParentBusa = null;
                yield break;
            }

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / durasi);
            Color c = warnaAsliParentBusa;
            c.a = Mathf.Lerp(alphaMulaiFade, 0f, t);
            parentBusaImage.color = c;
            yield return null;
        }

        if (parentBusaImage != null)
        {
            parentBusaImage.enabled = false;
            parentBusaImage.color = warnaAsliParentBusa;
        }

        parentBusaSedangFadeOut = false;
        coroutineParentBusa = null;
    }

    private IEnumerator CoroutinePopInBusa(DataBusaSabun item)
    {
        if (item == null || item.transform == null) yield break;

        const float durasiNaik = 0.11f;
        const float durasiTurun = 0.07f;
        Vector3 skalaMulai = item.skalaAsli * 0.25f;
        Vector3 skalaPuncak = item.skalaAsli * 1.12f;

        item.transform.localScale = skalaMulai;

        float elapsed = 0f;
        while (elapsed < durasiNaik)
        {
            if (item.obj == null || !item.obj.activeSelf)
            {
                item.coroutineAktif = null;
                yield break;
            }

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / durasiNaik);
            float eased = 1f - (1f - t) * (1f - t);
            item.transform.localScale = Vector3.Lerp(skalaMulai, skalaPuncak, eased);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < durasiTurun)
        {
            if (item.obj == null || !item.obj.activeSelf)
            {
                item.coroutineAktif = null;
                yield break;
            }

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / durasiTurun);
            item.transform.localScale = Vector3.Lerp(skalaPuncak, item.skalaAsli, t);
            yield return null;
        }

        if (item.transform != null)
        {
            item.transform.localScale = item.skalaAsli;
        }

        item.coroutineAktif = null;
    }

    private IEnumerator CoroutineFadeOutChildBusaLokal(DataBusaSabun item)
    {
        if (item == null || item.obj == null)
        {
            if (item != null)
            {
                item.sedangFadeOut = false;
                item.coroutineAktif = null;
            }
            yield break;
        }

        float jeda = Mathf.Max(0f, jedaHilangBusaLokal);
        if (jeda > 0f)
        {
            Vector3 skalaAwalJeda = item.transform != null ? item.transform.localScale : item.skalaAsli;
            float elapsedJeda = 0f;
            while (elapsedJeda < jeda)
            {
                if (item.obj == null || !item.obj.activeSelf)
                {
                    item.sedangFadeOut = false;
                    item.coroutineAktif = null;
                    yield break;
                }

                elapsedJeda += Time.deltaTime;
                if (item.transform != null && skalaAwalJeda != item.skalaAsli)
                {
                    float tj = Mathf.Clamp01(elapsedJeda / Mathf.Min(jeda, 0.18f));
                    item.transform.localScale = Vector3.Lerp(skalaAwalJeda, item.skalaAsli, tj);
                }
                yield return null;
            }

            if (item.transform != null)
            {
                item.transform.localScale = item.skalaAsli;
            }
        }

        float durasi = Mathf.Max(0.05f, durasiHilangBusa);
        float[] alphaMulai = null;
        if (item.images != null)
        {
            alphaMulai = new float[item.images.Length];
            for (int j = 0; j < item.images.Length; j++)
            {
                alphaMulai[j] = item.images[j] != null ? item.images[j].color.a : 0f;
            }
        }

        float elapsed = 0f;
        while (elapsed < durasi)
        {
            if (item.obj == null || !item.obj.activeSelf)
            {
                item.sedangFadeOut = false;
                item.coroutineAktif = null;
                yield break;
            }

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / durasi);

            if (item.images != null && item.warnaAsliImages != null && alphaMulai != null)
            {
                int count = Mathf.Min(item.images.Length, item.warnaAsliImages.Length);
                for (int j = 0; j < count; j++)
                {
                    Image img = item.images[j];
                    if (img == null) continue;

                    Color c = item.warnaAsliImages[j];
                    c.a = Mathf.Lerp(alphaMulai[j], 0f, t);
                    img.color = c;
                }
            }

            yield return null;
        }

        if (item.obj != null)
        {
            item.obj.SetActive(false);
        }

        PulihkanVisualBusa(item);
        item.sedangFadeOut = false;
        item.coroutineAktif = null;
    }

    private void MulaiHilangkanSemuaBusa()
    {
        if (efekBusaSabun == null) return;

        HentikanSemuaCoroutineBusa();
        if (!AdaBusaSabunAktif())
        {
            PaksaMatikanSemuaBusa();
            return;
        }

        coroutineHilangBusa = StartCoroutine(CoroutineHilangkanSemuaBusa());
    }

    private void PaksaMatikanSemuaBusa()
    {
        if (efekBusaSabun == null) return;

        Image imgInduk = parentBusaImage != null ? parentBusaImage : efekBusaSabun.GetComponent<Image>();
        if (imgInduk != null)
        {
            imgInduk.enabled = false;
            imgInduk.color = warnaAsliParentBusa;
        }
        parentBusaSedangFadeOut = false;

        for (int i = 0; i < daftarBusaSabun.Count; i++)
        {
            DataBusaSabun item = daftarBusaSabun[i];
            if (item == null) continue;

            if (item.obj != null)
            {
                item.obj.SetActive(false);
            }
            PulihkanVisualBusa(item);
            item.sedangFadeOut = false;
        }

        Transform parentTr = efekBusaSabun.transform;
        for (int i = 0; i < parentTr.childCount; i++)
        {
            Transform child = parentTr.GetChild(i);
            if (child != null && child.gameObject.activeSelf)
            {
                child.gameObject.SetActive(false);
            }
        }
    }

    private IEnumerator CoroutineHilangkanSemuaBusa()
    {
        float durasi = Mathf.Clamp(durasiHilangBusa, 0.05f, 0.25f);
        float elapsed = 0f;
        Image imgInduk = parentBusaImage != null ? parentBusaImage : efekBusaSabun.GetComponent<Image>();
        bool parentAktifSaatMulai = imgInduk != null && imgInduk.enabled;
        float alphaMulaiParent = parentAktifSaatMulai ? imgInduk.color.a : 0f;

        if (parentAktifSaatMulai)
        {
            parentBusaSedangFadeOut = true;
        }

        float[][] alphaMulaiChildren = new float[daftarBusaSabun.Count][];
        for (int i = 0; i < daftarBusaSabun.Count; i++)
        {
            DataBusaSabun item = daftarBusaSabun[i];
            if (item == null || item.obj == null || !item.obj.activeSelf || item.images == null)
                continue;

            item.sedangFadeOut = true;
            alphaMulaiChildren[i] = new float[item.images.Length];
            for (int j = 0; j < item.images.Length; j++)
            {
                alphaMulaiChildren[i][j] = item.images[j] != null ? item.images[j].color.a : 0f;
            }
        }

        while (elapsed < durasi)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / durasi);

            if (parentAktifSaatMulai && imgInduk != null && imgInduk.enabled)
            {
                Color cp = warnaAsliParentBusa;
                cp.a = Mathf.Lerp(alphaMulaiParent, 0f, t);
                imgInduk.color = cp;
            }

            for (int i = 0; i < daftarBusaSabun.Count; i++)
            {
                DataBusaSabun item = daftarBusaSabun[i];
                float[] alphaMulai = alphaMulaiChildren[i];
                if (item == null || item.obj == null || !item.obj.activeSelf ||
                    item.images == null || item.warnaAsliImages == null || alphaMulai == null)
                    continue;

                int count = Mathf.Min(item.images.Length, item.warnaAsliImages.Length);
                for (int j = 0; j < count; j++)
                {
                    Image img = item.images[j];
                    if (img == null) continue;

                    Color c = item.warnaAsliImages[j];
                    c.a = Mathf.Lerp(alphaMulai[j], 0f, t);
                    img.color = c;
                }
            }

            yield return null;
        }

        PaksaMatikanSemuaBusa();
        coroutineHilangBusa = null;
    }

    private void SelesaikanCuciBotolDariGosok()
    {
        if (langkahSaatIni != LangkahKerajinan.CuciBotol || IsGameSelesai())
            return;

        StopSpongeScrub();
        MulaiHilangkanSemuaBusa();
        SetObjekAktif(labelBotol, false);
        SetObjekAktif(nodaContainer, false);

        PicuKilauBerhasil(true);
        BeriHadiahLangkahBenar(10);

        // Lanjut ke Langkah 2: Potong Botol
        langkahSaatIni = LangkahKerajinan.PotongBotol;
        SetObjekAktif(garisPotong, true);
        TampilkanBanner(bannerLangkah2);

        Debug.Log("[Level4Game1Manager] Semua noda & label selesai digosok! Lanjut ke Langkah 2 (Potong Botol).");
    }

    public void HandleItemDropped(string itemID)
    {
        Debug.Log($"[Level4Game1Manager] HandleItemDropped | itemID: '{itemID}' | currentStep: {langkahSaatIni} | warnaCatTerpilih: '{warnaCatTerpilih}'");

        if (!BisaAksiPemain())
        {
            Debug.Log($"[Level4Game1Manager] HandleItemDropped('{itemID}') diabaikan (game selesai / sedang animasi / pause).");
            return;
        }

        if (string.IsNullOrWhiteSpace(itemID))
        {
            TriggerPenalty();
            return;
        }

        string id = itemID.Trim();

        // Tahap 1: Cuci Botol
        if (id.Equals("Spons", System.StringComparison.OrdinalIgnoreCase) ||
            id.Equals("Spons_Sabun", System.StringComparison.OrdinalIgnoreCase))
        {
            PakaiSponsSabun();
            return;
        }

        // Tahap 2: Potong Botol
        if (id.Equals("Gunting", System.StringComparison.OrdinalIgnoreCase))
        {
            PakaiGunting();
            return;
        }

        // Tahap 3a: Cat (itemID diawali "Cat_", misal "Cat_Coklat")
        if (id.StartsWith("Cat_", System.StringComparison.OrdinalIgnoreCase))
        {
            string warnaCat = id.Substring("Cat_".Length).Trim().ToLower();
            PilihCat(warnaCat);
            return;
        }

        // Tahap 3a: Kuas (itemID diawali "Kuas_", misal "Kuas_Pink")
        if (id.StartsWith("Kuas_", System.StringComparison.OrdinalIgnoreCase))
        {
            string warnaKuas = id.Substring("Kuas_".Length).Trim().ToLower();
            PilihKuas(warnaKuas);
            return;
        }

        // Tahap 3b: Lem & 3 Slot Hiasan (Kelinci / Beruang)
        if (id.Equals("Lem", System.StringComparison.OrdinalIgnoreCase))
        {
            PakaiLem();
            return;
        }
        if (id.Equals("Hiasan_Mata", System.StringComparison.OrdinalIgnoreCase))
        {
            PasangHiasan("Mata", false);
            return;
        }
        if (id.Equals("Hiasan_Mata_Beruang", System.StringComparison.OrdinalIgnoreCase))
        {
            PasangHiasan("Mata", true);
            return;
        }
        if (id.Equals("Hiasan_Mulut", System.StringComparison.OrdinalIgnoreCase))
        {
            PasangHiasan("Mulut", false);
            return;
        }
        if (id.Equals("Hiasan_Mulut_Beruang", System.StringComparison.OrdinalIgnoreCase))
        {
            PasangHiasan("Mulut", true);
            return;
        }
        if (id.Equals("Hiasan_Telinga", System.StringComparison.OrdinalIgnoreCase))
        {
            PasangHiasan("Telinga", false);
            return;
        }
        if (id.Equals("Hiasan_Telinga_Beruang", System.StringComparison.OrdinalIgnoreCase))
        {
            PasangHiasan("Telinga", true);
            return;
        }

        // Tahap 4: Masukkan Alat Tulis
        if (id.Equals("AlatTulis", System.StringComparison.OrdinalIgnoreCase) ||
            id.Equals("Item_AlatTulis", System.StringComparison.OrdinalIgnoreCase))
        {
            PasangAlatTulis();
            return;
        }

        Debug.LogWarning("[Level4Game1Manager] itemID tidak dikenali: " + itemID);
        TriggerPenalty();
    }

    // =====================================================
    // ALUR GAMEPLAY 4 LANGKAH (TERINTEGRASI GAMEMANAGER)
    // =====================================================

    // --- LANGKAH 1: CUCI BOTOL (Spons_Sabun di Popup_Alat) ---
    public void PakaiSponsSabun()
    {
        if (!BisaAksiPemain()) return;

        if (langkahSaatIni != LangkahKerajinan.CuciBotol)
        {
            TriggerPenalty();
            return;
        }

        StartCoroutine(ProsesCuciBotol());
    }

    private IEnumerator ProsesCuciBotol()
    {
        sedangProsesAnimasi = true;
        CloseAllPopups();

        ResetIdleKarakter();

        yield return new WaitForSeconds(durasiEfekCuci);

        MulaiHilangkanSemuaBusa();
        SetObjekAktif(labelBotol, false);
        SetObjekAktif(nodaContainer, false);

        if (IsGameSelesai())
        {
            sedangProsesAnimasi = false;
            yield break;
        }

        PicuKilauBerhasil(true);
        BeriHadiahLangkahBenar(10);

        // Lanjut ke Langkah 2: Potong Botol
        langkahSaatIni = LangkahKerajinan.PotongBotol;
        SetObjekAktif(garisPotong, true);
        TampilkanBanner(bannerLangkah2);

        sedangProsesAnimasi = false;
    }

    // --- LANGKAH 2: POTONG BOTOL (Gunting di Popup_Alat) ---
    public void PakaiGunting()
    {
        if (!BisaAksiPemain()) return;

        if (langkahSaatIni != LangkahKerajinan.PotongBotol)
        {
            TriggerPenalty();
            return;
        }

        StartCoroutine(ProsesPotongBotol());
    }

    private IEnumerator ProsesPotongBotol()
    {
        sedangProsesAnimasi = true;
        CloseAllPopups();
        ResetIdleKarakter();

        SetObjekAktif(botolBersih, false);
        SetObjekAktif(garisPotong, false);

        SetObjekAktif(botolPotonganAtas, true);
        SetObjekAktif(botolPotonganBawah, true);
        SetObjekAktif(serpihanPlastik, true);

        yield return new WaitForSeconds(durasiEfekPotong);

        SetObjekAktif(botolPotonganAtas, false);
        SetObjekAktif(botolPotonganBawah, false);
        SetObjekAktif(serpihanPlastik, false);

        if (IsGameSelesai())
        {
            sedangProsesAnimasi = false;
            yield break;
        }

        SetObjekAktif(botolBeningTegak, true);
        PicuKilauBerhasil(false);
        BeriHadiahLangkahBenar(10);

        // Lanjut ke Langkah 3a: Cat & Kuas
        langkahSaatIni = LangkahKerajinan.CatDanKuas;
        warnaCatTerpilih = "";
        TampilkanBanner(bannerLangkah3a);

        sedangProsesAnimasi = false;
    }

    // --- LANGKAH 3a: PILIH CAT & COCOKKAN WARNA KUAS ---
    public void PilihCat(string warna)
    {
        if (!BisaAksiPemain()) return;

        if (langkahSaatIni != LangkahKerajinan.CatDanKuas)
        {
            TriggerPenalty("Belum saatnya memilih cat!");
            return;
        }

        string warnaValid = NormalisasiWarna(warna);
        if (string.IsNullOrEmpty(warnaValid))
        {
            TriggerPenalty($"Warna cat tidak valid: '{warna}'");
            return;
        }

        // Bebas pilih warna cat mana saja di Popup_Cat (tanpa penalti salah warna); Preview_Meja ikut diperbarui
        MatikanSemuaKalengMeja();
        AktifkanKalengMeja(warnaValid);
        AktifkanPreviewMejaSesuaiWarna(warnaValid);

        warnaCatTerpilih = warnaValid;
        sudahPilihSetHiasan = false;
        setHiasanTerakhir = SetHiasan.None;
        PerbaruiVisualTombolSetHiasan();
        ResetIdleKarakter();

        CloseAllPopups();
        Debug.Log($"[Step 3a] Cat terpilih: {warnaCatTerpilih} -> Tema: {PetakanWarnaKeTema(warnaCatTerpilih)}");
    }

    public void PilihKuas(string warna)
    {
        if (!BisaAksiPemain()) return;

        if (langkahSaatIni != LangkahKerajinan.CatDanKuas)
        {
            TriggerPenalty("Belum saatnya mengecat botol!");
            return;
        }

        // Belum memilih kaleng cat -> penalti salah urutan
        if (string.IsNullOrEmpty(warnaCatTerpilih))
        {
            TriggerPenalty("Pilih cat dulu sebelum memakai kuas!");
            return;
        }

        string warnaKuasValid = NormalisasiWarna(warna);
        if (string.IsNullOrEmpty(warnaKuasValid) || warnaKuasValid != warnaCatTerpilih)
        {
            TriggerPenalty($"Warna kuas tidak cocok dengan cat {warnaCatTerpilih}!");
            return;
        }

        StartCoroutine(ProsesMengecatBotol(warnaCatTerpilih));
    }

    private IEnumerator ProsesMengecatBotol(string warnaTerpilih)
    {
        sedangProsesAnimasi = true;
        CloseAllPopups();
        ResetIdleKarakter();

        MatikanSemuaBotolWarna();

        GameObject botolTarget = DapatkanObjekBotolWarna(warnaTerpilih);
        Image imgBotolTarget = botolTarget != null ? botolTarget.GetComponent<Image>() : null;

        if (botolTarget != null)
        {
            if (imgBotolTarget != null)
            {
                Color c = imgBotolTarget.color;
                imgBotolTarget.color = new Color(c.r, c.g, c.b, 0f);
            }

            botolTarget.SetActive(true);
        }

        // Fade-in halus alpha botol warna dari 0 ke 1 selama 0.8 detik
        float durasi = Mathf.Max(0.1f, durasiAnimasiCat);
        float waktu = 0f;
        while (waktu < durasi)
        {
            waktu += Time.deltaTime;
            float alpha = Mathf.Clamp01(waktu / durasi);

            if (imgBotolTarget != null)
            {
                Color c = imgBotolTarget.color;
                imgBotolTarget.color = new Color(c.r, c.g, c.b, alpha);
            }

            yield return null;
        }

        if (imgBotolTarget != null)
        {
            Color c = imgBotolTarget.color;
            imgBotolTarget.color = new Color(c.r, c.g, c.b, 1f);
        }

        // Nonaktifkan botol bening & semua kaleng cat di meja setelah selesai dicat
        SetObjekAktif(botolBeningTegak, false);
        MatikanSemuaKalengMeja();

        if (IsGameSelesai())
        {
            sedangProsesAnimasi = false;
            yield break;
        }

        // Kunci tema aktif berdasarkan warna cat: Coklat/Kuning -> Beruang, Pink/Putih -> Kelinci
        temaAktif = PetakanWarnaKeTema(warnaTerpilih);
        setHiasanTerpilih = temaAktif;
        sudahPilihSetHiasan = false;
        setHiasanTerakhir = SetHiasan.None;
        PerbaruiVisualTombolSetHiasan();

        PicuKilauBerhasil(false);
        BeriHadiahLangkahBenar(20);

        // Lanjut ke Langkah 3b: Lem & Hiasan
        langkahSaatIni = LangkahKerajinan.LemDanHiasan;
        sudahDilem = false;
        TampilkanBanner(bannerLangkah3b);

        sedangProsesAnimasi = false;
        Debug.Log($"[Level4Game1Manager] Botol selesai dicat warna '{warnaTerpilih}' (Tema aktif: {temaAktif})! Lanjut ke Langkah 3b (Lem & Hiasan).");
    }

    // --- LANGKAH 3b: OLES LEM & PASANG 3 HIASAN ---
    public void PakaiLem()
    {
        if (!BisaAksiPemain()) return;

        if (langkahSaatIni != LangkahKerajinan.LemDanHiasan)
        {
            TriggerPenalty();
            return;
        }

        if (sudahDilem)
        {
            CloseAllPopups();
            return;
        }

        sudahDilem = true;
        SetObjekAktif(efekLem, true);
        CloseAllPopups();
        ResetIdleKarakter();
        PicuKilauBerhasil(false);
        BeriHadiahLangkahBenar(10);
    }

    public void PasangHiasan(string jenis, bool versiBeruang = false)
    {
        if (!BisaAksiPemain()) return;

        if (langkahSaatIni != LangkahKerajinan.LemDanHiasan)
        {
            TriggerPenalty();
            return;
        }

        if (!sudahDilem)
        {
            TriggerPenalty();
            return;
        }

        string jenisRapi = string.IsNullOrWhiteSpace(jenis) ? "" : jenis.Trim();
        if (jenisRapi.EndsWith("_Beruang", System.StringComparison.OrdinalIgnoreCase))
        {
            versiBeruang = true;
            jenisRapi = jenisRapi.Substring(0, jenisRapi.Length - "_Beruang".Length);
        }

        bool adalahMata = jenisRapi.Equals("Mata", System.StringComparison.OrdinalIgnoreCase);
        bool adalahMulut = jenisRapi.Equals("Mulut", System.StringComparison.OrdinalIgnoreCase);
        bool adalahTelinga = jenisRapi.Equals("Telinga", System.StringComparison.OrdinalIgnoreCase);

        if (!adalahMata && !adalahMulut && !adalahTelinga)
        {
            TriggerPenalty();
            return;
        }

        SetHiasan setItem = versiBeruang ? SetHiasan.Beruang : SetHiasan.Kelinci;
        SetHiasan temaWajib = DapatkanTemaTerkunciSaatIni();

        // Wajib sesuai tema aktif dari warna cat botol (Coklat/Kuning -> Beruang, Pink/Putih -> Kelinci)
        if (temaWajib != SetHiasan.None && setItem != temaWajib)
        {
            string pesanTema = (temaWajib == SetHiasan.Kelinci)
                ? "Hiasan harus sesuai tema Kelinci!"
                : "Hiasan harus sesuai tema Beruang!";
            TriggerPenalty(pesanTema);
            return;
        }

        // Wajib satu set: jika sudah terkunci ke satu set dan item yang di-drop berasal dari set lain -> tolak & penalti
        if (setHiasanTerpilih != SetHiasan.None && setItem != setHiasanTerpilih)
        {
            string pesanSet = (setHiasanTerpilih == SetHiasan.Kelinci)
                ? "Harus satu set! Pasang hiasan Kelinci."
                : "Harus satu set! Pasang hiasan Beruang.";
            TriggerPenalty(pesanSet);
            return;
        }

        // Kunci set pertama yang dipasang pemain
        if (setHiasanTerpilih == SetHiasan.None)
        {
            setHiasanTerpilih = setItem;
        }

        // Cek slot tujuan: jika sudah terpasang dari set yang sama, abaikan tanpa skor & tanpa penalti
        if (adalahMata)
        {
            if (mataTerpasang) return;

            mataTerpasang = true;
            SetObjekAktif(versiBeruang ? hiasanMataBeruangTerpasang : hiasanTerpasangMata, true);
            SembunyikanItemPopupHiasan("Mata", versiBeruang);
        }
        else if (adalahMulut)
        {
            if (mulutTerpasang) return;

            mulutTerpasang = true;
            SetObjekAktif(versiBeruang ? hiasanMulutBeruangTerpasang : hiasanTerpasangMulut, true);
            SembunyikanItemPopupHiasan("Mulut", versiBeruang);
        }
        else
        {
            if (telingaTerpasang) return;

            telingaTerpasang = true;
            SetObjekAktif(versiBeruang ? hiasanTelingaBeruangTerpasang : hiasanTerpasangTelinga, true);
            SembunyikanItemPopupHiasan("Telinga", versiBeruang);
        }

        ResetIdleKarakter();
        PicuKilauBerhasil(false);
        BeriHadiahLangkahBenar(10);

        if (mataTerpasang && mulutTerpasang && telingaTerpasang)
        {
            StartCoroutine(ProsesSelesaiHiasan());
        }
    }

    private IEnumerator ProsesSelesaiHiasan()
    {
        sedangProsesAnimasi = true;
        CloseAllPopups();
        SetObjekAktif(efekLem, false);
        MatikanSemuaPreviewMeja();

        yield return new WaitForSeconds(0.3f);

        if (IsGameSelesai())
        {
            sedangProsesAnimasi = false;
            yield break;
        }

        // Lanjut ke Langkah 4: Masukkan Alat Tulis
        langkahSaatIni = LangkahKerajinan.PasangAlatTulis;
        TampilkanBanner(bannerLangkah4);

        sedangProsesAnimasi = false;
    }

    // --- LANGKAH 4: MASUKKAN ALAT TULIS (Item_AlatTulis di Popup_Alat) ---
    public void PasangAlatTulis()
    {
        if (!BisaAksiPemain()) return;

        if (langkahSaatIni != LangkahKerajinan.PasangAlatTulis)
        {
            TriggerPenalty();
            return;
        }

        sedangProsesAnimasi = true;
        CloseAllPopups();
        StopSpongeScrub();

        // Hentikan timer GameManager lebih dulu agar tidak habis saat showcase
        if (gameManager != null)
        {
            gameManager.timerAktif = false;
        }

        SetObjekAktif(alatTulisIsi, true);
        BeriHadiahLangkahBenar(20);

        langkahSaatIni = LangkahKerajinan.Selesai;

        // Simpan skor akhir Gameplay 1 (maks 100) untuk skor kumulatif Level 4
        SimpanSkorGameplay1();

        SetObjekAktif(bannerLangkah4, false);

        if (coroutineShowcase != null)
        {
            StopCoroutine(coroutineShowcase);
        }

        coroutineShowcase = StartCoroutine(CoroutineShowcaseTempatPensil());
    }

    private IEnumerator CoroutineShowcaseTempatPensil()
    {
        yield return new WaitForSeconds(0.3f);

        if (dataShowcaseAktif.Count > 0)
        {
            KembalikanPosisiSkalaShowcase();
        }

        GameObject botolAktif = DapatkanBotolAktifShowcase();
        KumpulkanObjekShowcase(botolAktif);

        // Sembunyikan seluruh Preview_Meja agar showcase 1.30x di tengah matras bersih dan WOW
        MatikanSemuaPreviewMeja();

        RectTransform canvasRect = DapatkanCanvasRectShowcase(botolAktif);
        if (sembunyikanHudSaatShowcase)
        {
            SembunyikanHudSementaraUntukShowcase(canvasRect);
        }

        Vector3 pivotAwal = botolAktif != null
            ? botolAktif.transform.position
            : (dataShowcaseAktif.Count > 0 && dataShowcaseAktif[0].target != null
                ? dataShowcaseAktif[0].target.position
                : Vector3.zero);

        float skalaTarget = skalaShowcaseAkhir;
        Vector3 pivotTujuan = HitungPivotTujuanShowcase(botolAktif, pivotAwal);

        HitungAutoFitShowcase(
            botolAktif,
            pivotAwal,
            ref pivotTujuan,
            ref skalaTarget,
            out Vector2 pivotTujuanLocalLog);

        Debug.Log($"[Showcase] skalaTarget={skalaTarget:F2} | pivotTujuan=({pivotTujuanLocalLog.x:F1}, {pivotTujuanLocalLog.y:F1}) | hudHidden={hudDisembunyikanShowcase.Count}");

        // Showcase botol tegak: hentikan kilau aksi jika ada & pastikan HANYA efekKilauTegak aktif di belakang botol
        CacheSemuaEfekKilauJikaBelum();
        MatikanSemuaEfekKilau();

        if (efekKilauTegak != null && dataKilauTegak != null)
        {
            MatikanRaycastPadaEfek(efekKilauTegak);
            // Jangan panggil SetAsLastSibling() agar urutan render tetap di belakang botol sesuai Hierarchy
            Vector3 posAwalKilau = pivotAwal;
            posAwalKilau.z = dataKilauTegak.posisiAsli.z;
            efekKilauTegak.transform.position = posAwalKilau;
            efekKilauTegak.SetActive(true);
        }

        PutarSuaraEfek(sfxCringShowcase);

        float durasiZoom = Mathf.Max(0.05f, durasiZoomShowcase);
        float targetKilauSkala = Mathf.Max(0.1f, faktorSkalaKilauShowcase);
        float waktuKilau = 0f;
        float elapsedZoom = 0f;

        while (elapsedZoom < durasiZoom)
        {
            float dt = Time.deltaTime;
            elapsedZoom += dt;
            waktuKilau += dt;

            float t = Mathf.Clamp01(elapsedZoom / durasiZoom);
            float easePos = EvaluasiEaseOutCubic(t);
            float easeScale = EvaluasiEaseOutBack(t);

            Vector3 currentPivot = Vector3.Lerp(pivotAwal, pivotTujuan, easePos);
            float factor = Mathf.LerpUnclamped(1f, skalaTarget, easeScale);
            float factorKilau = Mathf.Lerp(1f, targetKilauSkala, easePos);

            TerapkanTransformShowcase(pivotAwal, currentPivot, factor);
            AnimasikanKilau(dataKilauTegak, currentPivot, true, waktuKilau, factorKilau);
            yield return null;
        }

        TerapkanTransformShowcase(pivotAwal, pivotTujuan, skalaTarget);

        float durasiTahan = Mathf.Max(0f, durasiTahanShowcase);
        float elapsedTahan = 0f;
        while (elapsedTahan < durasiTahan)
        {
            float dt = Time.deltaTime;
            elapsedTahan += dt;
            waktuKilau += dt;

            AnimasikanKilau(dataKilauTegak, pivotTujuan, true, waktuKilau, targetKilauSkala);
            yield return null;
        }

        MatikanDanResetKilau(dataKilauTegak);

        sedangProsesAnimasi = false;
        coroutineShowcase = null;

        if (gameManager != null && !gameManager.gameSelesai)
        {
            if (!string.IsNullOrWhiteSpace(namaSceneGame2))
            {
                gameManager.namaSceneKuis = namaSceneGame2.Trim();
            }

            gameManager.MenangGame();
        }
    }

    // =====================================================
    // 2 EFEK KILAU DI BELAKANG BOTOL & SHOWCASE HELPER
    // =====================================================

    private void CacheSemuaEfekKilauJikaBelum()
    {
        if (kilauSudahDicache) return;
        kilauSudahDicache = true;

        dataKilauTegak = BuatDataKilau(efekKilauTegak);
        dataKilauMiring = BuatDataKilau(efekKilauMiring);
    }

    private DataKilau BuatDataKilau(GameObject obj)
    {
        if (obj == null) return null;

        MatikanRaycastPadaEfek(obj);
        Graphic[] grafiks = obj.GetComponentsInChildren<Graphic>(true);
        Color[] warnas = new Color[grafiks.Length];
        for (int i = 0; i < grafiks.Length; i++)
        {
            warnas[i] = grafiks[i] != null ? grafiks[i].color : Color.white;
        }

        return new DataKilau
        {
            obj = obj,
            posisiAsli = obj.transform.position,
            skalaAsli = obj.transform.localScale,
            rotasiAsli = obj.transform.localRotation,
            grafik = grafiks,
            warnaAsliGrafik = warnas
        };
    }

    private void TerapkanAlphaKilau(DataKilau data, float multAlpha)
    {
        if (data == null || data.grafik == null || data.warnaAsliGrafik == null) return;

        float mult = Mathf.Clamp01(multAlpha);
        int count = Mathf.Min(data.grafik.Length, data.warnaAsliGrafik.Length);
        for (int i = 0; i < count; i++)
        {
            Graphic g = data.grafik[i];
            if (g == null) continue;

            Color c = data.warnaAsliGrafik[i];
            c.a = data.warnaAsliGrafik[i].a * mult;
            g.color = c;
        }
    }

    private void AnimasikanKilau(DataKilau data, Vector3 pivotTujuan, bool ikutiPivot, float waktu, float factorSkala)
    {
        if (data == null || data.obj == null) return;

        if (ikutiPivot)
        {
            Vector3 p = pivotTujuan;
            p.z = data.posisiAsli.z;
            data.obj.transform.position = p;
        }

        float skalaDasar = Mathf.Max(0.1f, factorSkala);
        float pulseSkala = 1f + 0.10f * Mathf.Sin(waktu * 6.5f);
        // Goyangan sudut sangat halus (maks ±4°) dari rotasi asli agar kilau miring tetap sejajar botol miring
        float goyangZ = Mathf.Sin(waktu * 4.5f) * 4f;

        data.obj.transform.localScale = data.skalaAsli * (skalaDasar * pulseSkala);
        data.obj.transform.localRotation = data.rotasiAsli * Quaternion.Euler(0f, 0f, goyangZ);

        float pulseAlpha = 0.72f + 0.28f * (0.5f + 0.5f * Mathf.Sin(waktu * 7.5f));
        TerapkanAlphaKilau(data, pulseAlpha);
    }

    private void MatikanDanResetKilau(DataKilau data)
    {
        if (data == null || data.obj == null) return;

        data.obj.transform.position = data.posisiAsli;
        data.obj.transform.localScale = data.skalaAsli;
        data.obj.transform.localRotation = data.rotasiAsli;

        if (data.grafik != null && data.warnaAsliGrafik != null)
        {
            int count = Mathf.Min(data.grafik.Length, data.warnaAsliGrafik.Length);
            for (int i = 0; i < count; i++)
            {
                if (data.grafik[i] != null)
                {
                    data.grafik[i].color = data.warnaAsliGrafik[i];
                }
            }
        }

        data.obj.SetActive(false);
    }

    private void HentikanCoroutineKilauAksi()
    {
        if (coroutineKilauAksi != null)
        {
            StopCoroutine(coroutineKilauAksi);
            coroutineKilauAksi = null;
        }
    }

    private void MatikanSemuaEfekKilau()
    {
        HentikanCoroutineKilauAksi();
        MatikanDanResetKilau(dataKilauMiring);
        MatikanDanResetKilau(dataKilauTegak);
        SetObjekAktif(efekKilauMiring, false);
        SetObjekAktif(efekKilauTegak, false);
    }

    private bool ApakahBotolMiringSedangAktif()
    {
        bool botolTegakAktif =
            (botolBeningTegak != null && botolBeningTegak.activeInHierarchy) ||
            (botolWarnaCoklat != null && botolWarnaCoklat.activeInHierarchy) ||
            (botolWarnaKuning != null && botolWarnaKuning.activeInHierarchy) ||
            (botolWarnaPink != null && botolWarnaPink.activeInHierarchy) ||
            (botolWarnaPutih != null && botolWarnaPutih.activeInHierarchy);

        if (botolTegakAktif) return false;

        return (botolBersih != null && botolBersih.activeInHierarchy) ||
               (botolPotonganAtas != null && botolPotonganAtas.activeInHierarchy) ||
               (botolPotonganBawah != null && botolPotonganBawah.activeInHierarchy);
    }

    private void PicuKilauBerhasil(bool? paksaMiring = null, float durasi = -1f)
    {
        // Jangan ganggu jika showcase akhir sudah berjalan
        if (coroutineShowcase != null)
            return;

        CacheSemuaEfekKilauJikaBelum();

        bool pakaiMiring = paksaMiring.HasValue
            ? paksaMiring.Value
            : ApakahBotolMiringSedangAktif();

        HentikanCoroutineKilauAksi();

        // Matikan kilau lain agar keduanya tidak bertumpuk
        DataKilau targetData = pakaiMiring ? dataKilauMiring : dataKilauTegak;
        DataKilau nonTargetData = pakaiMiring ? dataKilauTegak : dataKilauMiring;
        MatikanDanResetKilau(nonTargetData);

        if (targetData == null || targetData.obj == null)
            return;

        float durasiEfektif = durasi > 0f ? durasi : durasiKilauAksi;
        coroutineKilauAksi = StartCoroutine(CoroutineKilauAksi(targetData, durasiEfektif));
    }

    private IEnumerator CoroutineKilauAksi(DataKilau data, float durasiTotal)
    {
        if (data == null || data.obj == null)
        {
            coroutineKilauAksi = null;
            yield break;
        }

        float total = Mathf.Max(0.15f, durasiTotal);
        float batasPopIn = total * 0.22f;
        float batasTahan = total * 0.65f;

        MatikanRaycastPadaEfek(data.obj);
        data.obj.transform.position = data.posisiAsli;
        data.obj.transform.localScale = data.skalaAsli * 0.85f;
        data.obj.transform.localRotation = data.rotasiAsli;
        TerapkanAlphaKilau(data, 0f);
        // Jangan panggil SetAsLastSibling() agar posisi render tetap di belakang botol sesuai Hierarchy
        data.obj.SetActive(true);

        float elapsed = 0f;
        float alphaTerakhir = 1f;

        while (elapsed < total)
        {
            elapsed += Time.deltaTime;

            float skalaMult;
            float alphaMult;

            if (elapsed <= batasPopIn)
            {
                float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, batasPopIn));
                float eased = 1f - (1f - t) * (1f - t);
                skalaMult = Mathf.Lerp(0.85f, 1.08f, eased);
                alphaMult = eased;
                alphaTerakhir = alphaMult;
            }
            else if (elapsed <= batasTahan)
            {
                float durTahan = Mathf.Max(0.01f, batasTahan - batasPopIn);
                float t = Mathf.Clamp01((elapsed - batasPopIn) / durTahan);

                // Turun halus dari 1.08f -> 1.0f lalu berdenyut lembut
                float settle = t < 0.4f
                    ? Mathf.Lerp(1.08f, 1.0f, t / 0.4f)
                    : 1.0f + 0.03f * Mathf.Sin((elapsed - batasPopIn) * 10f);
                skalaMult = settle;
                alphaMult = 0.82f + 0.18f * (0.5f + 0.5f * Mathf.Sin((elapsed - batasPopIn) * 12f));
                alphaTerakhir = alphaMult;
            }
            else
            {
                float durFadeOut = Mathf.Max(0.01f, total - batasTahan);
                float t = Mathf.Clamp01((elapsed - batasTahan) / durFadeOut);
                skalaMult = 1.0f;
                alphaMult = Mathf.Lerp(alphaTerakhir, 0f, t);
            }

            // Goyangan sudut halus maks ±4° dari rotasi asli (tidak pernah menimpa ke 0 atau berputar penuh)
            float goyangZ = Mathf.Sin(elapsed * 5f) * 4f;
            data.obj.transform.localScale = data.skalaAsli * skalaMult;
            data.obj.transform.localRotation = data.rotasiAsli * Quaternion.Euler(0f, 0f, goyangZ);
            TerapkanAlphaKilau(data, alphaMult);

            yield return null;
        }

        MatikanDanResetKilau(data);
        coroutineKilauAksi = null;
    }

    private float EvaluasiEaseOutCubic(float t)
    {
        float u = 1f - Mathf.Clamp01(t);
        return 1f - u * u * u;
    }

    private float EvaluasiEaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float u = t - 1f;
        return 1f + c3 * u * u * u + c1 * u * u;
    }

    private GameObject DapatkanBotolAktifShowcase()
    {
        if (botolWarnaCoklat != null && botolWarnaCoklat.activeInHierarchy) return botolWarnaCoklat;
        if (botolWarnaKuning != null && botolWarnaKuning.activeInHierarchy) return botolWarnaKuning;
        if (botolWarnaPink != null && botolWarnaPink.activeInHierarchy) return botolWarnaPink;
        if (botolWarnaPutih != null && botolWarnaPutih.activeInHierarchy) return botolWarnaPutih;
        if (botolBeningTegak != null && botolBeningTegak.activeInHierarchy) return botolBeningTegak;
        return alatTulisIsi;
    }

    private Vector3 HitungPivotTujuanShowcase(GameObject botolAktif, Vector3 pivotAwal)
    {
        if (titikTengahShowcase != null)
        {
            Vector3 p = titikTengahShowcase.position;
            p.z = pivotAwal.z;
            return p;
        }

        Canvas canvasTerdekat = null;
        if (botolAktif != null)
        {
            canvasTerdekat = botolAktif.GetComponentInParent<Canvas>();
        }
        if (canvasTerdekat == null && workspaceDropArea != null)
        {
            canvasTerdekat = workspaceDropArea.GetComponentInParent<Canvas>();
        }

        if (canvasTerdekat != null)
        {
            Canvas rootCanvas = canvasTerdekat.rootCanvas != null ? canvasTerdekat.rootCanvas : canvasTerdekat;
            RectTransform canvasRect = rootCanvas.GetComponent<RectTransform>();
            if (canvasRect != null)
            {
                Vector2 titikLokal = canvasRect.rect.center + offsetTengahShowcase;
                Vector3 p = canvasRect.TransformPoint(new Vector3(titikLokal.x, titikLokal.y, 0f));
                p.z = pivotAwal.z;
                return p;
            }
        }

        return pivotAwal;
    }

    private RectTransform DapatkanCanvasRectShowcase(GameObject botolAktif)
    {
        Canvas canvasTerdekat = null;
        if (botolAktif != null)
        {
            canvasTerdekat = botolAktif.GetComponentInParent<Canvas>();
        }
        if (canvasTerdekat == null && workspaceDropArea != null)
        {
            canvasTerdekat = workspaceDropArea.GetComponentInParent<Canvas>();
        }

        if (canvasTerdekat != null)
        {
            Canvas rootCanvas = canvasTerdekat.rootCanvas != null ? canvasTerdekat.rootCanvas : canvasTerdekat;
            return rootCanvas.GetComponent<RectTransform>();
        }

        return null;
    }

    private bool ApakahObjekKilau(Transform tr)
    {
        if (tr == null) return false;
        if (efekKilauTegak != null && (tr == efekKilauTegak.transform || tr.IsChildOf(efekKilauTegak.transform)))
            return true;
        if (efekKilauMiring != null && (tr == efekKilauMiring.transform || tr.IsChildOf(efekKilauMiring.transform)))
            return true;
        return false;
    }

    private void SertakanBoundsRectKeCanvas(RectTransform rt, RectTransform canvasRect, Vector3[] bufferCorners, ref float minY, ref float maxY, ref bool adaBounds)
    {
        if (rt == null || canvasRect == null || !rt.gameObject.activeInHierarchy || ApakahObjekKilau(rt))
            return;

        rt.GetWorldCorners(bufferCorners);
        for (int i = 0; i < 4; i++)
        {
            Vector3 localPt = canvasRect.InverseTransformPoint(bufferCorners[i]);
            if (!adaBounds)
            {
                minY = localPt.y;
                maxY = localPt.y;
                adaBounds = true;
            }
            else
            {
                if (localPt.y < minY) minY = localPt.y;
                if (localPt.y > maxY) maxY = localPt.y;
            }
        }
    }

    private bool HitungBoundsGabunganShowcase(RectTransform canvasRect, out float minY, out float maxY)
    {
        minY = 0f;
        maxY = 0f;
        bool adaBounds = false;
        if (canvasRect == null) return false;

        Vector3[] corners = new Vector3[4];

        for (int i = 0; i < dataShowcaseAktif.Count; i++)
        {
            Transform tr = dataShowcaseAktif[i].target;
            if (tr == null || !tr.gameObject.activeInHierarchy || ApakahObjekKilau(tr))
                continue;

            RectTransform rtUtama = tr as RectTransform;
            if (rtUtama != null)
            {
                SertakanBoundsRectKeCanvas(rtUtama, canvasRect, corners, ref minY, ref maxY, ref adaBounds);
            }

            // Sertakan seluruh child Graphic/Image aktif (mis. pensil/penggaris/gunting di dalam Mask_AlatTulis)
            Graphic[] childGrafiks = tr.GetComponentsInChildren<Graphic>(false);
            for (int j = 0; j < childGrafiks.Length; j++)
            {
                Graphic g = childGrafiks[j];
                if (g == null || !g.gameObject.activeInHierarchy || ApakahObjekKilau(g.transform))
                    continue;

                SertakanBoundsRectKeCanvas(g.rectTransform, canvasRect, corners, ref minY, ref maxY, ref adaBounds);
            }
        }

        return adaBounds;
    }

    private float HitungBatasAtasHudY(RectTransform canvasRect)
    {
        float fallbackAtasY = canvasRect.rect.yMax - (canvasRect.rect.height * 0.21f) - paddingAtasShowcase;

        if (gameManager == null)
            return fallbackAtasY;

        // Cek referensi HUD atas dari GameManager (teksTimer, teksSkor, slotHati) secara aman
        float hudBottomTerendah = float.MaxValue;
        bool ketemuHud = false;
        Vector3[] corners = new Vector3[4];
        System.Type tipeGM = gameManager.GetType();
        const System.Reflection.BindingFlags flags =
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

        string[] namaFieldHud = { "teksTimer", "textTimer", "teksSkor", "textSkor", "slotHati", "iconNyawa", "hatiIcons" };
        for (int i = 0; i < namaFieldHud.Length; i++)
        {
            System.Reflection.FieldInfo fi = tipeGM.GetField(namaFieldHud[i], flags);
            if (fi == null) continue;

            object nilai = fi.GetValue(gameManager);
            if (nilai == null) continue;

            if (nilai is Component comp)
            {
                EvaluasiTepiBawahHud(comp.transform, canvasRect, corners, ref hudBottomTerendah, ref ketemuHud);
            }
            else if (nilai is GameObject go)
            {
                EvaluasiTepiBawahHud(go.transform, canvasRect, corners, ref hudBottomTerendah, ref ketemuHud);
            }
            else if (nilai is System.Array arr)
            {
                for (int k = 0; k < arr.Length; k++)
                {
                    object elem = arr.GetValue(k);
                    if (elem is Component elemComp && elemComp != null)
                    {
                        EvaluasiTepiBawahHud(elemComp.transform, canvasRect, corners, ref hudBottomTerendah, ref ketemuHud);
                    }
                    else if (elem is GameObject elemGo && elemGo != null)
                    {
                        EvaluasiTepiBawahHud(elemGo.transform, canvasRect, corners, ref hudBottomTerendah, ref ketemuHud);
                    }
                }
            }
        }

        if (ketemuHud)
        {
            return hudBottomTerendah - paddingAtasShowcase;
        }

        return fallbackAtasY;
    }

    private void EvaluasiTepiBawahHud(Transform tr, RectTransform canvasRect, Vector3[] corners, ref float bottomTerendah, ref bool ketemuHud)
    {
        if (tr == null || !tr.gameObject.activeInHierarchy) return;

        // Cek objek elemen HUD sendiri serta parent panelnya (jika parent berupa panel HUD atas, bukan full Canvas)
        RectTransform rt = tr as RectTransform;
        if (rt == null) rt = tr.GetComponent<RectTransform>();

        RectTransform targetUntukDicek = rt;
        if (rt != null && rt.parent is RectTransform parentRt && parentRt != canvasRect)
        {
            // Jika parent panel memiliki tinggi kurang dari 35% tinggi canvas, pakai tepi bawah panel HUD tersebut
            if (parentRt.rect.height > 1f && parentRt.rect.height < canvasRect.rect.height * 0.35f)
            {
                targetUntukDicek = parentRt;
            }
        }

        if (targetUntukDicek == null) return;

        targetUntukDicek.GetWorldCorners(corners);
        float minCornerY = float.MaxValue;
        for (int i = 0; i < 4; i++)
        {
            float y = canvasRect.InverseTransformPoint(corners[i]).y;
            if (y < minCornerY) minCornerY = y;
        }

        // Hanya hitung elemen yang memang berada di bagian atas layar (di atas tengah vertikal canvas)
        if (minCornerY > canvasRect.rect.center.y && minCornerY < bottomTerendah)
        {
            bottomTerendah = minCornerY;
            ketemuHud = true;
        }
    }

    private void HitungAutoFitShowcase(
        GameObject botolAktif,
        Vector3 pivotAwal,
        ref Vector3 pivotTujuan,
        ref float skalaTarget,
        out Vector2 pivotTujuanLocal)
    {
        pivotTujuanLocal = Vector2.zero;

        RectTransform canvasRect = DapatkanCanvasRectShowcase(botolAktif);
        if (canvasRect == null) return;

        Vector3 tujuanAwalLocal = canvasRect.InverseTransformPoint(pivotTujuan);
        pivotTujuanLocal = new Vector2(tujuanAwalLocal.x, tujuanAwalLocal.y);

        if (!HitungBoundsGabunganShowcase(canvasRect, out float minY, out float maxY))
            return;

        float tinggiTotal = maxY - minY;
        Vector3 pivotAwalLocal = canvasRect.InverseTransformPoint(pivotAwal);
        float offsetPivotKeTengahY = ((minY + maxY) * 0.5f) - pivotAwalLocal.y;

        if (pakaiModeShowcaseWow)
        {
            skalaTarget = skalaShowcaseWow;
            pivotTujuanLocal.x = canvasRect.rect.center.x + targetCenterShowcaseWow.x;
            pivotTujuanLocal.y = canvasRect.rect.center.y + targetCenterShowcaseWow.y - (offsetPivotKeTengahY * skalaTarget);

            Vector3 pWow = canvasRect.TransformPoint(new Vector3(pivotTujuanLocal.x, pivotTujuanLocal.y, 0f));
            pWow.z = pivotAwal.z;
            pivotTujuan = pWow;
            return;
        }

        if (!autoFitShowcaseBawahHud)
            return;

        float batasAtasY = HitungBatasAtasHudY(canvasRect);
        float batasBawahY = canvasRect.rect.yMin + (canvasRect.rect.height * 0.08f) + paddingBawahShowcase;
        float tinggiAman = Mathf.Max(100f, batasAtasY - batasBawahY);
        float tengahAmanY = (batasBawahY + batasAtasY) * 0.5f;
        float skalaMaksMuat = (tinggiTotal > 1f) ? (tinggiAman / tinggiTotal) * 0.96f : skalaShowcaseAkhir;

        skalaTarget = (skalaMaksMuat < minSkalaAutoFit)
            ? skalaMaksMuat
            : Mathf.Clamp(Mathf.Min(skalaShowcaseAkhir, skalaMaksMuat), minSkalaAutoFit, maxSkalaAutoFit);

        pivotTujuanLocal.x = canvasRect.rect.center.x;
        pivotTujuanLocal.y = tengahAmanY - (offsetPivotKeTengahY * skalaTarget);

        Vector3 pAuto = canvasRect.TransformPoint(new Vector3(pivotTujuanLocal.x, pivotTujuanLocal.y, 0f));
        pAuto.z = pivotAwal.z;
        pivotTujuan = pAuto;
    }

    private void SembunyikanHudSementaraUntukShowcase(RectTransform canvasRect)
    {
        if (canvasRect == null) return;

        // 1. Sembunyikan panelAlatUtama (atau cari parent bersama tombol storage jika panelAlatUtama belum diisi)
        if (panelAlatUtama != null)
        {
            CobaSembunyikanHudAman(panelAlatUtama, canvasRect);
        }
        else
        {
            Transform parentStorage = CariParentBersamaTombolStorage(canvasRect);
            if (parentStorage != null)
            {
                CobaSembunyikanHudAman(parentStorage.gameObject, canvasRect);
            }
            else
            {
                CobaSembunyikanContainerHudDariElemen(btnStorageAlat != null ? btnStorageAlat.transform : null, canvasRect);
                CobaSembunyikanContainerHudDariElemen(btnStorageCat != null ? btnStorageCat.transform : null, canvasRect);
                CobaSembunyikanContainerHudDariElemen(btnStorageKuas != null ? btnStorageKuas.transform : null, canvasRect);
                CobaSembunyikanContainerHudDariElemen(btnStorageHiasan != null ? btnStorageHiasan.transform : null, canvasRect);
            }
        }

        // 2. Sembunyikan container HUD atas (teksSkor, teksTimer, slotHati, tombol pause) dari GameManager
        if (gameManager != null)
        {
            System.Type tipeGM = gameManager.GetType();
            const System.Reflection.BindingFlags flags =
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

            string[] namaFieldHud =
            {
                "teksSkor", "textSkor",
                "teksTimer", "textTimer",
                "slotHati", "iconNyawa", "hatiIcons",
                "btnPause", "tombolPause", "buttonPause", "pauseButton"
            };

            for (int i = 0; i < namaFieldHud.Length; i++)
            {
                System.Reflection.FieldInfo fi = tipeGM.GetField(namaFieldHud[i], flags);
                if (fi == null) continue;

                object nilai = fi.GetValue(gameManager);
                if (nilai == null) continue;

                if (nilai is Component comp && comp != null)
                {
                    CobaSembunyikanContainerHudDariElemen(comp.transform, canvasRect);
                }
                else if (nilai is GameObject go && go != null)
                {
                    CobaSembunyikanContainerHudDariElemen(go.transform, canvasRect);
                }
                else if (nilai is System.Array arr)
                {
                    for (int k = 0; k < arr.Length; k++)
                    {
                        object elem = arr.GetValue(k);
                        if (elem is Component elemComp && elemComp != null)
                        {
                            CobaSembunyikanContainerHudDariElemen(elemComp.transform, canvasRect);
                        }
                        else if (elem is GameObject elemGo && elemGo != null)
                        {
                            CobaSembunyikanContainerHudDariElemen(elemGo.transform, canvasRect);
                        }
                    }
                }
            }
        }

        // 3. Cek juga tombol/container Pause yang berdiri sendiri di bawah Canvas (jika diatur PauseManager terpisah)
        for (int i = 0; i < canvasRect.childCount; i++)
        {
            Transform child = canvasRect.GetChild(i);
            if (child == null || !child.gameObject.activeSelf) continue;

            string namaLower = child.name.ToLowerInvariant();
            if (namaLower.Contains("pause") && !namaLower.Contains("panel"))
            {
                CobaSembunyikanHudAman(child.gameObject, canvasRect);
            }
            else if (namaLower.Contains("hud") || namaLower.Contains("topbar"))
            {
                CobaSembunyikanHudAman(child.gameObject, canvasRect);
            }
            else
            {
                for (int j = 0; j < child.childCount; j++)
                {
                    Transform sub = child.GetChild(j);
                    if (sub == null || !sub.gameObject.activeSelf) continue;

                    string subLower = sub.name.ToLowerInvariant();
                    if (subLower.Contains("pause") && (sub.GetComponent<Button>() != null || !subLower.Contains("panel")))
                    {
                        CobaSembunyikanHudAman(sub.gameObject, canvasRect);
                    }
                }
            }
        }
    }

    private Transform CariParentBersamaTombolStorage(RectTransform canvasRect)
    {
        Transform[] tombols =
        {
            btnStorageAlat != null ? btnStorageAlat.transform : null,
            btnStorageCat != null ? btnStorageCat.transform : null,
            btnStorageKuas != null ? btnStorageKuas.transform : null,
            btnStorageHiasan != null ? btnStorageHiasan.transform : null
        };

        Transform pertama = null;
        for (int i = 0; i < tombols.Length; i++)
        {
            if (tombols[i] != null)
            {
                pertama = tombols[i];
                break;
            }
        }

        if (pertama == null) return null;

        Transform kandidat = pertama.parent;
        while (kandidat != null && kandidat != canvasRect)
        {
            bool memuatSemua = true;
            for (int i = 0; i < tombols.Length; i++)
            {
                if (tombols[i] != null && !tombols[i].IsChildOf(kandidat))
                {
                    memuatSemua = false;
                    break;
                }
            }

            if (memuatSemua && ApakahAmanDisembunyikanSaatShowcase(kandidat.gameObject, canvasRect))
                return kandidat;

            kandidat = kandidat.parent;
        }

        return null;
    }

    private void CobaSembunyikanContainerHudDariElemen(Transform elem, RectTransform canvasRect)
    {
        if (elem == null || canvasRect == null || !elem.gameObject.activeInHierarchy)
            return;

        // Pilih container tertinggi yang masih berada di bawah Canvas dan lolos pengecekan aman
        Transform kandidatTerbaik = null;
        Transform cur = elem;
        while (cur != null && cur != canvasRect)
        {
            if (ApakahAmanDisembunyikanSaatShowcase(cur.gameObject, canvasRect))
            {
                kandidatTerbaik = cur;
            }
            cur = cur.parent;
        }

        if (kandidatTerbaik != null)
        {
            CobaSembunyikanHudAman(kandidatTerbaik.gameObject, canvasRect);
        }
    }

    private void CobaSembunyikanHudAman(GameObject target, RectTransform canvasRect)
    {
        if (!ApakahAmanDisembunyikanSaatShowcase(target, canvasRect))
            return;

        hudDisembunyikanShowcase.Add(target);
        target.SetActive(false);
    }

    private bool ApakahAmanDisembunyikanSaatShowcase(GameObject kandidat, RectTransform canvasRect)
    {
        if (kandidat == null || !kandidat.activeSelf)
            return false;

        if (hudDisembunyikanShowcase.Contains(kandidat))
            return false;

        Transform tr = kandidat.transform;
        if (canvasRect != null && (tr == canvasRect || kandidat.GetComponent<Canvas>() != null))
            return false;

        // Jangan sembunyikan Area_Workspace atau induknya
        if (workspaceDropArea != null && (tr == workspaceDropArea || workspaceDropArea.IsChildOf(tr)))
            return false;

        // Jangan sembunyikan objek showcase (botol, hiasan, Mask_AlatTulis) maupun ancestor-nya
        for (int i = 0; i < dataShowcaseAktif.Count; i++)
        {
            Transform targetShowcase = dataShowcaseAktif[i].target;
            if (targetShowcase != null && (tr == targetShowcase || targetShowcase.IsChildOf(tr)))
                return false;
        }

        if (ApakahMengandungAtauSama(tr, alatTulisIsi)) return false;
        if (ApakahMengandungAtauSama(tr, efekKilauTegak)) return false;
        if (ApakahMengandungAtauSama(tr, efekKilauMiring)) return false;
        if (redFlashOverlay != null && ApakahMengandungAtauSama(tr, redFlashOverlay.gameObject)) return false;

        // Jangan sembunyikan WinnerPanel, GameOverPanel, atau karakter dari GameManager
        if (gameManager != null)
        {
            System.Type tipeGM = gameManager.GetType();
            const System.Reflection.BindingFlags flags =
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

            string[] fieldDilindungi = { "winnerPanel", "gameOverPanel", "karakterImage", "karakterRenderer" };
            for (int i = 0; i < fieldDilindungi.Length; i++)
            {
                System.Reflection.FieldInfo fi = tipeGM.GetField(fieldDilindungi[i], flags);
                if (fi == null) continue;

                object val = fi.GetValue(gameManager);
                if (val is GameObject go && ApakahMengandungAtauSama(tr, go)) return false;
                if (val is Component comp && comp != null && ApakahMengandungAtauSama(tr, comp.gameObject)) return false;
            }
        }

        string namaLower = kandidat.name.ToLowerInvariant();
        if (namaLower.Contains("background") || namaLower.Contains("matras") || namaLower.Contains("meja") ||
            namaLower.Contains("karakter") || namaLower.Contains("gepi") || namaLower.Contains("winner") ||
            namaLower.Contains("menang") || namaLower.Contains("gameover") || namaLower.Contains("kalah") ||
            namaLower.Contains("workspace") || namaLower == "bg" || namaLower.StartsWith("bg_") || namaLower.EndsWith("_bg"))
        {
            return false;
        }

        return true;
    }

    private bool ApakahMengandungAtauSama(Transform kandidat, GameObject objekDilindungi)
    {
        if (kandidat == null || objekDilindungi == null) return false;
        Transform targetTr = objekDilindungi.transform;
        return kandidat == targetTr || targetTr.IsChildOf(kandidat);
    }

    private void PulihkanHudDariShowcase()
    {
        for (int i = 0; i < hudDisembunyikanShowcase.Count; i++)
        {
            if (hudDisembunyikanShowcase[i] != null)
            {
                hudDisembunyikanShowcase[i].SetActive(true);
            }
        }

        hudDisembunyikanShowcase.Clear();
    }

    private GameObject DapatkanTargetAlatTulisShowcase()
    {
        if (alatTulisIsi == null || !alatTulisIsi.activeInHierarchy)
            return null;

        // Jika alatTulisIsi berada langsung di dalam wrapper Mask_AlatTulis (Mask / RectMask2D), transform induk mask-nya sebagai 1 objek
        bool punyaMaskSendiri = alatTulisIsi.GetComponent<Mask>() != null || alatTulisIsi.GetComponent<RectMask2D>() != null;
        if (!punyaMaskSendiri && alatTulisIsi.transform.parent != null)
        {
            Transform parentTr = alatTulisIsi.transform.parent;
            bool parentPunyaMask = parentTr.GetComponent<Mask>() != null || parentTr.GetComponent<RectMask2D>() != null;
            if (parentPunyaMask && parentTr != workspaceDropArea && parentTr.GetComponent<Canvas>() == null)
            {
                return parentTr.gameObject;
            }
        }

        return alatTulisIsi;
    }

    private void KumpulkanObjekShowcase(GameObject botolAktif)
    {
        dataShowcaseAktif.Clear();

        TambahTargetShowcaseJikaValid(botolAktif);
        TambahTargetShowcaseJikaValid(DapatkanTargetAlatTulisShowcase());
        TambahTargetShowcaseJikaValid(hiasanTerpasangMata);
        TambahTargetShowcaseJikaValid(hiasanTerpasangMulut);
        TambahTargetShowcaseJikaValid(hiasanTerpasangTelinga);
        TambahTargetShowcaseJikaValid(hiasanMataBeruangTerpasang);
        TambahTargetShowcaseJikaValid(hiasanMulutBeruangTerpasang);
        TambahTargetShowcaseJikaValid(hiasanTelingaBeruangTerpasang);
    }

    private void TambahTargetShowcaseJikaValid(GameObject obj)
    {
        if (obj == null || !obj.activeInHierarchy) return;

        Transform tr = obj.transform;
        for (int i = dataShowcaseAktif.Count - 1; i >= 0; i--)
        {
            Transform existing = dataShowcaseAktif[i].target;
            if (existing == null) continue;

            // Jangan masukkan pasangan parent + child sekaligus agar tidak terjadi double-scale / bergeser
            if (tr == existing || tr.IsChildOf(existing))
                return;

            if (existing.IsChildOf(tr))
            {
                dataShowcaseAktif.RemoveAt(i);
            }
        }

        dataShowcaseAktif.Add(new TransformAwalShowcase
        {
            target = tr,
            posisiAwal = tr.position,
            skalaAwal = tr.localScale
        });
    }

    private void TerapkanTransformShowcase(Vector3 pivotAwal, Vector3 currentPivot, float factor)
    {
        for (int i = 0; i < dataShowcaseAktif.Count; i++)
        {
            TransformAwalShowcase item = dataShowcaseAktif[i];
            if (item.target == null) continue;

            item.target.position = currentPivot + (item.posisiAwal - pivotAwal) * factor;
            item.target.localScale = item.skalaAwal * factor;
        }
    }

    private void KembalikanPosisiSkalaShowcase()
    {
        for (int i = 0; i < dataShowcaseAktif.Count; i++)
        {
            TransformAwalShowcase item = dataShowcaseAktif[i];
            if (item.target == null) continue;

            item.target.position = item.posisiAwal;
            item.target.localScale = item.skalaAwal;
        }

        dataShowcaseAktif.Clear();
    }

    private void KembalikanTransformShowcase()
    {
        KembalikanPosisiSkalaShowcase();
        MatikanSemuaEfekKilau();
        PulihkanHudDariShowcase();
        SetObjekAktif(panelAlatUtama, true);
    }

    public void UlangiLevel()
    {
        if (coroutineShowcase != null)
        {
            StopCoroutine(coroutineShowcase);
            coroutineShowcase = null;
        }

        KembalikanTransformShowcase();
        ResetSemuaBusaSabun();
        ResetLabelBotol();
        MatikanSemuaPreviewMeja();
        warnaCatTerpilih = "";
        temaAktif = SetHiasan.None;
        setHiasanTerpilih = SetHiasan.None;
        sudahPilihSetHiasan = false;
        setHiasanTerakhir = SetHiasan.None;
        mataTerpasang = false;
        mulutTerpasang = false;
        telingaTerpasang = false;
        TampilkanSemuaItemPopupHiasan();
        PerbaruiVisualTombolSetHiasan();
        Time.timeScale = 1f;
        AudioManager.Instance?.PutarSuaraKlik();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // =====================================================
    // SKOR KUMULATIF LEVEL 4, BINTANG & TRANSISI GAME 2
    // =====================================================

    private void ResetSkorKumulatifLevel4()
    {
        PlayerPrefs.SetInt(PREF_SKOR_GAME1, 0);
        PlayerPrefs.SetInt(PREF_SKOR_GAME2, 0);
        PlayerPrefs.SetInt(PREF_SKOR_GAME3, 0);
        PlayerPrefs.Save();
    }

    private void SimpanSkorGameplay1()
    {
        int skorAkhir = gameManager != null
            ? Mathf.Clamp(gameManager.skor, 0, skorMaksimalGame1)
            : 0;

        PlayerPrefs.SetInt(PREF_SKOR_GAME1, skorAkhir);
        PlayerPrefs.Save();

        Debug.Log($"[Level4Game1Manager] Skor akhir Gameplay 1 tersimpan: {PREF_SKOR_GAME1} = {skorAkhir}/{skorMaksimalGame1} | Bintang: {HitungJumlahBintang(skorAkhir)}");
    }

    public int HitungJumlahBintang(int nilaiSkor)
    {
        int skorClamped = Mathf.Clamp(nilaiSkor, 0, skorMaksimalGame1);
        if (skorClamped >= batasBintang3)
        {
            return 3;
        }
        if (skorClamped >= batasBintang2)
        {
            return 2;
        }
        return 1;
    }

    public void LanjutKeGameplay2()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PutarSuaraKlik();

        if (string.IsNullOrWhiteSpace(namaSceneGame2))
        {
            Debug.LogWarning("[Level4Game1Manager] namaSceneGame2 masih kosong! Isi nama scene Gameplay 2 di Inspector.");
            return;
        }

        string sceneTujuan = namaSceneGame2.Trim();
        if (!Application.CanStreamedLevelBeLoaded(sceneTujuan))
        {
            Debug.LogWarning($"[Level4Game1Manager] Scene '{sceneTujuan}' belum ditambahkan ke Build Settings!");
            return;
        }

        SceneLoader.LoadWithLoading(sceneTujuan);
    }

    // =====================================================
    // PENALTI & INTEGRASI GAMEMANAGER
    // =====================================================

    public void TriggerPenalty(string pesan = null)
    {
        if (IsGameSelesai())
            return;

        if (Time.unscaledTime - waktuPenaltiTerakhir < cooldownPenalti)
            return;

        waktuPenaltiTerakhir = Time.unscaledTime;

        if (!string.IsNullOrWhiteSpace(pesan))
        {
            Debug.LogWarning("[Level4Game1Manager] Penalti: " + pesan);
        }

        if (gameManager != null)
        {
            if (penguranganSkorPenalti > 0)
            {
                gameManager.KurangiSkor(penguranganSkorPenalti);
            }

            gameManager.TampilkanEkspresiNangis();
            gameManager.KurangNyawa();

            if (gameManager.gameSelesai)
            {
                CloseAllPopups();
                StopSpongeScrub();
                ResetSemuaBusaSabun();
                ResetLabelBotol();
                MatikanSemuaEfekKilau();
                MatikanSemuaPreviewMeja();
            }
        }

        JalankanEfekKedipMerah();
    }

    private void BeriHadiahLangkahBenar(int poin)
    {
        if (gameManager == null || gameManager.gameSelesai)
            return;

        int sisaKapasitas = Mathf.Max(0, skorMaksimalGame1 - gameManager.skor);
        int poinAktual = Mathf.Min(poin, sisaKapasitas);

        if (poinAktual > 0)
        {
            gameManager.TambahSkor(poinAktual);
        }

        gameManager.TampilkanEkspresiHore();
    }

    private void ResetIdleKarakter()
    {
        if (gameManager != null && !gameManager.gameSelesai)
        {
            gameManager.SelesaiSentuhSampah();
        }
    }

    private bool IsGameSelesai()
    {
        return (gameManager != null && gameManager.gameSelesai) || langkahSaatIni == LangkahKerajinan.Selesai;
    }

    private bool BisaAksiPemain()
    {
        return !IsGameSelesai() && !sedangProsesAnimasi && Time.timeScale > 0f;
    }

    // =====================================================
    // HELPER BANNER, WORKSPACE, & EFEK COROUTINE
    // =====================================================

    private void TampilkanBanner(GameObject bannerAktif)
    {
        SetObjekAktif(bannerLangkah1, false);
        SetObjekAktif(bannerLangkah2, false);
        SetObjekAktif(bannerLangkah3a, false);
        SetObjekAktif(bannerLangkah3b, false);
        SetObjekAktif(bannerLangkah4, false);

        SetObjekAktif(bannerAktif, true);
    }

    private void TampilkanSemuaItemPopupHiasan()
    {
        // Isi otomatis referensi item dari child setKelinci/setBeruang jika slot Inspector belum diisi
        itemPopupMataKelinci = CariItemPopupJikaKosong(itemPopupMataKelinci, setKelinci, "mata");
        itemPopupMulutKelinci = CariItemPopupJikaKosong(itemPopupMulutKelinci, setKelinci, "mulut");
        itemPopupTelingaKelinci = CariItemPopupJikaKosong(itemPopupTelingaKelinci, setKelinci, "telinga");
        itemPopupMataBeruang = CariItemPopupJikaKosong(itemPopupMataBeruang, setBeruang, "mata");
        itemPopupMulutBeruang = CariItemPopupJikaKosong(itemPopupMulutBeruang, setBeruang, "mulut");
        itemPopupTelingaBeruang = CariItemPopupJikaKosong(itemPopupTelingaBeruang, setBeruang, "telinga");

        SetObjekAktif(itemPopupMataKelinci, true);
        SetObjekAktif(itemPopupMulutKelinci, true);
        SetObjekAktif(itemPopupTelingaKelinci, true);
        SetObjekAktif(itemPopupMataBeruang, true);
        SetObjekAktif(itemPopupMulutBeruang, true);
        SetObjekAktif(itemPopupTelingaBeruang, true);

        AktifkanSemuaChildLangsung(setKelinci);
        AktifkanSemuaChildLangsung(setBeruang);
    }

    private GameObject CariItemPopupJikaKosong(GameObject slotSaatIni, GameObject container, string kataKunci)
    {
        if (slotSaatIni != null || container == null || string.IsNullOrEmpty(kataKunci))
            return slotSaatIni;

        Transform parentTr = container.transform;
        for (int i = 0; i < parentTr.childCount; i++)
        {
            Transform child = parentTr.GetChild(i);
            if (child != null && child.name.ToLowerInvariant().Contains(kataKunci))
            {
                return child.gameObject;
            }
        }

        return null;
    }

    private void AktifkanSemuaChildLangsung(GameObject container)
    {
        if (container == null) return;

        Transform parentTr = container.transform;
        for (int i = 0; i < parentTr.childCount; i++)
        {
            Transform child = parentTr.GetChild(i);
            if (child != null)
            {
                child.gameObject.SetActive(true);
            }
        }
    }

    private void SembunyikanItemPopupHiasan(string jenis, bool versiBeruang)
    {
        GameObject targetItem = null;
        if (jenis.Equals("Mata", System.StringComparison.OrdinalIgnoreCase))
        {
            targetItem = versiBeruang ? itemPopupMataBeruang : itemPopupMataKelinci;
        }
        else if (jenis.Equals("Mulut", System.StringComparison.OrdinalIgnoreCase))
        {
            targetItem = versiBeruang ? itemPopupMulutBeruang : itemPopupMulutKelinci;
        }
        else if (jenis.Equals("Telinga", System.StringComparison.OrdinalIgnoreCase))
        {
            targetItem = versiBeruang ? itemPopupTelingaBeruang : itemPopupTelingaKelinci;
        }

        if (targetItem != null)
        {
            targetItem.SetActive(false);
            return;
        }

        // Fallback otomatis: cari child di dalam setBeruang / setKelinci sesuai nama jenis bila slot Inspector belum diisi
        GameObject container = versiBeruang ? setBeruang : setKelinci;
        if (container == null) return;

        string kataKunci = jenis.ToLowerInvariant();
        Transform parentTr = container.transform;
        for (int i = 0; i < parentTr.childCount; i++)
        {
            Transform child = parentTr.GetChild(i);
            if (child == null) continue;

            if (child.name.ToLowerInvariant().Contains(kataKunci))
            {
                child.gameObject.SetActive(false);
                break;
            }
        }
    }

    private SetHiasan PetakanWarnaKeTema(string warna)
    {
        string w = NormalisasiWarna(warna);
        if (w == "coklat" || w == "kuning")
            return SetHiasan.Beruang;
        if (w == "pink" || w == "putih")
            return SetHiasan.Kelinci;
        return SetHiasan.None;
    }

    private void MatikanSemuaPreviewMeja()
    {
        SetObjekAktif(previewMejaBeruangCoklat, false);
        SetObjekAktif(previewMejaBeruangKuning, false);
        SetObjekAktif(previewMejaKelinciPink, false);
        SetObjekAktif(previewMejaKelinciPutih, false);
    }

    private void AktifkanPreviewMejaSesuaiWarna(string warna)
    {
        MatikanSemuaPreviewMeja();

        string w = NormalisasiWarna(warna);
        GameObject targetPreview = null;
        switch (w)
        {
            case "coklat": targetPreview = previewMejaBeruangCoklat; break;
            case "kuning": targetPreview = previewMejaBeruangKuning; break;
            case "pink": targetPreview = previewMejaKelinciPink; break;
            case "putih": targetPreview = previewMejaKelinciPutih; break;
        }

        if (targetPreview != null)
        {
            MatikanRaycastPadaEfek(targetPreview);
            targetPreview.SetActive(true);
        }
    }

    private string NormalisasiWarna(string warna)
    {
        if (string.IsNullOrWhiteSpace(warna)) return "";

        string w = warna.Trim().ToLower();
        if (w == "cokelat") return "coklat";
        if (w == "coklat" || w == "kuning" || w == "pink" || w == "putih")
        {
            return w;
        }

        return "";
    }

    private void MatikanSemuaKalengMeja()
    {
        SetObjekAktif(kalengMejaCoklat, false);
        SetObjekAktif(kalengMejaKuning, false);
        SetObjekAktif(kalengMejaPink, false);
        SetObjekAktif(kalengMejaPutih, false);
    }

    private void AktifkanKalengMeja(string warnaLower)
    {
        switch (warnaLower)
        {
            case "coklat":
                SetObjekAktif(kalengMejaCoklat, true);
                break;
            case "kuning":
                SetObjekAktif(kalengMejaKuning, true);
                break;
            case "pink":
                SetObjekAktif(kalengMejaPink, true);
                break;
            case "putih":
                SetObjekAktif(kalengMejaPutih, true);
                break;
        }
    }

    private GameObject DapatkanObjekBotolWarna(string warna)
    {
        string w = NormalisasiWarna(warna);
        switch (w)
        {
            case "coklat": return botolWarnaCoklat;
            case "kuning": return botolWarnaKuning;
            case "pink": return botolWarnaPink;
            case "putih": return botolWarnaPutih;
            default: return null;
        }
    }

    private void MatikanSemuaBotolWarna()
    {
        ResetAlphaDanMatikan(botolWarnaCoklat);
        ResetAlphaDanMatikan(botolWarnaKuning);
        ResetAlphaDanMatikan(botolWarnaPink);
        ResetAlphaDanMatikan(botolWarnaPutih);
    }

    private void ResetAlphaDanMatikan(GameObject botolObj)
    {
        if (botolObj == null) return;

        Image img = botolObj.GetComponent<Image>();
        if (img != null)
        {
            Color c = img.color;
            img.color = new Color(c.r, c.g, c.b, 1f);
        }

        botolObj.SetActive(false);
    }

    private void JalankanEfekKedipMerah()
    {
        if (redFlashOverlay == null) return;

        if (coroutineFlashMerah != null)
        {
            StopCoroutine(coroutineFlashMerah);
        }

        coroutineFlashMerah = StartCoroutine(CoroutineKedipMerah());
    }

    private IEnumerator CoroutineKedipMerah()
    {
        redFlashOverlay.gameObject.SetActive(true);
        redFlashOverlay.raycastTarget = false;

        Color dasar = redFlashOverlay.color;
        float setengahDurasi = Mathf.Max(0.05f, durasiFlashMerah * 0.5f);

        float t = 0f;
        while (t < setengahDurasi)
        {
            t += Time.unscaledDeltaTime;
            float a = Mathf.Lerp(0f, alphaMaksimalFlashMerah, Mathf.Clamp01(t / setengahDurasi));
            redFlashOverlay.color = new Color(dasar.r, dasar.g, dasar.b, a);
            yield return null;
        }

        t = 0f;
        while (t < setengahDurasi)
        {
            t += Time.unscaledDeltaTime;
            float a = Mathf.Lerp(alphaMaksimalFlashMerah, 0f, Mathf.Clamp01(t / setengahDurasi));
            redFlashOverlay.color = new Color(dasar.r, dasar.g, dasar.b, a);
            yield return null;
        }

        redFlashOverlay.color = new Color(dasar.r, dasar.g, dasar.b, 0f);
        redFlashOverlay.gameObject.SetActive(false);
        coroutineFlashMerah = null;
    }

    private void SetObjekAktif(GameObject obj, bool aktif)
    {
        if (obj != null)
        {
            obj.SetActive(aktif);
        }
    }
}
