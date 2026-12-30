using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Level4Game2Manager : MonoBehaviour
{
    public const string PREF_SKOR_GAME2 = "Level4_SkorGame2";

    public enum TahapCelengan
    {
        Cuci,
        PasangTutup,
        LubangiTutup,
        Cat,
        Lem,
        Hiasan,
        Koin,
        Selesai
    }

    public enum TemaCelengan
    {
        None,
        Kelinci,
        Kucing,
        Monster,
        Robot
    }

    [Header("1. Referensi GameManager, Workspace & 6 Banner")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private RectTransform workspaceDropArea;
    [SerializeField] private GameObject bannerLangkah1;
    [SerializeField] private GameObject bannerLangkah2a;
    [SerializeField] private GameObject bannerLangkah2b;
    [SerializeField] private GameObject bannerLangkah3a;
    [SerializeField] private GameObject bannerLangkah3b;
    [SerializeField] private GameObject bannerLangkah4;
    [SerializeField] private Image redFlashOverlay;

    [Header("2. Storage Bar & Pop-up Drawer")]
    [SerializeField] private Button btnStorageAlat;
    [SerializeField] private Button btnStorageCat;
    [SerializeField] private Button btnStorageKuas;
    [SerializeField] private Button btnStorageHiasan;
    [SerializeField] private Button[] btnClosePopups = new Button[4];
    [SerializeField] private GameObject popupAlat;
    [SerializeField] private GameObject popupCat;
    [SerializeField] private GameObject popupKuas;
    [SerializeField] private GameObject popupHiasan;

    [Header("2b. Navigasi Sub-Menu di Dalam Popup_Hiasan")]
    [SerializeField] private bool kunciSetHiasanLainSetelahCat = true;
    [SerializeField] private Color warnaTombolSetTerkunci = new Color(0.86f, 0.86f, 0.86f, 0.90f);
    [SerializeField] private Button btnPilihKelinci;
    [SerializeField] private Button btnPilihKucing;
    [SerializeField] private Button btnPilihMonster;
    [SerializeField] private Button btnPilihRobot;
    [SerializeField] private Button btnKembaliSet;
    [SerializeField] private GameObject setKelinci;
    [SerializeField] private GameObject setKucing;
    [SerializeField] private GameObject setMonster;
    [SerializeField] private GameObject setRobot;

    [Header("3a. Workspace - Kaleng & Tutup")]
    [SerializeField] private GameObject kalengKotor;
    [SerializeField] private GameObject labelKaleng;
    [SerializeField] private GameObject nodaGroup;
    [SerializeField] private GameObject kalengPolos;
    [SerializeField] private GameObject tutupSlot;
    [SerializeField] private GameObject tutupPolos;
    [SerializeField] private GameObject tutupGarisPotong;
    [SerializeField] private GameObject tutupBerlubang;

    [Header("3b. Workspace - Kaleng Warna & Cat di Meja")]
    [SerializeField] private GameObject kalengWarnaBiru;
    [SerializeField] private GameObject kalengWarnaHijau;
    [SerializeField] private GameObject kalengWarnaOranye;
    [SerializeField] private GameObject kalengWarnaPink;
    [SerializeField] private GameObject catMejaBiru;
    [SerializeField] private GameObject catMejaHijau;
    [SerializeField] private GameObject catMejaOranye;
    [SerializeField] private GameObject catMejaPink;
    [SerializeField] private GameObject previewMejaBiru;
    [SerializeField] private GameObject previewMejaHijau;
    [SerializeField] private GameObject previewMejaOranye;
    [SerializeField] private GameObject previewMejaPink;

    [Header("3c. Workspace - Hiasan Terpasang: Kelinci (Pink - 9 Item, Bonus 0)")]
    [SerializeField] private GameObject kelinciTelingaTerpasang;
    [SerializeField] private GameObject kelinciWajahTerpasang;
    [SerializeField] private GameObject kelinciPitaTerpasang;
    [SerializeField] private GameObject kelinciStikerWortelTerpasang;
    [SerializeField] private GameObject kelinciStikerBungaTerpasang;
    [SerializeField] private GameObject kelinciStikerHatiTerpasang;
    [Tooltip("3 slot: Bintang, Bintang (1), Bintang (2)")]
    [SerializeField] private GameObject[] kelinciStikerBintangTerpasang = new GameObject[3];

    [Header("3d. Workspace - Hiasan Terpasang: Kucing (Oranye - 7 Item, Bonus +20)")]
    [SerializeField] private GameObject kucingTelingaTerpasang;
    [SerializeField] private GameObject kucingWajahTerpasang;
    [SerializeField] private GameObject kucingBandanaTerpasang;
    [Tooltip("2 slot: Paw, Paw (1)")]
    [SerializeField] private GameObject[] kucingStikerPawTerpasang = new GameObject[2];
    [SerializeField] private GameObject kucingStikerPetirTerpasang;
    [SerializeField] private GameObject kucingStikerBintangTerpasang;

    [Header("3e. Workspace - Hiasan Terpasang: Monster (Hijau - 6 Item, Bonus +30)")]
    [SerializeField] private GameObject monsterTandukTerpasang;
    [SerializeField] private GameObject monsterWajahTerpasang;
    [SerializeField] private GameObject monsterPitaTerpasang;
    [SerializeField] private GameObject monsterStikerPlanetTerpasang;
    [SerializeField] private GameObject monsterStikerUFOTerpasang;
    [SerializeField] private GameObject monsterStikerBintangJatuhTerpasang;

    [Header("3f. Workspace - Hiasan Terpasang: Robot (Biru - 7 Item, Bonus +20)")]
    [SerializeField] private GameObject robotAntenaTerpasang;
    [SerializeField] private GameObject robotMataVisorTerpasang;
    [SerializeField] private GameObject robotMulutTerpasang;
    [SerializeField] private GameObject robotPitaTerpasang;
    [SerializeField] private GameObject robotStikerGearTerpasang;
    [SerializeField] private GameObject robotStikerPetirTerpasang;
    [SerializeField] private GameObject robotStikerKunciPasTerpasang;

    [Header("3g. Workspace - Koin & Efek Visual")]
    [SerializeField] private GameObject areaKoin;
    [SerializeField] private GameObject koinMasuk;
    [SerializeField] private GameObject koinMasukKelinci;
    [SerializeField] private GameObject koinMasukKucing;
    [SerializeField] private GameObject koinMasukMonster;
    [SerializeField] private GameObject koinMasukRobot;
    [SerializeField] private GameObject efekBusaSabun;
    [SerializeField] private GameObject efekLem;
    [SerializeField] private GameObject efekKilau;

    [Header("4. Panel Menang (Panel_Transisi_Game3) & GameOverPanel")]
    [SerializeField] private GameObject panelTransisiGame3;
    [SerializeField] private Image[] bintangWinner = new Image[3];
    [SerializeField] private Color warnaBintangKuning = new Color(1f, 0.84f, 0f, 1f);
    [SerializeField] private Color warnaBintangKosong = new Color(0.75f, 0.75f, 0.75f, 1f);
    [SerializeField] private TMP_Text teksSkorWinner;
    [SerializeField] private TMP_Text teksSisaWaktuWinner;
    [SerializeField] private Button buttonReply;
    [SerializeField] private Button buttonHome;
    [SerializeField] private Button buttonMisiBerikutnya;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private string namaSceneBerikutnya = "Level4_Game3_WadahMBG";

    [Header("5. Pengaturan Skor, Bintang, Durasi & Gosok")]
    [SerializeField] private int skorMaksimalGame2 = 150;
    [SerializeField] private int batasBintang3 = 120;
    [SerializeField] private int batasBintang2 = 75;
    [SerializeField] private int penguranganSkorPenalti = 10;
    [SerializeField] private float cooldownPenalti = 0.6f;
    [SerializeField] private float durasiFadeNoda = 0.6f;
    [SerializeField] private float durasiFadeLabel = 1.0f;
    [SerializeField] private float durasiFadeBusa = 0.8f;
    [SerializeField] private float durasiGosokTanpaNoda = 1.0f;
    [SerializeField] private float radiusGosokTambahan = 65f;
    [SerializeField] private float radiusMunculBusa = 150f;
    [SerializeField] private float radiusCekNodaBusa = 80f;
    [SerializeField] private float durasiAnimasiCat = 0.8f;
    [SerializeField] private float durasiEfekKilau = 0.65f;
    [SerializeField] private float alphaMaksimalFlashMerah = 0.38f;
    [SerializeField] private float durasiFlashMerah = 0.35f;

    [Header("5b. Animasi Showcase Celengan (Opsional)")]
    [Tooltip("Catatan: jika scene sudah menyimpan nilai lama, sesuaikan langsung di Inspector.")]
    [SerializeField] private float skalaShowcaseAkhir = 1.38f;
    [SerializeField] private float durasiZoomShowcase = 0.95f;
    [SerializeField] private float durasiTahanShowcase = 2.6f;
    [Tooltip("Opsional. Jika kosong, otomatis memakai tengah Canvas + offsetTengahShowcase.")]
    [SerializeField] private RectTransform titikTengahShowcase;
    [Tooltip("Offset piksel UI dari pusat Canvas agar celengan tidak menabrak HUD atas.")]
    [SerializeField] private Vector2 offsetTengahShowcase = new Vector2(0f, -35f);
    [SerializeField] private AudioClip sfxCringShowcase;
    [SerializeField] private GameObject panelAlatUtama;

    [Header("6. Audio Efek (Opsional)")]
    [SerializeField] private AudioSource audioSourceEfek;
    [SerializeField] private AudioClip sfxBenar;
    [SerializeField] private AudioClip sfxSalah;
    [SerializeField] private AudioClip sfxMenang;
    [SerializeField] private AudioClip sfxKalah;
    [SerializeField] [Range(0f, 1f)] private float volumeEfek = 1f;
    [SerializeField] private AudioSource audioSourceGosok;
    [SerializeField] private AudioClip sfxGosokSabun;
    [SerializeField] [Range(0f, 1f)] private float volumeGosok = 0.8f;

    // Status internal gameplay
    private TahapCelengan tahapSaatIni = TahapCelengan.Cuci;
    private TemaCelengan temaTerpilih = TemaCelengan.None;
    private bool sedangProsesAnimasi = false;
    private int popupAktifIndex = -1;
    private string warnaCatTerpilih = "";

    // Status gosok Langkah 1 (Noda, Label_Kaleng & Efek_Busa_Sabun per titik dengan fade perlahan)
    private readonly List<Image> daftarNoda = new List<Image>();
    private float progresGosokTanpaNoda = 0f;
    private bool labelSudahLepas = false;
    private bool nodaSudahBersih = false;
    private bool sedangTransisiCuciKeTutup = false;

    // Cache visual Label_Kaleng agar memudar halus mengikuti hilangnya Noda
    private Image[] labelKalengImages;
    private Color[] warnaAsliLabelKalengImages;
    private CanvasGroup labelKalengCanvasGroup;
    private bool labelKalengSudahDicache = false;
    private float alphaLabelSaatIni = 1f;

    // Cache child bubble di dalam efekBusaSabun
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
    private bool busaSabunSudahDicache = false;
    private float timerEvaluasiBusa = 0f;

    // Status progres Hiasan
    private int jumlahHiasanTerpasang = 0;
    private int totalTargetHiasan = 0;
    private bool sudahPilihSetHiasan = false;

    // Cooldown & coroutine efek
    private float waktuPenaltiTerakhir = -10f;
    private float waktuDropTutupTerakhir = -10f;
    private float waktuDropLemTerakhir = -10f;
    private Coroutine coroutineKilau;
    private Coroutine coroutineFlashMerah;
    private Coroutine coroutineShowcase;

    // Data transform awal untuk showcase akhir celengan (agar aman di-reset)
    private struct TransformAwalShowcase
    {
        public Transform target;
        public Vector3 posisiAwal;
        public Vector3 skalaAwal;
    }

    private readonly List<TransformAwalShowcase> dataShowcaseAktif = new List<TransformAwalShowcase>();
    private bool efekKilauTransformTersimpan = false;
    private Vector3 posisiAwalEfekKilau = Vector3.zero;
    private Vector3 skalaAwalEfekKilau = Vector3.one;
    private Quaternion rotasiAwalEfekKilau = Quaternion.identity;
    private Graphic[] grafikEfekKilau;
    private float[] alphaAwalGrafikEfekKilau;
    private bool sudahLogBedaParentKilau = false;

    public TahapCelengan TahapSaatIni => tahapSaatIni;
    public TemaCelengan TemaTerpilih => temaTerpilih;

    private void Awake()
    {
        if (gameManager == null)
        {
            gameManager = GetComponent<GameManager>();
        }

        CacheBusaSabunJikaBelum();
    }

    private void Start()
    {
        Time.timeScale = 1f;

        if (gameManager == null)
        {
            gameManager = GameManager.instance != null
                ? GameManager.instance
                : FindFirstObjectByType<GameManager>();
        }

        if (gameManager != null)
        {
            if (gameOverPanel != null && gameManager.gameOverPanel == null)
            {
                gameManager.gameOverPanel = gameOverPanel;
            }

            if (!string.IsNullOrWhiteSpace(namaSceneBerikutnya))
            {
                gameManager.namaSceneKuis = namaSceneBerikutnya.Trim();
            }

            gameManager.MulaiGameManager();
        }
        else
        {
            Debug.LogWarning("[Level4Game2Manager] Komponen GameManager tidak ditemukan di scene!");
        }

        InisialisasiAudio();
        PasangListenerTombol();
        SiapkanKondisiAwal();
    }

    private void Update()
    {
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
            SetObjekAktif(efekLem, false);
            MatikanSemuaPreviewMeja();
            if (tahapSaatIni != TahapCelengan.Selesai)
            {
                MatikanSemuaKoinMasuk();
            }
            return;
        }

        if (tahapSaatIni == TahapCelengan.Cuci)
        {
            PerbaruiFadeLabelKaleng();

            if (AdaBusaSabunAktif())
            {
                timerEvaluasiBusa += Time.deltaTime;
                if (timerEvaluasiBusa >= 0.08f)
                {
                    timerEvaluasiBusa = 0f;
                    EvaluasiBusaPerTitik();
                }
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
    // INISIALISASI WORKSPACE, PANEL & LISTENER
    // =====================================================

    private void SiapkanKondisiAwal()
    {
        if (coroutineShowcase != null)
        {
            StopCoroutine(coroutineShowcase);
            coroutineShowcase = null;
        }

        if (coroutineKilau != null)
        {
            StopCoroutine(coroutineKilau);
            coroutineKilau = null;
        }

        SimpanTransformAwalEfekKilauJikaBelum();
        KembalikanTransformShowcase();

        tahapSaatIni = TahapCelengan.Cuci;
        temaTerpilih = TemaCelengan.None;
        sedangProsesAnimasi = false;
        sedangTransisiCuciKeTutup = false;
        warnaCatTerpilih = "";
        progresGosokTanpaNoda = 0f;
        nodaSudahBersih = false;
        timerEvaluasiBusa = 0f;
        jumlahHiasanTerpasang = 0;
        totalTargetHiasan = 0;
        sudahPilihSetHiasan = false;
        waktuPenaltiTerakhir = -10f;
        waktuDropTutupTerakhir = -10f;
        waktuDropLemTerakhir = -10f;

        CloseAllPopups();
        TampilkanMenuPilihSetHiasan();

        SetObjekAktif(panelTransisiGame3, false);
        SetObjekAktif(gameOverPanel, false);

        if (redFlashOverlay != null)
        {
            redFlashOverlay.raycastTarget = false;
            Color c = redFlashOverlay.color;
            redFlashOverlay.color = new Color(c.r, c.g, c.b, 0f);
            redFlashOverlay.gameObject.SetActive(false);
        }

        // Langkah 1: Kaleng kotor, Label_Kaleng (non-klik, raycast off) & Noda aktif; tahap berikutnya nonaktif
        SetObjekAktif(kalengKotor, true);
        ResetLabelKaleng();
        SetObjekAktif(nodaGroup, true);
        SiapkanDaftarNoda();

        SetObjekAktif(kalengPolos, false);
        SetObjekAktif(tutupSlot, false);
        SetObjekAktif(tutupPolos, false);
        SetObjekAktif(tutupGarisPotong, false);
        SetObjekAktif(tutupBerlubang, false);

        MatikanSemuaKalengWarna();
        MatikanSemuaCatMeja();
        MatikanSemuaPreviewMeja();
        MatikanSemuaHiasanTerpasang();

        SetObjekAktif(areaKoin, false);
        MatikanSemuaKoinMasuk();

        MatikanRaycastPadaEfek(efekBusaSabun);
        MatikanRaycastPadaEfek(efekLem);
        MatikanRaycastPadaEfek(efekKilau);
        PastikanKilauDiBelakang();
        MatikanRaycastPadaEfek(previewMejaBiru);
        MatikanRaycastPadaEfek(previewMejaHijau);
        MatikanRaycastPadaEfek(previewMejaOranye);
        MatikanRaycastPadaEfek(previewMejaPink);

        StopSpongeScrub();
        ResetSemuaBusaSabun();
        SetObjekAktif(efekLem, false);
        SetObjekAktif(efekKilau, false);
        SetObjekAktif(panelAlatUtama, true);

        TampilkanBanner(bannerLangkah1);
    }

    private void SiapkanDaftarNoda()
    {
        daftarNoda.Clear();
        if (nodaGroup == null) return;

        Image[] imgs = nodaGroup.GetComponentsInChildren<Image>(true);
        for (int i = 0; i < imgs.Length; i++)
        {
            Image img = imgs[i];
            if (img == null || img.gameObject == nodaGroup) continue;

            Color c = img.color;
            img.color = new Color(c.r, c.g, c.b, 1f);
            img.gameObject.SetActive(true);
            daftarNoda.Add(img);
        }
    }

    private void PasangListenerTombol()
    {
        // Storage bar (hanya pasang otomatis jika belum ada OnClick persistent di Inspector)
        PasangListenerJikaKosong(btnStorageAlat, () => TogglePopup(0));
        PasangListenerJikaKosong(btnStorageCat, () => TogglePopup(1));
        PasangListenerJikaKosong(btnStorageKuas, () => TogglePopup(2));
        PasangListenerJikaKosong(btnStorageHiasan, () => TogglePopup(3));

        // 4 tombol tutup pop-up (X)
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

        // Sub-menu pilih set di dalam Popup_Hiasan (tanpa wrapper)
        PasangListenerGanti(btnPilihKelinci, () => PilihSubMenuSetHiasan(TemaCelengan.Kelinci));
        PasangListenerGanti(btnPilihKucing, () => PilihSubMenuSetHiasan(TemaCelengan.Kucing));
        PasangListenerGanti(btnPilihMonster, () => PilihSubMenuSetHiasan(TemaCelengan.Monster));
        PasangListenerGanti(btnPilihRobot, () => PilihSubMenuSetHiasan(TemaCelengan.Robot));
        PasangListenerGanti(btnKembaliSet, KembaliKePilihSetHiasan);

        // Tombol Panel_Transisi_Game3
        PasangListenerJikaKosong(buttonReply, UlangiLevel);
        PasangListenerJikaKosong(buttonHome, KembaliKeMenuUtama);
        PasangListenerJikaKosong(buttonMisiBerikutnya, LanjutKeGame3);
    }

    private void PasangListenerJikaKosong(Button tombol, UnityEngine.Events.UnityAction aksi)
    {
        if (tombol == null || aksi == null) return;

        if (tombol.onClick.GetPersistentEventCount() == 0)
        {
            tombol.onClick.AddListener(aksi);
        }
    }

    private void PasangListenerGanti(Button tombol, UnityEngine.Events.UnityAction aksi)
    {
        if (tombol == null || aksi == null) return;

        if (tombol.onClick.GetPersistentEventCount() == 0)
        {
            tombol.onClick.RemoveAllListeners();
            tombol.onClick.AddListener(aksi);
        }
    }

    // =====================================================
    // SISTEM STORAGE BAR, POP-UP & SUB-MENU HIASAN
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

        // Wajib tekan tombol X dulu sebelum membuka pop-up lain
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

            // Pembukaan pertama tampilkan 4 tombol pilih set; setelah tema dipilih, langsung masuk ke Set_* aktif
            if (index == 3)
            {
                if (sudahPilihSetHiasan && temaTerpilih != TemaCelengan.None)
                {
                    TampilkanPanelSetHiasan(temaTerpilih);
                }
                else
                {
                    TampilkanMenuPilihSetHiasan();
                }
            }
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

    public void KembaliKePilihSetHiasan()
    {
        AudioManager.Instance?.PutarSuaraKlik();
        TampilkanMenuPilihSetHiasan();
    }

    public void TampilkanMenuPilihSetHiasan()
    {
        SetTombolAktif(btnPilihKelinci, true);
        SetTombolAktif(btnPilihKucing, true);
        SetTombolAktif(btnPilihMonster, true);
        SetTombolAktif(btnPilihRobot, true);

        PerbaruiVisualTombolSetHiasan();

        SetTombolAktif(btnKembaliSet, false);

        SetObjekAktif(setKelinci, false);
        SetObjekAktif(setKucing, false);
        SetObjekAktif(setMonster, false);
        SetObjekAktif(setRobot, false);
    }

    private void PerbaruiVisualTombolSetHiasan()
    {
        bool kunciAktif = kunciSetHiasanLainSetelahCat && temaTerpilih != TemaCelengan.None;
        AturStatusTombolSetHiasan(btnPilihKelinci, !kunciAktif || temaTerpilih == TemaCelengan.Kelinci);
        AturStatusTombolSetHiasan(btnPilihKucing, !kunciAktif || temaTerpilih == TemaCelengan.Kucing);
        AturStatusTombolSetHiasan(btnPilihMonster, !kunciAktif || temaTerpilih == TemaCelengan.Monster);
        AturStatusTombolSetHiasan(btnPilihRobot, !kunciAktif || temaTerpilih == TemaCelengan.Robot);
    }

    private void AturStatusTombolSetHiasan(Button tombol, bool aktifBisaDiklik)
    {
        if (tombol == null) return;

        // Jaga targetGraphic tetap putih agar tidak dobel gelap dengan disabledColor bawaan Unity
        Graphic target = tombol.targetGraphic != null ? tombol.targetGraphic : tombol.GetComponent<Image>();
        if (target != null)
        {
            target.color = Color.white;
        }

        ColorBlock cb = tombol.colors;
        cb.disabledColor = warnaTombolSetTerkunci;
        tombol.colors = cb;

        tombol.interactable = aktifBisaDiklik;
    }

    public void PilihSubMenuSetHiasan(TemaCelengan tema)
    {
        if (!BisaAksiPemain()) return;

        // Jika tombol tema lain dikunci setelah cat, abaikan kliknya
        if (kunciSetHiasanLainSetelahCat && temaTerpilih != TemaCelengan.None && tema != temaTerpilih)
            return;

        AudioManager.Instance?.PutarSuaraKlik();
        ResetIdleKarakter();

        if (tema != TemaCelengan.None && (temaTerpilih == TemaCelengan.None || tema == temaTerpilih))
        {
            sudahPilihSetHiasan = true;
        }

        // Klik tombol set mana pun tidak kena penalti; penalti hanya saat hiasan salah di-drop ke kaleng
        TampilkanPanelSetHiasan(tema);
    }

    private void TampilkanPanelSetHiasan(TemaCelengan tema)
    {
        SetTombolAktif(btnPilihKelinci, false);
        SetTombolAktif(btnPilihKucing, false);
        SetTombolAktif(btnPilihMonster, false);
        SetTombolAktif(btnPilihRobot, false);

        SetTombolAktif(btnKembaliSet, true);

        SetObjekAktif(setKelinci, tema == TemaCelengan.Kelinci);
        SetObjekAktif(setKucing, tema == TemaCelengan.Kucing);
        SetObjekAktif(setMonster, tema == TemaCelengan.Monster);
        SetObjekAktif(setRobot, tema == TemaCelengan.Robot);
    }

    // Overload string jika tombol sub-menu dipasang manual lewat OnClick Inspector
    public void PilihSubMenuSetHiasanByName(string namaSet)
    {
        if (string.IsNullOrWhiteSpace(namaSet)) return;

        string s = namaSet.Trim().ToLower();
        if (s == "kelinci") PilihSubMenuSetHiasan(TemaCelengan.Kelinci);
        else if (s == "kucing") PilihSubMenuSetHiasan(TemaCelengan.Kucing);
        else if (s == "monster") PilihSubMenuSetHiasan(TemaCelengan.Monster);
        else if (s == "robot") PilihSubMenuSetHiasan(TemaCelengan.Robot);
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

        // Cek juga areaKoin / tutupGarisPotong secara langsung jika sedang aktif
        if (tahapSaatIni == TahapCelengan.Koin && areaKoin != null && areaKoin.activeInHierarchy)
        {
            RectTransform rtKoin = areaKoin.GetComponent<RectTransform>();
            if (CekTitikDalamRect(rtKoin, screenPosition, cam))
                return true;
        }

        if (tahapSaatIni == TahapCelengan.LubangiTutup && tutupGarisPotong != null && tutupGarisPotong.activeInHierarchy)
        {
            RectTransform rtGaris = tutupGarisPotong.GetComponent<RectTransform>();
            if (CekTitikDalamRect(rtGaris, screenPosition, cam))
                return true;
        }

        // Area meja prakarya berbasis persentase layar (anti-gagal, di luar Storage Bar kanan & HUD atas)
        float normX = screenPosition.x / Screen.width;
        float normY = screenPosition.y / Screen.height;

        bool diAreaMeja = normX >= 0.15f && normX <= 0.80f && normY >= 0.08f && normY <= 0.85f;
        Debug.Log($"[Level4Game2Manager] IsOverWorkspace | norm=({normX:F2}, {normY:F2}) | hasil={diAreaMeja}");
        return diAreaMeja;
    }

    // =====================================================
    // LANGKAH 1: GOSOK NODA DENGAN SPONS (+10)
    // =====================================================

    public void HandleSpongeScrub(Vector2 screenPos, Camera cam)
    {
        if (IsGameSelesai() || sedangProsesAnimasi || Time.timeScale <= 0f || tahapSaatIni != TahapCelengan.Cuci)
        {
            StopSpongeScrub();
            return;
        }

        // Jika noda sudah bersih dan tinggal melepas Label_Kaleng, tidak perlu menggosok lagi (tanpa penalti)
        if (nodaSudahBersih)
        {
            StopSpongeScrub();
            return;
        }

        bool menyentuhKaleng = CekMenyentuhKalengKotor(screenPos, cam);
        if (!menyentuhKaleng)
        {
            StopSpongeScrub();
            return;
        }

        // Pastikan induk efekBusaSabun aktif di posisi aslinya, lalu munculkan induk/child bubble di area gosokan spons
        if (efekBusaSabun != null)
        {
            SetObjekAktif(efekBusaSabun, true);
            MunculkanBusaDiSekitarSpons(screenPos, cam);
        }

        // Putar audio gosok secara loop jika diisi
        if (sfxGosokSabun != null)
        {
            if (audioSourceGosok == null)
            {
                InisialisasiAudio();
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

        // Jika nodaGroup punya child Image aktif -> fade perlahan saat digosok; jika tidak -> pakai hitungan gosok
        if (daftarNoda.Count > 0)
        {
            float lajuFadeNoda = 1f / Mathf.Max(0.05f, durasiFadeNoda);
            int sisaNodaAktif = 0;

            for (int i = 0; i < daftarNoda.Count; i++)
            {
                Image noda = daftarNoda[i];
                if (noda == null || !noda.gameObject.activeSelf)
                    continue;

                if (CekDekatDenganRect(noda.rectTransform, screenPos, cam, radiusGosokTambahan))
                {
                    Color c = noda.color;
                    c.a = Mathf.MoveTowards(c.a, 0f, Time.deltaTime * lajuFadeNoda);

                    if (c.a <= 0.01f)
                    {
                        c.a = 0f;
                        noda.color = c;
                        noda.gameObject.SetActive(false);
                        continue;
                    }

                    noda.color = c;
                }

                if (noda.gameObject.activeSelf && noda.color.a > 0.01f)
                {
                    sisaNodaAktif++;
                }
            }

            if (sisaNodaAktif == 0)
            {
                TandaiNodaSudahBersih();
            }
            else
            {
                EvaluasiBusaPerTitik();
            }
        }
        else
        {
            progresGosokTanpaNoda = Mathf.MoveTowards(
                progresGosokTanpaNoda,
                1f,
                Time.deltaTime / Mathf.Max(0.25f, durasiGosokTanpaNoda));

            if (progresGosokTanpaNoda >= 0.999f)
            {
                TandaiNodaSudahBersih();
            }
        }
    }

    private void CacheLabelKalengJikaBelum()
    {
        if (labelKalengSudahDicache) return;
        labelKalengSudahDicache = true;
        labelKalengImages = null;
        warnaAsliLabelKalengImages = null;
        labelKalengCanvasGroup = null;

        if (labelKaleng == null) return;

        // Pastikan tidak ada handler klik aktif & tidak memblokir raycast gosokan Spons
        Button btnLabel = labelKaleng.GetComponent<Button>();
        if (btnLabel != null)
        {
            btnLabel.onClick.RemoveAllListeners();
            btnLabel.interactable = false;
            btnLabel.enabled = false;
        }

        MatikanRaycastPadaEfek(labelKaleng);

        labelKalengCanvasGroup = labelKaleng.GetComponent<CanvasGroup>();
        if (labelKalengCanvasGroup != null)
        {
            labelKalengCanvasGroup.blocksRaycasts = false;
            labelKalengCanvasGroup.interactable = false;
        }

        labelKalengImages = labelKaleng.GetComponentsInChildren<Image>(true);
        warnaAsliLabelKalengImages = new Color[labelKalengImages.Length];
        for (int i = 0; i < labelKalengImages.Length; i++)
        {
            if (labelKalengImages[i] != null)
            {
                Color c = labelKalengImages[i].color;
                warnaAsliLabelKalengImages[i] = new Color(c.r, c.g, c.b, c.a > 0.05f ? c.a : 1f);
            }
            else
            {
                warnaAsliLabelKalengImages[i] = Color.white;
            }
        }
    }

    private void ResetLabelKaleng()
    {
        CacheLabelKalengJikaBelum();

        if (labelKaleng == null)
        {
            labelSudahLepas = true;
            alphaLabelSaatIni = 0f;
            return;
        }

        MatikanRaycastPadaEfek(labelKaleng);
        labelKaleng.SetActive(true);
        alphaLabelSaatIni = 1f;
        labelSudahLepas = false;

        if (labelKalengCanvasGroup != null)
        {
            labelKalengCanvasGroup.alpha = 1f;
            labelKalengCanvasGroup.blocksRaycasts = false;
            labelKalengCanvasGroup.interactable = false;
        }

        if (labelKalengImages != null && warnaAsliLabelKalengImages != null)
        {
            int count = Mathf.Min(labelKalengImages.Length, warnaAsliLabelKalengImages.Length);
            for (int i = 0; i < count; i++)
            {
                if (labelKalengImages[i] != null)
                {
                    Color c = warnaAsliLabelKalengImages[i];
                    c.a = 1f;
                    labelKalengImages[i].color = c;
                }
            }
        }
    }

    private float HitungRasioNodaHilang()
    {
        if (nodaSudahBersih) return 1f;

        if (daftarNoda.Count > 0)
        {
            float totalHilang = 0f;
            for (int i = 0; i < daftarNoda.Count; i++)
            {
                Image noda = daftarNoda[i];
                if (noda == null || !noda.gameObject.activeSelf)
                {
                    totalHilang += 1f;
                }
                else
                {
                    totalHilang += 1f - Mathf.Clamp01(noda.color.a);
                }
            }

            return Mathf.Clamp01(totalHilang / daftarNoda.Count);
        }

        return Mathf.Clamp01(progresGosokTanpaNoda);
    }

    private void PerbaruiFadeLabelKaleng()
    {
        if (labelSudahLepas || sedangTransisiCuciKeTutup)
            return;

        if (labelKaleng == null)
        {
            labelSudahLepas = true;
            CekTahapBersihSelesai();
            return;
        }

        float rasioNoda = HitungRasioNodaHilang();
        float targetAlpha = nodaSudahBersih ? 0f : Mathf.Clamp01(1f - rasioNoda);
        float lajuFadeLabel = 1f / Mathf.Max(0.05f, durasiFadeLabel);

        alphaLabelSaatIni = Mathf.MoveTowards(alphaLabelSaatIni, targetAlpha, Time.deltaTime * lajuFadeLabel);

        if (labelKalengCanvasGroup != null)
        {
            labelKalengCanvasGroup.alpha = alphaLabelSaatIni;
        }
        else if (labelKalengImages != null && warnaAsliLabelKalengImages != null)
        {
            int count = Mathf.Min(labelKalengImages.Length, warnaAsliLabelKalengImages.Length);
            for (int i = 0; i < count; i++)
            {
                if (labelKalengImages[i] != null)
                {
                    Color c = warnaAsliLabelKalengImages[i];
                    c.a = warnaAsliLabelKalengImages[i].a * alphaLabelSaatIni;
                    labelKalengImages[i].color = c;
                }
            }
        }

        if (alphaLabelSaatIni <= 0.01f && targetAlpha <= 0.01f)
        {
            alphaLabelSaatIni = 0f;
            if (labelKalengCanvasGroup != null)
            {
                labelKalengCanvasGroup.alpha = 0f;
            }
            else if (labelKalengImages != null)
            {
                for (int i = 0; i < labelKalengImages.Length; i++)
                {
                    if (labelKalengImages[i] != null)
                    {
                        Color c = labelKalengImages[i].color;
                        c.a = 0f;
                        labelKalengImages[i].color = c;
                    }
                }
            }

            labelKaleng.SetActive(false);
            labelSudahLepas = true;
            Debug.Log("[Level4Game2Manager] Label_Kaleng selesai memudar & nonaktif!");
            CekTahapBersihSelesai();
        }
    }

    private void TandaiNodaSudahBersih()
    {
        if (nodaSudahBersih || tahapSaatIni != TahapCelengan.Cuci || IsGameSelesai())
            return;

        nodaSudahBersih = true;
        StopSpongeScrub();
        SetObjekAktif(nodaGroup, false);

        // Mulai fade-out halus pada setiap busa aktif karena sisa noda di semua titik kini 0
        EvaluasiBusaPerTitik();
        Debug.Log($"[Level4Game2Manager] Semua Noda bersih! (labelSudahLepas={labelSudahLepas}, sisaBusaAktif={AdaBusaAktifAtauFadeOut()})");
        CekTahapBersihSelesai();
    }

    private void CekTahapBersihSelesai()
    {
        if (tahapSaatIni != TahapCelengan.Cuci || IsGameSelesai() || sedangTransisiCuciKeTutup)
            return;

        // Transisi ke Kaleng_Polos baru berjalan SEKALI setelah Noda, Label_Kaleng, dan semua Efek_Busa_Sabun selesai
        if (!nodaSudahBersih || !labelSudahLepas || AdaBusaAktifAtauFadeOut())
            return;

        sedangTransisiCuciKeTutup = true;
        StopSpongeScrub();
        PaksaMatikanSemuaBusa();

        SetObjekAktif(labelKaleng, false);
        SetObjekAktif(nodaGroup, false);
        SetObjekAktif(kalengKotor, false);
        SetObjekAktif(kalengPolos, true);

        TampilkanEfekKilauSebentar();
        BeriHadiahLangkahBenar(10);

        tahapSaatIni = TahapCelengan.PasangTutup;
        TampilkanBanner(bannerLangkah2a);

        Debug.Log("[Level4Game2Manager] Kaleng bersih (Noda, Label & semua Busa selesai memudar)! Lanjut ke Langkah 2a (Pasang Tutup).");
    }

    public void StopSpongeScrub()
    {
        if (audioSourceGosok != null && audioSourceGosok.isPlaying)
        {
            audioSourceGosok.Stop();
        }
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
            Color cp = parentBusaImage.color;
            warnaAsliParentBusa = new Color(cp.r, cp.g, cp.b, cp.a > 0.05f ? cp.a : 1f);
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
                if (imgs[j] != null)
                {
                    Color ci = imgs[j].color;
                    warnaAsli[j] = new Color(ci.r, ci.g, ci.b, ci.a > 0.05f ? ci.a : 1f);
                }
                else
                {
                    warnaAsli[j] = Color.white;
                }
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

    private bool AdaBusaAktifAtauFadeOut()
    {
        if (parentBusaSedangFadeOut || (parentBusaImage != null && parentBusaImage.enabled))
            return true;

        for (int i = 0; i < daftarBusaSabun.Count; i++)
        {
            DataBusaSabun item = daftarBusaSabun[i];
            if (item != null && (item.sedangFadeOut || (item.obj != null && item.obj.activeSelf)))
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

        for (int i = 0; i < daftarBusaSabun.Count; i++)
        {
            DataBusaSabun item = daftarBusaSabun[i];
            if (item == null) continue;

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

    private float HitungAlphaEfektifNoda(Image noda)
    {
        if (noda == null) return 0f;

        float alpha = noda.color.a;
        Transform cur = noda.transform;
        Transform batas = nodaGroup != null ? nodaGroup.transform.parent : null;
        while (cur != null && cur != batas)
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
        return noda != null && noda.gameObject.activeInHierarchy && HitungAlphaEfektifNoda(noda) > 0.01f;
    }

    private int HitungSisaNodaDiSekitar(Vector2 posisiBusaLokal, float radius, Transform refSpace)
    {
        if (nodaSudahBersih || nodaGroup == null || daftarNoda.Count == 0)
            return 0;

        float batasJarak = Mathf.Max(0f, radius);
        int jumlah = 0;

        for (int i = 0; i < daftarNoda.Count; i++)
        {
            Image noda = daftarNoda[i];
            if (!ApakahNodaMasihAktif(noda))
                continue;

            Vector2 posisiNodaLokal = DapatkanPosisiLokalReferensi(noda.rectTransform, noda.transform, refSpace);
            if (Vector2.Distance(posisiBusaLokal, posisiNodaLokal) <= batasJarak)
            {
                jumlah++;
            }
        }

        return jumlah;
    }

    private bool AdaNodaAktifDiSekitar(Vector2 posisiBusaLokal, float radius, Transform refSpace)
    {
        return HitungSisaNodaDiSekitar(posisiBusaLokal, radius, refSpace) > 0;
    }

    private void MunculkanBusaDiSekitarSpons(Vector2 screenPos, Camera eventCamera)
    {
        if (efekBusaSabun == null) return;
        if (parentBusaImage == null && daftarBusaSabun.Count == 0) return;

        Camera camBusa = DapatkanKameraScreenSpace(efekBusaSabun.transform, eventCamera);
        Transform refSpace = DapatkanRuangReferensiBusa();
        float radiusMuncul = Mathf.Max(0f, radiusMunculBusa);
        float radiusNoda = Mathf.Max(0f, radiusCekNodaBusa);
        bool pakaiCekNoda = nodaGroup != null && daftarNoda.Count > 0;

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

        // Cek semua direct child bubble di dalam efekBusaSabun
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

    private void EvaluasiBusaPerTitik()
    {
        if (efekBusaSabun == null) return;

        Transform refSpace = DapatkanRuangReferensiBusa();
        float radiusNoda = Mathf.Max(0f, radiusCekNodaBusa);
        bool pakaiCekNoda = nodaGroup != null && daftarNoda.Count > 0;

        // 1. Evaluasi Image pada GameObject induk efekBusaSabun
        if (parentBusaImage != null && parentBusaImage.enabled)
        {
            Vector2 parentLokalPos = DapatkanPosisiLokalReferensi(parentBusaRect, efekBusaSabun.transform, refSpace);
            int sisaNodaTitik = nodaSudahBersih ? 0 : (pakaiCekNoda ? HitungSisaNodaDiSekitar(parentLokalPos, radiusNoda, refSpace) : 1);

            if (sisaNodaTitik >= 1)
            {
                if (parentBusaSedangFadeOut)
                {
                    if (coroutineParentBusa != null)
                    {
                        StopCoroutine(coroutineParentBusa);
                        coroutineParentBusa = null;
                    }
                    parentBusaSedangFadeOut = false;
                    parentBusaImage.color = warnaAsliParentBusa;
                }
            }
            else if (!parentBusaSedangFadeOut)
            {
                if (coroutineParentBusa != null)
                {
                    StopCoroutine(coroutineParentBusa);
                    coroutineParentBusa = null;
                }
                parentBusaSedangFadeOut = true;
                coroutineParentBusa = StartCoroutine(CoroutineFadeOutParentBusa());
            }
        }

        // 2. Evaluasi setiap direct child Efek_Busa_Sabun per titik sesuai radius-nya
        for (int i = 0; i < daftarBusaSabun.Count; i++)
        {
            DataBusaSabun item = daftarBusaSabun[i];
            if (item == null || item.obj == null || !item.obj.activeSelf)
                continue;

            Vector2 childLokalPos = DapatkanPosisiLokalReferensi(item.rect, item.transform, refSpace);
            int sisaNodaTitik = nodaSudahBersih ? 0 : (pakaiCekNoda ? HitungSisaNodaDiSekitar(childLokalPos, radiusNoda, refSpace) : 1);

            if (sisaNodaTitik >= 1)
            {
                if (item.sedangFadeOut)
                {
                    if (item.coroutineAktif != null)
                    {
                        StopCoroutine(item.coroutineAktif);
                        item.coroutineAktif = null;
                    }
                    item.sedangFadeOut = false;
                    PulihkanVisualBusa(item);
                }
            }
            else if (!item.sedangFadeOut)
            {
                if (item.coroutineAktif != null)
                {
                    StopCoroutine(item.coroutineAktif);
                    item.coroutineAktif = null;
                }
                item.sedangFadeOut = true;
                item.coroutineAktif = StartCoroutine(CoroutineFadeOutChildBusa(item));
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

    private IEnumerator CoroutineFadeOutParentBusa()
    {
        if (parentBusaImage == null)
        {
            parentBusaSedangFadeOut = false;
            coroutineParentBusa = null;
            yield break;
        }

        float durasi = Mathf.Max(0.05f, durasiFadeBusa);
        float alphaMulai = parentBusaImage.color.a;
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
            c.a = Mathf.Lerp(alphaMulai, 0f, t);
            parentBusaImage.color = c;

            if (c.a <= 0.01f)
                break;

            yield return null;
        }

        if (parentBusaImage != null)
        {
            parentBusaImage.enabled = false;
            parentBusaImage.color = warnaAsliParentBusa;
        }

        parentBusaSedangFadeOut = false;
        coroutineParentBusa = null;
        CekTahapBersihSelesai();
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

    private IEnumerator CoroutineFadeOutChildBusa(DataBusaSabun item)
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

        if (item.transform != null)
        {
            item.transform.localScale = item.skalaAsli;
        }

        float durasi = Mathf.Max(0.05f, durasiFadeBusa);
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
            float maxAlpha = 0f;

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
                    if (c.a > maxAlpha)
                    {
                        maxAlpha = c.a;
                    }
                }
            }

            if (maxAlpha <= 0.01f)
                break;

            yield return null;
        }

        if (item.obj != null)
        {
            item.obj.SetActive(false);
        }

        PulihkanVisualBusa(item);
        item.sedangFadeOut = false;
        item.coroutineAktif = null;
        CekTahapBersihSelesai();
    }

    private void PaksaMatikanSemuaBusa()
    {
        if (efekBusaSabun == null) return;

        HentikanSemuaCoroutineBusa();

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

    private bool CekMenyentuhKalengKotor(Vector2 screenPos, Camera cam)
    {
        if (kalengKotor != null && kalengKotor.activeInHierarchy)
        {
            RectTransform rtKaleng = kalengKotor.GetComponent<RectTransform>();
            if (CekTitikDalamRect(rtKaleng, screenPos, cam))
                return true;
        }

        if (nodaGroup != null && nodaGroup.activeInHierarchy)
        {
            RectTransform rtNoda = nodaGroup.GetComponent<RectTransform>();
            if (CekTitikDalamRect(rtNoda, screenPos, cam))
                return true;
        }

        for (int i = 0; i < daftarNoda.Count; i++)
        {
            Image noda = daftarNoda[i];
            if (noda != null && noda.gameObject.activeInHierarchy &&
                CekDekatDenganRect(noda.rectTransform, screenPos, cam, radiusGosokTambahan))
            {
                return true;
            }
        }

        return IsOverWorkspace(screenPos, cam);
    }

    // =====================================================
    // PEMROSESAN DROP ITEM (SEMUA LANGKAH)
    // =====================================================

    public void HandleItemDropped(string itemID, GameObject draggedItemObj = null)
    {
        Debug.Log($"[Level4Game2Manager] HandleItemDropped | itemID: '{itemID}' | tahap: {tahapSaatIni} | cat: '{warnaCatTerpilih}' | tema: {temaTerpilih}");

        if (!BisaAksiPemain())
            return;

        if (string.IsNullOrWhiteSpace(itemID))
        {
            TriggerPenalty("Item tidak valid.");
            return;
        }

        string id = itemID.Trim();

        // 1. Spons (hanya untuk Cuci; jika di-drop saat tahap lain -> penalti)
        if (id.Equals("Spons", System.StringComparison.OrdinalIgnoreCase) ||
            id.Equals("Spons_Sabun", System.StringComparison.OrdinalIgnoreCase))
        {
            if (tahapSaatIni != TahapCelengan.Cuci)
            {
                TriggerPenalty("Kaleng sudah bersih!");
            }
            return;
        }

        // 2a. Pasang Tutup
        if (id.Equals("Item_Tutup", System.StringComparison.OrdinalIgnoreCase) ||
            id.Equals("Tutup", System.StringComparison.OrdinalIgnoreCase))
        {
            ProsesPasangTutup();
            return;
        }

        // 2b. Lubangi Tutup (Gunting)
        if (id.Equals("Gunting", System.StringComparison.OrdinalIgnoreCase))
        {
            ProsesLubangiTutup();
            return;
        }

        // 3a. Cat (Cat_Biru / Cat_Hijau / Cat_Oranye / Cat_Pink)
        if (id.StartsWith("Cat_", System.StringComparison.OrdinalIgnoreCase))
        {
            string warnaCat = id.Substring("Cat_".Length).Trim().ToLower();
            PilihCat(warnaCat);
            return;
        }

        // 3a. Kuas (Kuas_Biru / Kuas_Hijau / Kuas_Oranye / Kuas_Pink)
        if (id.StartsWith("Kuas_", System.StringComparison.OrdinalIgnoreCase))
        {
            string warnaKuas = id.Substring("Kuas_".Length).Trim().ToLower();
            PilihKuas(warnaKuas);
            return;
        }

        // 3b. Lem
        if (id.Equals("Lem", System.StringComparison.OrdinalIgnoreCase))
        {
            ProsesOlesLem();
            return;
        }

        // 3b. Hiasan ber-prefix tema (Kelinci_*, Kucing_*, Monster_*, Robot_*)
        if (id.StartsWith("Kelinci_", System.StringComparison.OrdinalIgnoreCase) ||
            id.StartsWith("Kucing_", System.StringComparison.OrdinalIgnoreCase) ||
            id.StartsWith("Monster_", System.StringComparison.OrdinalIgnoreCase) ||
            id.StartsWith("Robot_", System.StringComparison.OrdinalIgnoreCase))
        {
            ProsesPasangHiasan(id, draggedItemObj);
            return;
        }

        // 4. Koin
        if (id.Equals("Item_Koin", System.StringComparison.OrdinalIgnoreCase) ||
            id.Equals("Koin", System.StringComparison.OrdinalIgnoreCase))
        {
            ProsesMasukkanKoin(draggedItemObj);
            return;
        }

        Debug.LogWarning("[Level4Game2Manager] itemID tidak dikenali: " + itemID);
        TriggerPenalty("Alat tidak sesuai langkah!");
    }

    // --- LANGKAH 2a: PASANG TUTUP (+10) ---
    private void ProsesPasangTutup()
    {
        if (tahapSaatIni != TahapCelengan.PasangTutup)
        {
            // Cegah double-trigger pada frame/momen yang sama setelah drop valid
            if (Time.unscaledTime - waktuDropTutupTerakhir < 0.15f)
                return;

            TriggerPenalty(tahapSaatIni > TahapCelengan.PasangTutup
                ? "Tutup sudah terpasang! Tidak perlu pasang tutup lagi."
                : "Belum saatnya memasang tutup!");
            return;
        }

        waktuDropTutupTerakhir = Time.unscaledTime;
        tahapSaatIni = TahapCelengan.LubangiTutup;

        CloseAllPopups();
        ResetIdleKarakter();

        SetObjekAktif(tutupSlot, true);
        SetObjekAktif(tutupPolos, false);
        SetObjekAktif(tutupGarisPotong, true);
        SetObjekAktif(tutupBerlubang, false);

        // Item_Tutup tetap aktif di Popup_Alat; drop ulang di tahap lain akan terkena penalti
        TampilkanEfekKilauSebentar();
        BeriHadiahLangkahBenar(10);

        TampilkanBanner(bannerLangkah2b);

        Debug.Log("[Level4Game2Manager] Tutup terpasang! Lanjut ke Langkah 2b (Lubangi Tutup).");
    }

    // --- LANGKAH 2b: LUBANGI TUTUP DENGAN GUNTING (+10) ---
    private void ProsesLubangiTutup()
    {
        if (tahapSaatIni != TahapCelengan.LubangiTutup)
        {
            TriggerPenalty("Belum saatnya memakai gunting!");
            return;
        }

        CloseAllPopups();
        ResetIdleKarakter();

        SetObjekAktif(tutupGarisPotong, false);
        SetObjekAktif(tutupBerlubang, true);

        TampilkanEfekKilauSebentar();
        BeriHadiahLangkahBenar(10);

        tahapSaatIni = TahapCelengan.Cat;
        warnaCatTerpilih = "";
        TampilkanBanner(bannerLangkah3a);

        Debug.Log("[Level4Game2Manager] Tutup sudah dilubangi! Lanjut ke Langkah 3a (Cat & Kuas).");
    }

    // --- LANGKAH 3a: PILIH CAT & COCOKKAN KUAS (+10) ---
    public void PilihCat(string warna)
    {
        if (!BisaAksiPemain()) return;

        if (tahapSaatIni != TahapCelengan.Cat)
        {
            TriggerPenalty("Belum saatnya memilih cat!");
            return;
        }

        string warnaValid = NormalisasiWarnaCat(warna);
        if (string.IsNullOrEmpty(warnaValid))
        {
            TriggerPenalty("Warna cat tidak valid!");
            return;
        }

        // Bebas ganti warna cat & preview contoh di meja sebelum dikuas
        MatikanSemuaCatMeja();
        AktifkanCatMeja(warnaValid);
        MatikanSemuaPreviewMeja();
        AktifkanPreviewMeja(warnaValid);
        warnaCatTerpilih = warnaValid;
        sudahPilihSetHiasan = false;

        CloseAllPopups();
        ResetIdleKarakter();
        Debug.Log($"[Level4Game2Manager] Cat di meja: {warnaCatTerpilih}");
    }

    public void PilihKuas(string warna)
    {
        if (!BisaAksiPemain()) return;

        if (tahapSaatIni != TahapCelengan.Cat)
        {
            TriggerPenalty("Belum saatnya mengecat!");
            return;
        }

        if (string.IsNullOrEmpty(warnaCatTerpilih))
        {
            TriggerPenalty("Pilih dan letakkan cat di meja dulu!");
            return;
        }

        string warnaKuasValid = NormalisasiWarnaCat(warna);
        if (string.IsNullOrEmpty(warnaKuasValid) || warnaKuasValid != warnaCatTerpilih)
        {
            TriggerPenalty($"Warna kuas tidak cocok! Gunakan kuas {warnaCatTerpilih}.");
            return;
        }

        StartCoroutine(CoroutineMengecatKaleng(warnaCatTerpilih));
    }

    private IEnumerator CoroutineMengecatKaleng(string warnaTerpilih)
    {
        sedangProsesAnimasi = true;
        CloseAllPopups();
        ResetIdleKarakter();

        // Kunci tema berdasarkan warna: Biru->Robot, Hijau->Monster, Oranye->Kucing, Pink->Kelinci
        temaTerpilih = PetakanWarnaKeTema(warnaTerpilih);
        totalTargetHiasan = DapatkanTargetJumlahHiasan(temaTerpilih);
        jumlahHiasanTerpasang = 0;
        sudahPilihSetHiasan = false;
        PerbaruiVisualTombolSetHiasan();

        MatikanSemuaKalengWarna();
        GameObject kalengTarget = DapatkanObjekKalengWarna(warnaTerpilih);
        Image imgTarget = kalengTarget != null ? kalengTarget.GetComponent<Image>() : null;

        if (kalengTarget != null)
        {
            if (imgTarget != null)
            {
                Color c = imgTarget.color;
                imgTarget.color = new Color(c.r, c.g, c.b, 0f);
            }

            kalengTarget.SetActive(true);
        }

        float durasi = Mathf.Max(0.1f, durasiAnimasiCat);
        float waktu = 0f;
        while (waktu < durasi)
        {
            waktu += Time.deltaTime;
            float alpha = Mathf.Clamp01(waktu / durasi);

            if (imgTarget != null)
            {
                Color c = imgTarget.color;
                imgTarget.color = new Color(c.r, c.g, c.b, alpha);
            }

            yield return null;
        }

        if (imgTarget != null)
        {
            Color c = imgTarget.color;
            imgTarget.color = new Color(c.r, c.g, c.b, 1f);
        }

        // WAJIB matikan kalengPolos & tutupSlot (karena sprite kalengWarna* sudah menyatu dengan tutup kuning)
        SetObjekAktif(kalengPolos, false);
        SetObjekAktif(tutupSlot, false);
        SetObjekAktif(tutupPolos, false);
        SetObjekAktif(tutupGarisPotong, false);
        SetObjekAktif(tutupBerlubang, false);
        MatikanSemuaCatMeja();

        if (IsGameSelesai())
        {
            sedangProsesAnimasi = false;
            yield break;
        }

        TampilkanEfekKilauSebentar();
        BeriHadiahLangkahBenar(10);

        tahapSaatIni = TahapCelengan.Lem;
        TampilkanBanner(bannerLangkah3b);

        sedangProsesAnimasi = false;
        Debug.Log($"[Level4Game2Manager] Kaleng dicat '{warnaTerpilih}' -> Tema terkunci: {temaTerpilih} (Target: {totalTargetHiasan} hiasan). Lanjut ke Lem.");
    }

    // --- LANGKAH 3b (BAGIAN 1): OLES LEM (+10) ---
    private void ProsesOlesLem()
    {
        if (tahapSaatIni != TahapCelengan.Lem)
        {
            // Cegah double-trigger pada frame/momen yang sama setelah drop valid
            if (Time.unscaledTime - waktuDropLemTerakhir < 0.15f)
                return;

            TriggerPenalty(tahapSaatIni > TahapCelengan.Lem
                ? "Lem sudah dioles! Tidak perlu lem lagi."
                : "Belum saatnya memakai lem!");
            return;
        }

        // Kunci perpindahan tahap lebih dulu agar 1x drop Lem hanya memberi +10 & pindah tahap sekali
        waktuDropLemTerakhir = Time.unscaledTime;
        tahapSaatIni = TahapCelengan.Hiasan;

        CloseAllPopups();
        ResetIdleKarakter();

        // Nyalakan efekLem dan biarkan tetap aktif sepanjang tahap Hiasan
        // Item Lem tetap aktif di Popup_Alat; drop ulang di tahap lain akan terkena penalti
        SetObjekAktif(efekLem, true);

        BeriHadiahLangkahBenar(10);

        Debug.Log($"[Level4Game2Manager] Lem selesai dioles! Lanjut pasang hiasan tema {temaTerpilih}.");
    }

    // --- LANGKAH 3b (BAGIAN 2): PASANG HIASAN SESUAI TEMA (+10/item + bonus set = 90) ---
    private void ProsesPasangHiasan(string itemID, GameObject draggedItemObj)
    {
        if (tahapSaatIni != TahapCelengan.Hiasan)
        {
            TriggerPenalty(tahapSaatIni == TahapCelengan.Lem
                ? "Oles lem dulu sebelum memasang hiasan!"
                : "Belum saatnya memasang hiasan!");
            return;
        }

        TemaCelengan temaItem = DeteksiTemaDariItemID(itemID);
        if (temaItem == TemaCelengan.None)
        {
            TriggerPenalty("Hiasan tidak dikenali!");
            return;
        }

        // Validasi wajib cocok dengan tema warna kaleng terpilih
        if (temaItem != temaTerpilih)
        {
            TriggerPenalty($"Hiasan tidak cocok! Pasang tema {DapatkanNamaTema(temaTerpilih)}.");
            return;
        }

        bool berhasilTerpasang = AktifkanSlotHiasan(itemID);
        if (!berhasilTerpasang)
        {
            // Slot sudah penuh/terpasang -> abaikan tanpa penalti & tanpa tambah skor
            return;
        }

        // Nonaktifkan item yang baru dipakai di Popup_Hiasan agar tidak bisa di-drag ulang
        SetObjekAktif(draggedItemObj, false);

        jumlahHiasanTerpasang++;
        ResetIdleKarakter();
        BeriHadiahLangkahBenar(10);

        Debug.Log($"[Level4Game2Manager] Hiasan '{itemID}' terpasang ({jumlahHiasanTerpasang}/{totalTargetHiasan}).");

        // Cek apakah seluruh set tema sudah lengkap
        if (jumlahHiasanTerpasang >= totalTargetHiasan)
        {
            int bonusSet = DapatkanBonusSet(temaTerpilih);
            if (bonusSet > 0)
            {
                TambahSkorKeGameManager(bonusSet);
            }

            CloseAllPopups();
            SetObjekAktif(efekLem, false);
            MatikanSemuaPreviewMeja();
            TampilkanEfekKilauSebentar();

            tahapSaatIni = TahapCelengan.Koin;
            SetObjekAktif(areaKoin, true);
            TampilkanBanner(bannerLangkah4);

            Debug.Log($"[Level4Game2Manager] Set {temaTerpilih} lengkap! Bonus +{bonusSet}. Lanjut ke Langkah 4 (Koin).");
        }
    }

    private bool AktifkanSlotHiasan(string itemID)
    {
        // --- KELINCI (9 item) ---
        if (itemID.Equals("Kelinci_Telinga", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(kelinciTelingaTerpasang);
        if (itemID.Equals("Kelinci_Wajah", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(kelinciWajahTerpasang);
        if (itemID.Equals("Kelinci_Pita", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(kelinciPitaTerpasang);
        if (itemID.Equals("Kelinci_Stiker_Wortel", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(kelinciStikerWortelTerpasang);
        if (itemID.Equals("Kelinci_Stiker_Bunga", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(kelinciStikerBungaTerpasang);
        if (itemID.Equals("Kelinci_Stiker_Hati", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(kelinciStikerHatiTerpasang);
        if (itemID.Equals("Kelinci_Stiker_Bintang", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotBerikutnya(kelinciStikerBintangTerpasang);

        // --- KUCING (7 item) ---
        if (itemID.Equals("Kucing_Telinga", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(kucingTelingaTerpasang);
        if (itemID.Equals("Kucing_Wajah", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(kucingWajahTerpasang);
        if (itemID.Equals("Kucing_Bandana", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(kucingBandanaTerpasang);
        if (itemID.Equals("Kucing_Stiker_Paw", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotBerikutnya(kucingStikerPawTerpasang);
        if (itemID.Equals("Kucing_Stiker_Petir", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(kucingStikerPetirTerpasang);
        if (itemID.Equals("Kucing_Stiker_Bintang", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(kucingStikerBintangTerpasang);

        // --- MONSTER (6 item) ---
        if (itemID.Equals("Monster_Tanduk", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(monsterTandukTerpasang);
        if (itemID.Equals("Monster_Wajah", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(monsterWajahTerpasang);
        if (itemID.Equals("Monster_Pita", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(monsterPitaTerpasang);
        if (itemID.Equals("Monster_Stiker_Planet", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(monsterStikerPlanetTerpasang);
        if (itemID.Equals("Monster_Stiker_UFO", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(monsterStikerUFOTerpasang);
        if (itemID.Equals("Monster_Stiker_BintangJatuh", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(monsterStikerBintangJatuhTerpasang);

        // --- ROBOT (7 item) ---
        if (itemID.Equals("Robot_Antena", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(robotAntenaTerpasang);
        if (itemID.Equals("Robot_Mata_Visor", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(robotMataVisorTerpasang);
        if (itemID.Equals("Robot_Mulut", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(robotMulutTerpasang);
        if (itemID.Equals("Robot_Pita", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(robotPitaTerpasang);
        if (itemID.Equals("Robot_Stiker_Gear", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(robotStikerGearTerpasang);
        if (itemID.Equals("Robot_Stiker_Petir", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(robotStikerPetirTerpasang);
        if (itemID.Equals("Robot_Stiker_KunciPas", System.StringComparison.OrdinalIgnoreCase))
            return AktifkanSlotTunggal(robotStikerKunciPasTerpasang);

        Debug.LogWarning("[Level4Game2Manager] Slot hiasan tidak ditemukan untuk itemID: " + itemID);
        return false;
    }

    private bool AktifkanSlotTunggal(GameObject slotObj)
    {
        if (slotObj == null || slotObj.activeSelf)
            return false;

        slotObj.SetActive(true);
        return true;
    }

    private bool AktifkanSlotBerikutnya(GameObject[] daftarSlot)
    {
        if (daftarSlot == null) return false;

        for (int i = 0; i < daftarSlot.Length; i++)
        {
            if (daftarSlot[i] != null && !daftarSlot[i].activeSelf)
            {
                daftarSlot[i].SetActive(true);
                return true;
            }
        }

        return false;
    }

    // --- LANGKAH 4: MASUKKAN KOIN (+10) & MENANG ---
    private void ProsesMasukkanKoin(GameObject draggedItemObj)
    {
        if (tahapSaatIni != TahapCelengan.Koin)
        {
            TriggerPenalty("Belum saatnya memasukkan koin!");
            return;
        }

        sedangProsesAnimasi = true;
        CloseAllPopups();
        StopSpongeScrub();

        if (gameManager != null)
        {
            gameManager.timerAktif = false;
        }

        SetObjekAktif(draggedItemObj, false);
        AktifkanKoinMasukSesuaiTema();
        BeriHadiahLangkahBenar(10);

        tahapSaatIni = TahapCelengan.Selesai;

        int skorAkhir = gameManager != null
            ? Mathf.Clamp(gameManager.skor, 0, skorMaksimalGame2)
            : 0;
        float sisaWaktuAkhir = gameManager != null ? Mathf.Max(0f, gameManager.sisaWaktu) : 0f;

        SimpanSkorGameplay2(skorAkhir);

        SetObjekAktif(bannerLangkah4, false);
        SetObjekAktif(panelAlatUtama, false);

        if (coroutineShowcase != null)
        {
            StopCoroutine(coroutineShowcase);
        }

        coroutineShowcase = StartCoroutine(CoroutineShowcaseCelengan(skorAkhir, sisaWaktuAkhir));
    }

    private IEnumerator CoroutineShowcaseCelengan(int skorAkhir, float sisaWaktuAkhir)
    {
        yield return new WaitForSeconds(0.3f);

        // Pastikan tidak double-save jika showcase pernah dijalankan sebelumnya
        if (dataShowcaseAktif.Count > 0)
        {
            KembalikanPosisiSkalaShowcase();
        }

        GameObject kalengAktif = DapatkanKalengAktifShowcase();
        KumpulkanObjekShowcase(kalengAktif);

        Vector3 pivotAwal = kalengAktif != null
            ? kalengAktif.transform.position
            : (dataShowcaseAktif.Count > 0 && dataShowcaseAktif[0].target != null
                ? dataShowcaseAktif[0].target.position
                : Vector3.zero);
        Vector3 pivotTujuan = HitungPivotTujuanShowcase(kalengAktif, pivotAwal);

        // Hentikan coroutine kilau biasa agar tidak mematikan efekKilau di tengah showcase
        if (coroutineKilau != null)
        {
            StopCoroutine(coroutineKilau);
            coroutineKilau = null;
        }

        if (efekKilau != null)
        {
            SimpanTransformAwalEfekKilauJikaBelum();
            PastikanKilauDiBelakang();
            efekKilau.transform.position = pivotAwal;
            efekKilau.SetActive(true);
        }

        AudioClip clipShowcase = sfxCringShowcase != null
            ? sfxCringShowcase
            : (sfxBenar != null ? sfxBenar : sfxMenang);
        PutarSuaraEfek(clipShowcase);

        float durasiZoom = Mathf.Max(0.05f, durasiZoomShowcase);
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
            float factor = Mathf.LerpUnclamped(1f, skalaShowcaseAkhir, easeScale);

            TerapkanTransformShowcase(pivotAwal, currentPivot, factor);
            AnimasikanEfekKilauShowcase(currentPivot, waktuKilau, factor);
            yield return null;
        }

        TerapkanTransformShowcase(pivotAwal, pivotTujuan, skalaShowcaseAkhir);

        float durasiTahan = Mathf.Max(0f, durasiTahanShowcase);
        float elapsedTahan = 0f;
        while (elapsedTahan < durasiTahan)
        {
            float dt = Time.deltaTime;
            elapsedTahan += dt;
            waktuKilau += dt;

            AnimasikanEfekKilauShowcase(pivotTujuan, waktuKilau, skalaShowcaseAkhir);
            yield return null;
        }

        MatikanDanResetEfekKilau();

        sedangProsesAnimasi = false;
        coroutineShowcase = null;
        TampilkanPanelMenangGame2(skorAkhir, sisaWaktuAkhir);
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

    private Vector3 HitungPivotTujuanShowcase(GameObject kalengAktif, Vector3 pivotAwal)
    {
        if (titikTengahShowcase != null)
        {
            Vector3 p = titikTengahShowcase.position;
            p.z = pivotAwal.z;
            return p;
        }

        Canvas canvasTerdekat = null;
        if (kalengAktif != null)
        {
            canvasTerdekat = kalengAktif.GetComponentInParent<Canvas>();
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

    private void SimpanTransformAwalEfekKilauJikaBelum()
    {
        if (efekKilau == null || efekKilauTransformTersimpan) return;

        posisiAwalEfekKilau = efekKilau.transform.position;
        skalaAwalEfekKilau = efekKilau.transform.localScale;
        rotasiAwalEfekKilau = efekKilau.transform.localRotation;

        grafikEfekKilau = efekKilau.GetComponentsInChildren<Graphic>(true);
        alphaAwalGrafikEfekKilau = new float[grafikEfekKilau.Length];
        for (int i = 0; i < grafikEfekKilau.Length; i++)
        {
            alphaAwalGrafikEfekKilau[i] = grafikEfekKilau[i] != null ? grafikEfekKilau[i].color.a : 1f;
        }

        efekKilauTransformTersimpan = true;
    }

    private GameObject DapatkanObjekCelenganUtamaSaatIni()
    {
        if (kalengWarnaBiru != null && kalengWarnaBiru.activeInHierarchy) return kalengWarnaBiru;
        if (kalengWarnaHijau != null && kalengWarnaHijau.activeInHierarchy) return kalengWarnaHijau;
        if (kalengWarnaOranye != null && kalengWarnaOranye.activeInHierarchy) return kalengWarnaOranye;
        if (kalengWarnaPink != null && kalengWarnaPink.activeInHierarchy) return kalengWarnaPink;
        if (kalengPolos != null && kalengPolos.activeInHierarchy) return kalengPolos;
        if (kalengKotor != null && kalengKotor.activeInHierarchy) return kalengKotor;

        // Fallback saat inisialisasi sebelum objek diaktifkan
        if (kalengKotor != null) return kalengKotor;
        if (kalengPolos != null) return kalengPolos;
        if (kalengWarnaBiru != null) return kalengWarnaBiru;
        if (kalengWarnaHijau != null) return kalengWarnaHijau;
        if (kalengWarnaOranye != null) return kalengWarnaOranye;
        return kalengWarnaPink;
    }

    private void PastikanKilauDiBelakang()
    {
        if (efekKilau == null) return;

        MatikanRaycastPadaEfek(efekKilau);

        GameObject objekUtama = DapatkanObjekCelenganUtamaSaatIni();
        if (objekUtama == null) return;

        Transform parentKilau = efekKilau.transform.parent;
        if (parentKilau != null)
        {
            // Jika efekKilau satu parent langsung dengan kalengKotor / kalengPolos / objekUtama (mis. wadah Kaleng), kunci di sibling index 0
            bool satuParentLangsungDenganKaleng =
                (kalengKotor != null && kalengKotor.transform.parent == parentKilau) ||
                (kalengPolos != null && kalengPolos.transform.parent == parentKilau) ||
                (objekUtama.transform.parent == parentKilau);

            if (satuParentLangsungDenganKaleng)
            {
                if (efekKilau.transform.GetSiblingIndex() > 0)
                {
                    efekKilau.transform.SetSiblingIndex(0);
                }
            }
            else
            {
                // Jika efekKilau berada di parent yang sama dengan container induk celengan (mis. Area_Workspace -> Kaleng)
                Transform targetSejajar = objekUtama.transform;
                while (targetSejajar != null && targetSejajar.parent != parentKilau)
                {
                    targetSejajar = targetSejajar.parent;
                }

                if (targetSejajar != null && targetSejajar.parent == parentKilau)
                {
                    int indexCelengan = targetSejajar.GetSiblingIndex();
                    if (efekKilau.transform.GetSiblingIndex() > indexCelengan)
                    {
                        efekKilau.transform.SetSiblingIndex(indexCelengan);
                    }
                }
                else if (!sudahLogBedaParentKilau)
                {
                    sudahLogBedaParentKilau = true;
                    string namaParentUtama = objekUtama.transform.parent != null ? objekUtama.transform.parent.name : "(root)";
                    Debug.LogWarning($"[Level4Game2Manager] efekKilau (parent: '{parentKilau.name}') dan celengan '{objekUtama.name}' (parent: '{namaParentUtama}') berbeda parent; urutan layer mengikuti Hierarchy.");
                }
            }
        }

        // Jika efekKilau memakai ParticleSystem, pastikan sortingOrder di bawah layer celengan
        ParticleSystemRenderer[] psRenderers = efekKilau.GetComponentsInChildren<ParticleSystemRenderer>(true);
        if (psRenderers != null && psRenderers.Length > 0)
        {
            int orderCelengan = 0;
            Canvas canvasUtama = objekUtama.GetComponentInParent<Canvas>();
            if (canvasUtama != null)
            {
                orderCelengan = canvasUtama.sortingOrder;
            }
            SpriteRenderer srUtama = objekUtama.GetComponent<SpriteRenderer>();
            if (srUtama != null)
            {
                orderCelengan = srUtama.sortingOrder;
            }

            for (int i = 0; i < psRenderers.Length; i++)
            {
                if (psRenderers[i] != null && psRenderers[i].sortingOrder >= orderCelengan)
                {
                    psRenderers[i].sortingOrder = orderCelengan - 1;
                }
            }
        }
    }

    private GameObject DapatkanKalengAktifShowcase()
    {
        if (kalengWarnaBiru != null && kalengWarnaBiru.activeInHierarchy) return kalengWarnaBiru;
        if (kalengWarnaHijau != null && kalengWarnaHijau.activeInHierarchy) return kalengWarnaHijau;
        if (kalengWarnaOranye != null && kalengWarnaOranye.activeInHierarchy) return kalengWarnaOranye;
        if (kalengWarnaPink != null && kalengWarnaPink.activeInHierarchy) return kalengWarnaPink;
        if (kalengPolos != null && kalengPolos.activeInHierarchy) return kalengPolos;
        return areaKoin;
    }

    private void KumpulkanObjekShowcase(GameObject kalengAktif)
    {
        dataShowcaseAktif.Clear();

        TambahTargetShowcaseJikaValid(kalengAktif);
        TambahTargetShowcaseJikaValid(tutupSlot);
        TambahTargetShowcaseJikaValid(tutupBerlubang);
        TambahTargetShowcaseJikaValid(areaKoin);
        TambahTargetShowcaseJikaValid(koinMasuk);
        TambahTargetShowcaseJikaValid(koinMasukKelinci);
        TambahTargetShowcaseJikaValid(koinMasukKucing);
        TambahTargetShowcaseJikaValid(koinMasukMonster);
        TambahTargetShowcaseJikaValid(koinMasukRobot);

        // Kelinci
        TambahTargetShowcaseJikaValid(kelinciTelingaTerpasang);
        TambahTargetShowcaseJikaValid(kelinciWajahTerpasang);
        TambahTargetShowcaseJikaValid(kelinciPitaTerpasang);
        TambahTargetShowcaseJikaValid(kelinciStikerWortelTerpasang);
        TambahTargetShowcaseJikaValid(kelinciStikerBungaTerpasang);
        TambahTargetShowcaseJikaValid(kelinciStikerHatiTerpasang);
        TambahArrayTargetShowcase(kelinciStikerBintangTerpasang);

        // Kucing
        TambahTargetShowcaseJikaValid(kucingTelingaTerpasang);
        TambahTargetShowcaseJikaValid(kucingWajahTerpasang);
        TambahTargetShowcaseJikaValid(kucingBandanaTerpasang);
        TambahArrayTargetShowcase(kucingStikerPawTerpasang);
        TambahTargetShowcaseJikaValid(kucingStikerPetirTerpasang);
        TambahTargetShowcaseJikaValid(kucingStikerBintangTerpasang);

        // Monster
        TambahTargetShowcaseJikaValid(monsterTandukTerpasang);
        TambahTargetShowcaseJikaValid(monsterWajahTerpasang);
        TambahTargetShowcaseJikaValid(monsterPitaTerpasang);
        TambahTargetShowcaseJikaValid(monsterStikerPlanetTerpasang);
        TambahTargetShowcaseJikaValid(monsterStikerUFOTerpasang);
        TambahTargetShowcaseJikaValid(monsterStikerBintangJatuhTerpasang);

        // Robot
        TambahTargetShowcaseJikaValid(robotAntenaTerpasang);
        TambahTargetShowcaseJikaValid(robotMataVisorTerpasang);
        TambahTargetShowcaseJikaValid(robotMulutTerpasang);
        TambahTargetShowcaseJikaValid(robotPitaTerpasang);
        TambahTargetShowcaseJikaValid(robotStikerGearTerpasang);
        TambahTargetShowcaseJikaValid(robotStikerPetirTerpasang);
        TambahTargetShowcaseJikaValid(robotStikerKunciPasTerpasang);
    }

    private void TambahArrayTargetShowcase(GameObject[] arr)
    {
        if (arr == null) return;
        for (int i = 0; i < arr.Length; i++)
        {
            TambahTargetShowcaseJikaValid(arr[i]);
        }
    }

    private void TambahTargetShowcaseJikaValid(GameObject obj)
    {
        if (obj == null || !obj.activeInHierarchy) return;

        Transform tr = obj.transform;
        for (int i = 0; i < dataShowcaseAktif.Count; i++)
        {
            Transform existing = dataShowcaseAktif[i].target;
            if (existing == null) continue;

            // Cegah duplikat maupun double-scale jika objek merupakan child dari objek yang sudah dikumpulkan
            if (tr == existing || tr.IsChildOf(existing))
                return;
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

    private void AnimasikanEfekKilauShowcase(Vector3 currentPivot, float waktu, float factorSkala)
    {
        if (efekKilau == null) return;

        efekKilau.transform.position = currentPivot;

        float skalaDasar = Mathf.Max(1f, factorSkala);
        float pulseSkala = 1f + 0.14f * Mathf.Sin(waktu * 6.5f);
        float rotZ = waktu * 28f;

        efekKilau.transform.localScale = skalaAwalEfekKilau * (skalaDasar * pulseSkala);
        efekKilau.transform.localRotation = rotasiAwalEfekKilau * Quaternion.Euler(0f, 0f, rotZ);

        if (grafikEfekKilau != null && alphaAwalGrafikEfekKilau != null)
        {
            float pulseAlpha = 0.72f + 0.28f * (0.5f + 0.5f * Mathf.Sin(waktu * 7.5f));
            for (int i = 0; i < grafikEfekKilau.Length; i++)
            {
                Graphic g = grafikEfekKilau[i];
                if (g == null) continue;

                Color c = g.color;
                c.a = alphaAwalGrafikEfekKilau[i] * pulseAlpha;
                g.color = c;
            }
        }
    }

    private void MatikanDanResetEfekKilau()
    {
        if (efekKilau == null) return;

        if (efekKilauTransformTersimpan)
        {
            efekKilau.transform.position = posisiAwalEfekKilau;
            efekKilau.transform.localScale = skalaAwalEfekKilau;
            efekKilau.transform.localRotation = rotasiAwalEfekKilau;

            if (grafikEfekKilau != null && alphaAwalGrafikEfekKilau != null)
            {
                for (int i = 0; i < grafikEfekKilau.Length; i++)
                {
                    Graphic g = grafikEfekKilau[i];
                    if (g == null) continue;

                    Color c = g.color;
                    c.a = alphaAwalGrafikEfekKilau[i];
                    g.color = c;
                }
            }
        }

        efekKilau.SetActive(false);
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
        MatikanDanResetEfekKilau();
        SetObjekAktif(panelAlatUtama, true);
    }

    // =====================================================
    // PANEL MENANG, PENALTI, BINTANG & TRANSISI SCENE
    // =====================================================

    private void SimpanSkorGameplay2(int skorAkhir)
    {
        PlayerPrefs.SetInt(PREF_SKOR_GAME2, skorAkhir);
        PlayerPrefs.Save();
        Debug.Log($"[Level4Game2Manager] Skor Gameplay 2 tersimpan: {PREF_SKOR_GAME2} = {skorAkhir}/{skorMaksimalGame2} | Bintang: {HitungJumlahBintang(skorAkhir)}");
    }

    public int HitungJumlahBintang(int nilaiSkor)
    {
        int skorClamped = Mathf.Clamp(nilaiSkor, 0, skorMaksimalGame2);
        if (skorClamped >= batasBintang3) return 3;
        if (skorClamped >= batasBintang2) return 2;
        return 1;
    }

    private void TampilkanPanelMenangGame2(int skorAkhir, float sisaWaktuAkhir)
    {
        PutarSuaraEfek(sfxMenang);

        if (panelTransisiGame3 != null)
        {
            if (gameManager != null)
            {
                gameManager.gameSelesai = true;
                gameManager.timerAktif = false;
            }

            if (teksSkorWinner != null)
            {
                teksSkorWinner.text = skorAkhir.ToString();
            }

            if (teksSisaWaktuWinner != null)
            {
                teksSisaWaktuWinner.text = FormatWaktu(sisaWaktuAkhir);
            }

            int jumlahBintang = HitungJumlahBintang(skorAkhir);
            if (bintangWinner != null)
            {
                for (int i = 0; i < bintangWinner.Length; i++)
                {
                    if (bintangWinner[i] == null) continue;

                    bintangWinner[i].gameObject.SetActive(true);
                    bintangWinner[i].color = (i < jumlahBintang) ? warnaBintangKuning : warnaBintangKosong;
                }
            }

            panelTransisiGame3.SetActive(true);
            panelTransisiGame3.transform.SetAsLastSibling();
            return;
        }

        // Fallback ke WinnerPanel bawaan GameManager jika panelTransisiGame3 belum dihubungkan
        if (gameManager != null && !gameManager.gameSelesai)
        {
            if (!string.IsNullOrWhiteSpace(namaSceneBerikutnya))
            {
                gameManager.namaSceneKuis = namaSceneBerikutnya.Trim();
            }

            gameManager.MenangGame();
        }
    }

    public void TriggerPenalty(string pesan = "")
    {
        if (IsGameSelesai())
            return;

        if (Time.unscaledTime - waktuPenaltiTerakhir < cooldownPenalti)
            return;

        waktuPenaltiTerakhir = Time.unscaledTime;

        if (!string.IsNullOrEmpty(pesan))
        {
            Debug.LogWarning("[Level4Game2Manager] " + pesan);
        }

        PutarSuaraEfek(sfxSalah);
        JalankanEfekKedipMerah();

        if (gameManager != null)
        {
            if (penguranganSkorPenalti > 0)
            {
                gameManager.KurangiSkor(penguranganSkorPenalti);
            }

            gameManager.TampilkanEkspresiNangis();
            gameManager.KurangNyawa();

            if (gameManager.nyawaSaatIni <= 0 || gameManager.gameSelesai)
            {
                CloseAllPopups();
                StopSpongeScrub();
                ResetSemuaBusaSabun();
                SetObjekAktif(efekLem, false);
                MatikanSemuaPreviewMeja();
                MatikanSemuaKoinMasuk();
                PutarSuaraEfek(sfxKalah);

                if (gameOverPanel != null && !gameOverPanel.activeSelf)
                {
                    gameOverPanel.SetActive(true);
                    gameOverPanel.transform.SetAsLastSibling();
                }
            }
        }
    }

    public void LanjutKeGame3()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PutarSuaraKlik();

        if (string.IsNullOrWhiteSpace(namaSceneBerikutnya))
        {
            Debug.LogWarning("[Level4Game2Manager] namaSceneBerikutnya masih kosong!");
            return;
        }

        string sceneTujuan = namaSceneBerikutnya.Trim();
        if (!Application.CanStreamedLevelBeLoaded(sceneTujuan))
        {
            Debug.LogWarning($"[Level4Game2Manager] Scene '{sceneTujuan}' belum ditambahkan ke Build Settings!");
            return;
        }

        SceneManager.LoadScene(sceneTujuan);
    }

    public void UlangiLevel()
    {
        if (coroutineShowcase != null)
        {
            StopCoroutine(coroutineShowcase);
            coroutineShowcase = null;
        }

        sedangTransisiCuciKeTutup = false;
        timerEvaluasiBusa = 0f;
        KembalikanTransformShowcase();
        ResetSemuaBusaSabun();
        MatikanSemuaKoinMasuk();
        nodaSudahBersih = false;
        SetObjekAktif(kalengKotor, true);
        ResetLabelKaleng();
        SetObjekAktif(nodaGroup, true);
        SiapkanDaftarNoda();
        SetObjekAktif(kalengPolos, false);
        sudahPilihSetHiasan = false;
        Time.timeScale = 1f;
        AudioManager.Instance?.PutarSuaraKlik();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void KembaliKeMenuUtama()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PutarSuaraKlik();
        SceneManager.LoadScene("MenuUtama");
    }

    // =====================================================
    // HELPER SKOR, TEMA, BANNER, UI & EFEK
    // =====================================================

    private void BeriHadiahLangkahBenar(int poin)
    {
        TambahSkorKeGameManager(poin);
        PutarSuaraEfek(sfxBenar);

        if (gameManager != null && !gameManager.gameSelesai)
        {
            gameManager.TampilkanEkspresiHore();
        }
    }

    private void TambahSkorKeGameManager(int poin)
    {
        if (gameManager == null || gameManager.gameSelesai || poin <= 0)
            return;

        int sisaKapasitas = Mathf.Max(0, skorMaksimalGame2 - gameManager.skor);
        int poinAktual = Mathf.Min(poin, sisaKapasitas);
        if (poinAktual > 0)
        {
            gameManager.TambahSkor(poinAktual);
        }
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
        return (gameManager != null && gameManager.gameSelesai) || tahapSaatIni == TahapCelengan.Selesai;
    }

    private bool BisaAksiPemain()
    {
        return !IsGameSelesai() && !sedangProsesAnimasi && Time.timeScale > 0f;
    }

    private void TampilkanBanner(GameObject bannerAktif)
    {
        SetObjekAktif(bannerLangkah1, false);
        SetObjekAktif(bannerLangkah2a, false);
        SetObjekAktif(bannerLangkah2b, false);
        SetObjekAktif(bannerLangkah3a, false);
        SetObjekAktif(bannerLangkah3b, false);
        SetObjekAktif(bannerLangkah4, false);

        SetObjekAktif(bannerAktif, true);
    }

    private string NormalisasiWarnaCat(string warna)
    {
        if (string.IsNullOrWhiteSpace(warna)) return "";

        string w = warna.Trim().ToLower();
        if (w == "biru" || w == "hijau" || w == "oranye" || w == "pink")
            return w;

        return "";
    }

    private TemaCelengan PetakanWarnaKeTema(string warnaLower)
    {
        switch (warnaLower)
        {
            case "biru": return TemaCelengan.Robot;
            case "hijau": return TemaCelengan.Monster;
            case "oranye": return TemaCelengan.Kucing;
            case "pink": return TemaCelengan.Kelinci;
            default: return TemaCelengan.None;
        }
    }

    private TemaCelengan DeteksiTemaDariItemID(string itemID)
    {
        if (string.IsNullOrWhiteSpace(itemID)) return TemaCelengan.None;

        string id = itemID.Trim();
        if (id.StartsWith("Kelinci_", System.StringComparison.OrdinalIgnoreCase)) return TemaCelengan.Kelinci;
        if (id.StartsWith("Kucing_", System.StringComparison.OrdinalIgnoreCase)) return TemaCelengan.Kucing;
        if (id.StartsWith("Monster_", System.StringComparison.OrdinalIgnoreCase)) return TemaCelengan.Monster;
        if (id.StartsWith("Robot_", System.StringComparison.OrdinalIgnoreCase)) return TemaCelengan.Robot;
        return TemaCelengan.None;
    }

    private int DapatkanTargetJumlahHiasan(TemaCelengan tema)
    {
        switch (tema)
        {
            case TemaCelengan.Kelinci: return 9;
            case TemaCelengan.Kucing: return 7;
            case TemaCelengan.Robot: return 7;
            case TemaCelengan.Monster: return 6;
            default: return 0;
        }
    }

    private int DapatkanBonusSet(TemaCelengan tema)
    {
        switch (tema)
        {
            case TemaCelengan.Kelinci: return 0;
            case TemaCelengan.Kucing: return 20;
            case TemaCelengan.Robot: return 20;
            case TemaCelengan.Monster: return 30;
            default: return 0;
        }
    }

    private string DapatkanNamaTema(TemaCelengan tema)
    {
        switch (tema)
        {
            case TemaCelengan.Kelinci: return "Kelinci";
            case TemaCelengan.Kucing: return "Kucing";
            case TemaCelengan.Monster: return "Monster";
            case TemaCelengan.Robot: return "Robot";
            default: return "";
        }
    }

    private void MatikanSemuaCatMeja()
    {
        SetObjekAktif(catMejaBiru, false);
        SetObjekAktif(catMejaHijau, false);
        SetObjekAktif(catMejaOranye, false);
        SetObjekAktif(catMejaPink, false);
    }

    private void AktifkanCatMeja(string warnaLower)
    {
        switch (warnaLower)
        {
            case "biru": AktifkanObjekMejaDenganCek(catMejaBiru, "catMejaBiru"); break;
            case "hijau": AktifkanObjekMejaDenganCek(catMejaHijau, "catMejaHijau"); break;
            case "oranye": AktifkanObjekMejaDenganCek(catMejaOranye, "catMejaOranye"); break;
            case "pink": AktifkanObjekMejaDenganCek(catMejaPink, "catMejaPink"); break;
        }
    }

    private void MatikanSemuaPreviewMeja()
    {
        SetObjekAktif(previewMejaBiru, false);
        SetObjekAktif(previewMejaHijau, false);
        SetObjekAktif(previewMejaOranye, false);
        SetObjekAktif(previewMejaPink, false);
    }

    private void AktifkanPreviewMeja(string warnaLower)
    {
        switch (warnaLower)
        {
            case "biru": AktifkanObjekMejaDenganCek(previewMejaBiru, "previewMejaBiru"); break;
            case "hijau": AktifkanObjekMejaDenganCek(previewMejaHijau, "previewMejaHijau"); break;
            case "oranye": AktifkanObjekMejaDenganCek(previewMejaOranye, "previewMejaOranye"); break;
            case "pink": AktifkanObjekMejaDenganCek(previewMejaPink, "previewMejaPink"); break;
        }
    }

    private void AktifkanObjekMejaDenganCek(GameObject target, string namaSlot)
    {
        if (target == null)
        {
            Debug.LogWarning($"[Level4Game2Manager] Slot '{namaSlot}' masih null di Inspector!");
            return;
        }

        target.SetActive(true);

        if (target.transform.parent != null && !target.transform.parent.gameObject.activeInHierarchy)
        {
            Debug.LogWarning($"[Level4Game2Manager] '{namaSlot}' ({target.name}) sudah aktif, tetapi parent '{target.transform.parent.name}' nonaktif di Hierarchy!");
        }
    }

    private GameObject DapatkanObjekKalengWarna(string warnaLower)
    {
        switch (warnaLower)
        {
            case "biru": return kalengWarnaBiru;
            case "hijau": return kalengWarnaHijau;
            case "oranye": return kalengWarnaOranye;
            case "pink": return kalengWarnaPink;
            default: return null;
        }
    }

    private void MatikanSemuaKalengWarna()
    {
        ResetAlphaDanMatikan(kalengWarnaBiru);
        ResetAlphaDanMatikan(kalengWarnaHijau);
        ResetAlphaDanMatikan(kalengWarnaOranye);
        ResetAlphaDanMatikan(kalengWarnaPink);
    }

    private void ResetAlphaDanMatikan(GameObject obj)
    {
        if (obj == null) return;

        Image img = obj.GetComponent<Image>();
        if (img != null)
        {
            Color c = img.color;
            img.color = new Color(c.r, c.g, c.b, 1f);
        }

        obj.SetActive(false);
    }

    private void MatikanSemuaKoinMasuk()
    {
        SetObjekAktif(koinMasuk, false);
        SetObjekAktif(koinMasukKelinci, false);
        SetObjekAktif(koinMasukKucing, false);
        SetObjekAktif(koinMasukMonster, false);
        SetObjekAktif(koinMasukRobot, false);
    }

    private GameObject DapatkanKoinMasukSesuaiTema(TemaCelengan tema)
    {
        switch (tema)
        {
            case TemaCelengan.Kelinci: return koinMasukKelinci;
            case TemaCelengan.Kucing: return koinMasukKucing;
            case TemaCelengan.Monster: return koinMasukMonster;
            case TemaCelengan.Robot: return koinMasukRobot;
            default: return null;
        }
    }

    private void AktifkanKoinMasukSesuaiTema()
    {
        MatikanSemuaKoinMasuk();

        GameObject targetKoin = DapatkanKoinMasukSesuaiTema(temaTerpilih);
        if (targetKoin == null)
        {
            targetKoin = koinMasuk;
        }

        if (targetKoin != null)
        {
            // Pastikan wrapper (mis. RectMask2D di bawah Area_Koin) tetap aktif saat koin dimunculkan
            Transform parentKoin = targetKoin.transform.parent;
            if (parentKoin != null && areaKoin != null &&
                parentKoin != areaKoin.transform && parentKoin.IsChildOf(areaKoin.transform) &&
                !parentKoin.gameObject.activeSelf)
            {
                parentKoin.gameObject.SetActive(true);
            }

            targetKoin.SetActive(true);
        }
    }

    private void MatikanSemuaHiasanTerpasang()
    {
        // Kelinci
        SetObjekAktif(kelinciTelingaTerpasang, false);
        SetObjekAktif(kelinciWajahTerpasang, false);
        SetObjekAktif(kelinciPitaTerpasang, false);
        SetObjekAktif(kelinciStikerWortelTerpasang, false);
        SetObjekAktif(kelinciStikerBungaTerpasang, false);
        SetObjekAktif(kelinciStikerHatiTerpasang, false);
        MatikanArrayObjek(kelinciStikerBintangTerpasang);

        // Kucing
        SetObjekAktif(kucingTelingaTerpasang, false);
        SetObjekAktif(kucingWajahTerpasang, false);
        SetObjekAktif(kucingBandanaTerpasang, false);
        MatikanArrayObjek(kucingStikerPawTerpasang);
        SetObjekAktif(kucingStikerPetirTerpasang, false);
        SetObjekAktif(kucingStikerBintangTerpasang, false);

        // Monster
        SetObjekAktif(monsterTandukTerpasang, false);
        SetObjekAktif(monsterWajahTerpasang, false);
        SetObjekAktif(monsterPitaTerpasang, false);
        SetObjekAktif(monsterStikerPlanetTerpasang, false);
        SetObjekAktif(monsterStikerUFOTerpasang, false);
        SetObjekAktif(monsterStikerBintangJatuhTerpasang, false);

        // Robot
        SetObjekAktif(robotAntenaTerpasang, false);
        SetObjekAktif(robotMataVisorTerpasang, false);
        SetObjekAktif(robotMulutTerpasang, false);
        SetObjekAktif(robotPitaTerpasang, false);
        SetObjekAktif(robotStikerGearTerpasang, false);
        SetObjekAktif(robotStikerPetirTerpasang, false);
        SetObjekAktif(robotStikerKunciPasTerpasang, false);
    }

    private void MatikanArrayObjek(GameObject[] arr)
    {
        if (arr == null) return;
        for (int i = 0; i < arr.Length; i++)
        {
            SetObjekAktif(arr[i], false);
        }
    }

    private void TampilkanEfekKilauSebentar()
    {
        if (efekKilau == null) return;

        if (coroutineKilau != null)
        {
            StopCoroutine(coroutineKilau);
        }

        coroutineKilau = StartCoroutine(CoroutineEfekKilau());
    }

    private IEnumerator CoroutineEfekKilau()
    {
        PastikanKilauDiBelakang();
        efekKilau.SetActive(true);
        yield return new WaitForSeconds(durasiEfekKilau);
        efekKilau.SetActive(false);
        coroutineKilau = null;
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

    private Camera DapatkanKameraUI(RectTransform targetRect, Camera eventCamera)
    {
        if (targetRect == null) return eventCamera;

        Canvas canvas = targetRect.GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            Canvas root = canvas.rootCanvas;
            if (root.renderMode == RenderMode.ScreenSpaceOverlay)
                return null;

            if (eventCamera != null)
                return eventCamera;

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

    private string FormatWaktu(float waktuDetik)
    {
        int totalDetik = Mathf.CeilToInt(Mathf.Max(0f, waktuDetik));
        int menit = totalDetik / 60;
        int detik = totalDetik % 60;
        return string.Format("{0:00}:{1:00}", menit, detik);
    }

    private void SetObjekAktif(GameObject obj, bool aktif)
    {
        if (obj != null)
        {
            obj.SetActive(aktif);
        }
    }

    private void SetTombolAktif(Button tombol, bool aktif)
    {
        if (tombol != null)
        {
            tombol.gameObject.SetActive(aktif);
        }
    }

    // =====================================================
    // AUDIO EFEK (OPSIONAL)
    // =====================================================

    private void InisialisasiAudio()
    {
        if (audioSourceEfek == null &&
            (sfxBenar != null || sfxSalah != null || sfxMenang != null || sfxKalah != null || sfxCringShowcase != null))
        {
            audioSourceEfek = gameObject.AddComponent<AudioSource>();
        }

        if (audioSourceEfek != null)
        {
            audioSourceEfek.playOnAwake = false;
            audioSourceEfek.loop = false;
        }

        if (audioSourceGosok == null && sfxGosokSabun != null)
        {
            audioSourceGosok = gameObject.AddComponent<AudioSource>();
        }

        if (audioSourceGosok != null)
        {
            audioSourceGosok.playOnAwake = false;
            audioSourceGosok.loop = true;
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
}
