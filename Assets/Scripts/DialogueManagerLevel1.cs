
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// =============================================
// TIPE PEMBICARA
// =============================================

public enum PembicaraLevel1
{
    Raka,
    Gepi
}


// =============================================
// DATA PERCAKAPAN
// =============================================

[System.Serializable]
public class DialogLineLevel1
{
    [Header("Pembicara")]
    public PembicaraLevel1 pembicara;

    [TextArea(2, 5)]
    public string isiDialog;

    [Header("Ekspresi Raka / Male")]
    public Sprite ekspresiRaka;

    [Header("Ekspresi Karakter Female")]
    public Sprite ekspresiFemale;

    [Header("Ekspresi Gepi")]
    public Sprite ekspresiGepi;
}


// =============================================
// DIALOGUE MANAGER LEVEL 1
// =============================================

public class DialogueManagerLevel1 : MonoBehaviour
{
    [Header("1. Referensi Cutscene")]
    [SerializeField]
    private Level1CutsceneController cutsceneController;


    [Header("2. Panel Utama")]
    [SerializeField]
    private GameObject dialoguePanel;


    [Header("3. Panel Raka")]
    [SerializeField]
    private GameObject rakaDialogPanel;

    [SerializeField]
    private TMP_Text rakaNameText;

    [SerializeField]
    private TMP_Text rakaDialogText;


    [Header("4. Panel Gepi")]
    [SerializeField]
    private GameObject gepiDialogPanel;

    [SerializeField]
    private TMP_Text gepiNameText;

    [SerializeField]
    private TMP_Text gepiDialogText;

    [Header("4B. Ukuran Panel & Font Dialog")]
    [Tooltip("Font TMP khusus dialog (jika kosong, otomatis membuat SDF tajam dari Assets/Resources/Fonts/Inter-SemiBold.ttf)")]
    [SerializeField]
    private TMP_FontAsset customDialogFontAsset;

    [Tooltip("Font TTF sumber opsional untuk dialog")]
    [SerializeField]
    private Font customDialogSourceFont;

    [SerializeField]
    private bool otomatisSesuaikanUkuranPanel = true;

    [SerializeField]
    private Vector2 ukuranPanelDialog = new Vector2(765f, 345f);

    [SerializeField]
    private Vector2 posisiPanelRaka = new Vector2(20f, 25f);

    [SerializeField]
    private Vector2 posisiPanelGepi = new Vector2(28f, -95f);

    [SerializeField]
    private float ukuranFontMinDialog = 27f;

    [SerializeField]
    private float ukuranFontMaksDialog = 32f;

    [SerializeField]
    private Color warnaTeksDialog = new Color32(43, 27, 18, 255);


    [Header("5. Pengaturan Typewriter")]
    [SerializeField]
    [Range(5f, 100f)]
    private float charactersPerSecond = 35f;

    [Tooltip("Klik saat mengetik untuk langsung menampilkan seluruh kalimat")]
    [SerializeField]
    private bool clickToRevealText = true;


    [Header("Audio Efek Ketik")]
    [SerializeField]
    private AudioSource audioSourceKetik;

    [SerializeField]
    private AudioClip suaraKetik;

    [SerializeField]
    private bool modeSuaraPanjangLoop = false;

    [SerializeField]
    [Range(0f, 1f)]
    private float volumeSuaraKetik = 0.6f;

    [SerializeField]
    private int bunyiTiapBerapaHuruf = 2;


    [Header("6. Tombol Lanjut")]
    [SerializeField]
    private Button nextButton;

    [SerializeField]
    private Image nextButtonImage;

    [SerializeField]
    private Sprite nextButtonSprite;

    [SerializeField]
    private TMP_Text nextButtonLabel;

    [SerializeField]
    private string normalButtonText = "Lanjut";

    [SerializeField]
    private string finalButtonText = "Mulai Materi";


    [Header("7. Referensi Karakter")]
    [SerializeField]
    private Image rakaImage;

    [SerializeField]
    private Image gepiImage;


    [Header("8. Ekspresi Awal")]
    [SerializeField]
    private Sprite ekspresiAwalRaka;

    [SerializeField]
    private Sprite ekspresiAwalGepi;

    [Header("8B. Set Ekspresi Karakter Male & Female")]
    [SerializeField] private Sprite maleSenyum;
    [SerializeField] private Sprite maleBerfikir;
    [SerializeField] private Sprite maleNangis;
    [SerializeField] private Sprite maleJempol;
    [SerializeField] private Sprite maleHore;

    [SerializeField] private Sprite femaleSenyum;
    [SerializeField] private Sprite femaleBerfikir;
    [SerializeField] private Sprite femaleNangis;
    [SerializeField] private Sprite femaleJempol;
    [SerializeField] private Sprite femaleHore;
    [SerializeField] private Vector2 ukuranDialogFemale = new Vector2(560f, 725f);
    [SerializeField] private Vector2 posisiDialogFemale = new Vector2(-663.9f, -235.8f);


    [Header("9. Scene Materi")]
    [SerializeField]
    private string nextSceneName = "Level1_Materi";


    [Header("10. Daftar Percakapan")]
    [SerializeField]
    private List<DialogLineLevel1> daftarDialog =
        new List<DialogLineLevel1>();


    // =========================================
    // VARIABLE INTERNAL
    // =========================================

    private int currentIndex = -1;

    private bool dialogSudahDimulai = false;

    private bool isTyping = false;

    private TMP_Text activeDialogText;

    private Coroutine typingCoroutine;
    private bool rectDialogMaleTersimpan = false;
    private Vector2 ukuranDialogMaleAwal;
    private Vector2 posisiDialogMaleAwal;
    private static TMP_FontAsset cacheFontDialogTajam;


    // =========================================
    // AWAKE
    // =========================================

    private void Awake()
    {
        if (cutsceneController == null)
        {
            cutsceneController =
                GetComponent<Level1CutsceneController>();
        }

        if (nextButton != null && nextButtonImage == null)
        {
            nextButtonImage =
                nextButton.GetComponent<Image>();
        }

        if (nextButton != null && nextButtonLabel == null)
        {
            nextButtonLabel =
                nextButton.GetComponentInChildren<TMP_Text>(true);
        }

        if (nextButtonImage != null && nextButtonSprite != null)
        {
            nextButtonImage.sprite = nextButtonSprite;
        }

        // Pastikan audioSourceKetik menggunakan AudioSource milik objek cutscene ini sendiri
        // dan BUKAN menggunakan AudioSource milik AudioManager agar Stop() tidak mematikan suara klik tombol
        if (audioSourceKetik == null ||
            audioSourceKetik.gameObject != gameObject ||
            audioSourceKetik.GetComponent<AudioManager>() != null ||
            (AudioManager.Instance != null && audioSourceKetik == AudioManager.Instance.audioSource))
        {
            AudioSource[] sumberAudioLokal = GetComponents<AudioSource>();
            audioSourceKetik = null;

            foreach (AudioSource src in sumberAudioLokal)
            {
                if (src != null && src.GetComponent<AudioManager>() == null &&
                    (AudioManager.Instance == null || src != AudioManager.Instance.audioSource))
                {
                    audioSourceKetik = src;
                    break;
                }
            }

            if (audioSourceKetik == null)
            {
                audioSourceKetik = gameObject.AddComponent<AudioSource>();
            }
        }

        if (audioSourceKetik != null)
        {
            audioSourceKetik.playOnAwake = false;
        }

        MuatSetEkspresiKarakterOtomatis();
        SesuaikanUkuranKarakterDialog();
        RapikanTataLetakTeksDialog();
    }

    private void SesuaikanUkuranKarakterDialog()
    {
        if (rakaImage == null || rakaImage.rectTransform == null)
            return;

        RectTransform rt = rakaImage.rectTransform;
        if (!rectDialogMaleTersimpan)
        {
            ukuranDialogMaleAwal = rt.sizeDelta;
            posisiDialogMaleAwal = rt.anchoredPosition;
            rectDialogMaleTersimpan = true;
        }

        if (PilihKarakterController.IsFemaleSelected())
        {
            if (ukuranDialogFemale.x > 0f && ukuranDialogFemale.y > 0f)
            {
                rt.sizeDelta = ukuranDialogFemale;
            }
            rt.anchoredPosition = posisiDialogFemale;
        }
        else if (rectDialogMaleTersimpan)
        {
            rt.sizeDelta = ukuranDialogMaleAwal;
            rt.anchoredPosition = posisiDialogMaleAwal;
        }
    }

    private void MuatSetEkspresiKarakterOtomatis()
    {
#if UNITY_EDITOR
        if (maleSenyum == null)
            maleSenyum = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Characters/Player male/senyum.png");
        if (maleBerfikir == null)
            maleBerfikir = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Characters/Player male/berfikir.png");
        if (maleNangis == null)
            maleNangis = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Characters/Player male/nangis.png");
        if (maleJempol == null)
            maleJempol = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Characters/Player male/jempol.png");
        if (maleHore == null)
            maleHore = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Characters/Player male/hore.png");

        if (femaleSenyum == null)
            femaleSenyum = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Characters/Player female/melambaikan tangan.png");
        if (femaleBerfikir == null)
            femaleBerfikir = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Characters/Player female/berfikir.png");
        if (femaleNangis == null)
            femaleNangis = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Characters/Player female/menangis.png");
        if (femaleJempol == null)
            femaleJempol = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Characters/Player female/jempol.png");
        if (femaleHore == null)
            femaleHore = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Characters/Player female/hore.png");
#endif
    }

    private Sprite AmbilEkspresiAwalPemain()
    {
        if (PilihKarakterController.IsFemaleSelected())
        {
            return femaleSenyum != null ? femaleSenyum : ekspresiAwalRaka;
        }

        return maleSenyum != null ? maleSenyum : ekspresiAwalRaka;
    }

    private Sprite AmbilEkspresiDialogPemain(DialogLineLevel1 data)
    {
        if (data == null)
            return AmbilEkspresiAwalPemain();

        if (PilihKarakterController.IsFemaleSelected())
        {
            if (data.ekspresiFemale != null)
                return data.ekspresiFemale;

            if (data.ekspresiRaka != null)
            {
                if (data.ekspresiRaka == maleBerfikir && femaleBerfikir != null) return femaleBerfikir;
                if (data.ekspresiRaka == maleNangis && femaleNangis != null) return femaleNangis;
                if (data.ekspresiRaka == maleJempol && femaleJempol != null) return femaleJempol;
                if (data.ekspresiRaka == maleHore && femaleHore != null) return femaleHore;
                if ((data.ekspresiRaka == maleSenyum || data.ekspresiRaka == ekspresiAwalRaka) && femaleSenyum != null) return femaleSenyum;

                string namaSprite = data.ekspresiRaka.name.ToLowerInvariant();
                if (namaSprite.Contains("berfikir") && femaleBerfikir != null) return femaleBerfikir;
                if ((namaSprite.Contains("nangis") || namaSprite.Contains("menangis")) && femaleNangis != null) return femaleNangis;
                if (namaSprite.Contains("jempol") && femaleJempol != null) return femaleJempol;
                if (namaSprite.Contains("hore") && femaleHore != null) return femaleHore;
            }

            return femaleSenyum != null ? femaleSenyum : data.ekspresiRaka;
        }

        if (data.ekspresiRaka != null)
            return data.ekspresiRaka;

        return maleSenyum != null ? maleSenyum : ekspresiAwalRaka;
    }


    // =========================================
    // RAPIKAN KOTAK TEKS & NAMA SECARA OTOMATIS
    // =========================================

    private void RapikanTataLetakTeksDialog()
    {
        // Pastikan lebar & posisi panel berada di koridor aman di antara karakter kiri (Player) dan kanan (Gepi)
        if (ukuranPanelDialog.x > 775f || ukuranPanelDialog.x < 740f) ukuranPanelDialog.x = 765f;
        if (ukuranPanelDialog.y < 335f) ukuranPanelDialog.y = 345f;
        if (ukuranFontMaksDialog < 30f || ukuranFontMaksDialog > 33f) ukuranFontMaksDialog = 32f;
        if (ukuranFontMinDialog < 25f || ukuranFontMinDialog > 28f) ukuranFontMinDialog = 27f;
        if (posisiPanelRaka.x < 10f) posisiPanelRaka = new Vector2(20f, 25f);
        if (posisiPanelGepi.x < 22f || posisiPanelGepi.x > 45f) posisiPanelGepi = new Vector2(28f, -95f);

        BatasiPanelAgarTidakMenabrakKarakter(ref posisiPanelRaka, ref ukuranPanelDialog);
        BatasiPanelAgarTidakMenabrakKarakter(ref posisiPanelGepi, ref ukuranPanelDialog);

        TMP_FontAsset fontDialog = AmbilAtauBuatFontDialogTajam();

        // 1. Rapikan tipografi teks dialog terlebih dahulu agar pengukuran teks akurat
        KonfigurasiTeksIsiDialog(rakaDialogText, fontDialog);
        KonfigurasiTeksIsiDialog(gepiDialogText, fontDialog);

        // 2. Rapikan label nama Pembicara
        KonfigurasiTeksNamaPembicara(rakaNameText, fontDialog);
        KonfigurasiTeksNamaPembicara(gepiNameText, fontDialog);

        if (otomatisSesuaikanUkuranPanel && ukuranPanelDialog.x >= 400f && ukuranPanelDialog.y >= 180f)
        {
            SesuaikanGeometriPanelPembicara(
                rakaDialogPanel,
                rakaNameText,
                rakaDialogText,
                posisiPanelRaka,
                ukuranPanelDialog,
                true
            );

            SesuaikanGeometriPanelPembicara(
                gepiDialogPanel,
                gepiNameText,
                gepiDialogText,
                posisiPanelGepi,
                ukuranPanelDialog,
                false
            );
        }

        if (nextButtonLabel != null && fontDialog != null)
        {
            nextButtonLabel.font = fontDialog;
        }
    }

    private TMP_FontAsset AmbilAtauBuatFontDialogTajam()
    {
        if (customDialogFontAsset != null)
        {
            return customDialogFontAsset;
        }

        if (cacheFontDialogTajam != null)
        {
            return cacheFontDialogTajam;
        }

        Font sumberFont = customDialogSourceFont;
        if (sumberFont == null)
        {
            sumberFont = Resources.Load<Font>("Fonts/Inter-SemiBold");
        }

        if (sumberFont != null)
        {
            cacheFontDialogTajam = TMP_FontAsset.CreateFontAsset(
                sumberFont,
                64,
                6,
                UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,
                1024,
                1024,
                AtlasPopulationMode.Dynamic,
                true
            );

            if (cacheFontDialogTajam != null)
            {
                cacheFontDialogTajam.name = "Inter-SemiBold Dynamic SDF";
            }
        }

        return cacheFontDialogTajam;
    }

    private void KonfigurasiTeksIsiDialog(TMP_Text targetText, TMP_FontAsset fontDialog)
    {
        if (targetText == null)
        {
            return;
        }

        if (fontDialog != null)
        {
            targetText.font = fontDialog;
            // Inter-SemiBold sudah memiliki ketebalan SemiBold alami tanpa perlu fake bold yang membuat huruf rapat/buram
            targetText.fontStyle = FontStyles.Normal;
        }

        targetText.color = warnaTeksDialog;
        targetText.margin = Vector4.zero;
        targetText.alignment = TextAlignmentOptions.MidlineLeft;
        targetText.textWrappingMode = TextWrappingModes.Normal;
        targetText.overflowMode = TextOverflowModes.Truncate;
        targetText.enableAutoSizing = true;
        targetText.fontSizeMin = Mathf.Max(14f, ukuranFontMinDialog);
        targetText.fontSizeMax = Mathf.Max(targetText.fontSizeMin, ukuranFontMaksDialog);
        targetText.characterSpacing = 1f;
        targetText.lineSpacing = 8f;
        targetText.raycastTarget = false;
    }

    private void KonfigurasiTeksNamaPembicara(TMP_Text targetNameText, TMP_FontAsset fontDialog)
    {
        if (targetNameText == null)
        {
            return;
        }

        if (fontDialog != null)
        {
            targetNameText.font = fontDialog;
        }

        targetNameText.fontStyle = FontStyles.Bold;
        targetNameText.color = Color.white;
        targetNameText.margin = Vector4.zero;
        targetNameText.alignment = TextAlignmentOptions.Center;
        targetNameText.textWrappingMode = TextWrappingModes.NoWrap;
        targetNameText.overflowMode = TextOverflowModes.Ellipsis;
        targetNameText.enableAutoSizing = true;
        targetNameText.fontSizeMin = 20f;
        targetNameText.fontSizeMax = 38f;
        targetNameText.characterSpacing = 2f;
        targetNameText.raycastTarget = false;
    }

    private void BatasiPanelAgarTidakMenabrakKarakter(ref Vector2 posisiBg, ref Vector2 ukuranBg)
    {
        // Hitung koridor horizontal aman di antara batas kanan karakter Player dan batas kiri Gepi
        float batasKiriAman = -365f;
        float batasKananAman = 412f;

        if (rakaImage != null && rakaImage.rectTransform != null)
        {
            RectTransform rtRaka = rakaImage.rectTransform;
            float lebarRaka = rtRaka.rect.width * Mathf.Abs(rtRaka.localScale.x);
            if (lebarRaka > 10f)
            {
                float tepiKananRectRaka = rtRaka.anchoredPosition.x + (1f - rtRaka.pivot.x) * lebarRaka;
                batasKiriAman = Mathf.Max(batasKiriAman, tepiKananRectRaka + 6f);
            }
        }

        if (gepiImage != null && gepiImage.rectTransform != null)
        {
            RectTransform rtGepi = gepiImage.rectTransform;
            float lebarGepi = rtGepi.rect.width * Mathf.Abs(rtGepi.localScale.x);
            if (lebarGepi > 10f)
            {
                float tepiKiriRectGepi = rtGepi.anchoredPosition.x - rtGepi.pivot.x * lebarGepi;
                batasKananAman = Mathf.Min(batasKananAman, tepiKiriRectGepi - 12f);
            }
        }

        float lebarKoridor = batasKananAman - batasKiriAman;
        if (lebarKoridor > 450f)
        {
            if (ukuranBg.x > lebarKoridor)
            {
                ukuranBg.x = lebarKoridor;
            }

            float setengahLebar = ukuranBg.x * 0.5f;
            posisiBg.x = Mathf.Clamp(posisiBg.x, batasKiriAman + setengahLebar, batasKananAman - setengahLebar);
        }
    }

    private void SesuaikanUkuranPanelDenganKalimat(string kalimat)
    {
        if (!otomatisSesuaikanUkuranPanel || activeDialogText == null)
        {
            return;
        }

        bool sedangRaka = activeDialogText == rakaDialogText;
        GameObject panelAktif = sedangRaka ? rakaDialogPanel : gepiDialogPanel;
        TMP_Text nameAktif = sedangRaka ? rakaNameText : gepiNameText;
        Vector2 posisiDasar = sedangRaka ? posisiPanelRaka : posisiPanelGepi;
        Vector2 ukuranDasar = new Vector2(
            Mathf.Clamp(ukuranPanelDialog.x, 740f, 775f),
            Mathf.Max(345f, ukuranPanelDialog.y)
        );

        BatasiPanelAgarTidakMenabrakKarakter(ref posisiDasar, ref ukuranDasar);

        Vector2 ukuranAktual = ukuranDasar;
        Vector2 posisiAktual = posisiDasar;

        float fontTarget = Mathf.Max(30f, ukuranFontMaksDialog - 1f);
        float lebarKremDasar = 0.80f * ukuranDasar.x;
        float tinggiKremDasar = 0.44f * ukuranDasar.y;

        bool autoSizeSebelumnya = activeDialogText.enableAutoSizing;
        float fontSizeSebelumnya = activeDialogText.fontSize;

        activeDialogText.enableAutoSizing = false;
        activeDialogText.fontSize = fontTarget;
        Vector2 pref = activeDialogText.GetPreferredValues(kalimat, lebarKremDasar, 0f);

        // Jika kalimat panjang melebihi tinggi ruang krem, perbesar TINGGI panel ke atas (tanpa melebarkan ke samping agar tidak menabrak karakter)
        if (pref.y > tinggiKremDasar - 8f)
        {
            float tinggiPanelDibutuhkan = (pref.y + 18f) / 0.44f;
            ukuranAktual.y = Mathf.Clamp(Mathf.Max(ukuranDasar.y, tinggiPanelDibutuhkan), ukuranDasar.y, 465f);

            // Jaga agar batas bawah panel tidak menabrak tombol LANJUT (y sekitar -335)
            float batasAmanBawah = -318f;
            float tepiBawah = posisiAktual.y - (ukuranAktual.y * 0.5f);
            if (tepiBawah < batasAmanBawah)
            {
                posisiAktual.y += (batasAmanBawah - tepiBawah);
            }
        }

        activeDialogText.fontSize = fontSizeSebelumnya;
        activeDialogText.enableAutoSizing = autoSizeSebelumnya;

        SesuaikanGeometriPanelPembicara(
            panelAktif,
            nameAktif,
            activeDialogText,
            posisiAktual,
            ukuranAktual,
            sedangRaka
        );
    }

    private static void SesuaikanGeometriPanelPembicara(
        GameObject panelInduk,
        TMP_Text nameText,
        TMP_Text dialogText,
        Vector2 posisiBg,
        Vector2 ukuranBg,
        bool badgeDiKiri
    )
    {
        if (panelInduk == null)
        {
            return;
        }

        RectTransform rtPanel = panelInduk.GetComponent<RectTransform>();
        if (rtPanel != null && rtPanel.anchorMin == Vector2.zero && rtPanel.anchorMax == Vector2.one)
        {
            rtPanel.anchoredPosition = Vector2.zero;
            rtPanel.sizeDelta = Vector2.zero;
        }

        Transform bgTrans = panelInduk.transform.Find("DialogBG");
        if (bgTrans == null && nameText != null && nameText.transform.parent != panelInduk.transform)
        {
            bgTrans = nameText.transform.parent;
        }

        RectTransform rtBg = bgTrans != null ? bgTrans.GetComponent<RectTransform>() : null;
        if (rtBg != null)
        {
            rtBg.anchorMin = new Vector2(0.5f, 0.5f);
            rtBg.anchorMax = new Vector2(0.5f, 0.5f);
            rtBg.pivot = new Vector2(0.5f, 0.5f);
            rtBg.anchoredPosition = posisiBg;
            rtBg.sizeDelta = ukuranBg;
        }

        if (nameText != null && nameText.rectTransform != null && rtBg != null && nameText.transform.parent == rtBg)
        {
            RectTransform rtName = nameText.rectTransform;
            rtName.anchorMin = new Vector2(0.5f, 0.5f);
            rtName.anchorMax = new Vector2(0.5f, 0.5f);
            rtName.pivot = new Vector2(0.5f, 0.5f);

            float normX = badgeDiKiri ? -0.29f : 0.282f;
            float normY = badgeDiKiri ? 0.285f : 0.27f;
            rtName.anchoredPosition = new Vector2(normX * ukuranBg.x, normY * ukuranBg.y);
            rtName.sizeDelta = new Vector2(0.255f * ukuranBg.x, 0.175f * ukuranBg.y);
        }

        if (dialogText != null && dialogText.rectTransform != null)
        {
            RectTransform rtText = dialogText.rectTransform;
            rtText.anchorMin = new Vector2(0.5f, 0.5f);
            rtText.anchorMax = new Vector2(0.5f, 0.5f);
            rtText.pivot = new Vector2(0.5f, 0.5f);

            // Area krem aman di dalam bingkai hijau (menghindari badge nama di atas dan semak hijau di kiri bawah)
            Vector2 offsetKrem = new Vector2(0.015f * ukuranBg.x, -0.088f * ukuranBg.y);
            Vector2 ukuranKrem = new Vector2(0.80f * ukuranBg.x, 0.44f * ukuranBg.y);

            if (rtBg != null && rtText.parent == rtBg)
            {
                rtText.anchoredPosition = offsetKrem;
            }
            else
            {
                rtText.anchoredPosition = posisiBg + offsetKrem;
            }

            rtText.sizeDelta = ukuranKrem;
        }
    }


    // =========================================
    // ON ENABLE
    // =========================================

    private void OnEnable()
    {
        if (cutsceneController != null)
        {
            cutsceneController.onIntroCutsceneSelesai
                .RemoveListener(MulaiDialog);

            cutsceneController.onIntroCutsceneSelesai
                .AddListener(MulaiDialog);
        }

        if (nextButton != null)
        {
            nextButton.onClick.RemoveListener(NextDialogue);

            nextButton.onClick.AddListener(NextDialogue);
        }
    }


    // =========================================
    // START
    // =========================================

    private void Start()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (rakaDialogPanel != null)
            rakaDialogPanel.SetActive(false);

        if (gepiDialogPanel != null)
            gepiDialogPanel.SetActive(false);

        if (rakaDialogText != null)
            rakaDialogText.text = "";

        if (gepiDialogText != null)
            gepiDialogText.text = "";

        SesuaikanUkuranKarakterDialog();
        Sprite spriteAwalPemain = AmbilEkspresiAwalPemain();
        if (rakaImage != null && spriteAwalPemain != null)
        {
            rakaImage.sprite = spriteAwalPemain;
            rakaImage.preserveAspect = true;
        }

        PeriksaReferensi();
    }


    // =========================================
    // PEMERIKSAAN REFERENSI
    // =========================================

    private void PeriksaReferensi()
    {
        if (cutsceneController == null)
            Debug.LogError("Cutscene Controller belum dihubungkan!");

        if (dialoguePanel == null)
            Debug.LogError("Dialogue Panel belum dihubungkan!");

        if (rakaDialogPanel == null)
            Debug.LogError("Raka Dialog Panel belum dihubungkan!");

        if (gepiDialogPanel == null)
            Debug.LogError("Gepi Dialog Panel belum dihubungkan!");

        if (rakaNameText == null)
            Debug.LogError("Raka Name Text belum dihubungkan!");

        if (gepiNameText == null)
            Debug.LogError("Gepi Name Text belum dihubungkan!");

        if (rakaDialogText == null)
            Debug.LogError("Raka Dialog Text belum dihubungkan!");

        if (gepiDialogText == null)
            Debug.LogError("Gepi Dialog Text belum dihubungkan!");

        if (nextButton == null)
            Debug.LogError("Next Button belum dihubungkan!");

        if (rakaImage == null)
            Debug.LogError("Image Raka belum dihubungkan!");

        if (gepiImage == null)
            Debug.LogError("Image Gepi belum dihubungkan!");
    }


    // =========================================
    // MEMULAI DIALOG
    // =========================================

    public void MulaiDialog()
    {
        if (dialogSudahDimulai)
            return;

        if (daftarDialog == null || daftarDialog.Count == 0)
        {
            Debug.LogError("Daftar percakapan masih kosong!");
            return;
        }

        dialogSudahDimulai = true;

        currentIndex = 0;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        if (nextButton != null)
        {
            nextButton.gameObject.SetActive(true);
            nextButton.interactable = true;
        }

        SesuaikanUkuranKarakterDialog();
        Sprite spriteAwalPemain = AmbilEkspresiAwalPemain();
        if (rakaImage != null && spriteAwalPemain != null)
        {
            rakaImage.sprite = spriteAwalPemain;
            rakaImage.preserveAspect = true;
        }

        if (gepiImage != null && ekspresiAwalGepi != null)
            gepiImage.sprite = ekspresiAwalGepi;

        TampilkanDialog();

        Debug.Log("Percakapan Raka dan Gepi dimulai!");
    }


    // =========================================
    // MENAMPILKAN DIALOG
    // =========================================

    private void TampilkanDialog()
    {
        if (currentIndex < 0 ||
            currentIndex >= daftarDialog.Count)
            return;

        DialogLineLevel1 data =
            daftarDialog[currentIndex];

        bool rakaSpeaking =
            data.pembicara == PembicaraLevel1.Raka;

        bool gepiSpeaking =
            data.pembicara == PembicaraLevel1.Gepi;


        // -------------------------------------
        // PERGANTIAN PANEL
        // -------------------------------------

        if (rakaDialogPanel != null)
            rakaDialogPanel.SetActive(rakaSpeaking);

        if (gepiDialogPanel != null)
            gepiDialogPanel.SetActive(gepiSpeaking);


        // -------------------------------------
        // NAMA KARAKTER
        // -------------------------------------

        string namaPemain = PlayerPrefs.GetString("NamaPemain", "Raka").Trim();
        if (string.IsNullOrEmpty(namaPemain))
        {
            namaPemain = "Raka";
        }

        if (rakaNameText != null)
            rakaNameText.text = rakaSpeaking ? namaPemain.ToUpper() : "";

        if (gepiNameText != null)
            gepiNameText.text = gepiSpeaking ? "GEPI" : "";


        // -------------------------------------
        // EKSPRESI KARAKTER
        // -------------------------------------

        Sprite ekspresiPemain = AmbilEkspresiDialogPemain(data);
        if (rakaImage != null && ekspresiPemain != null)
        {
            rakaImage.sprite = ekspresiPemain;
            rakaImage.preserveAspect = true;
        }

        if (gepiImage != null && data.ekspresiGepi != null)
            gepiImage.sprite = data.ekspresiGepi;


        // -------------------------------------
        // PILIH DIALOG TEXT SESUAI PEMBICARA
        // -------------------------------------

        if (rakaSpeaking)
        {
            activeDialogText = rakaDialogText;
        }
        else
        {
            activeDialogText = gepiDialogText;
        }


        // -------------------------------------
        // KOSONGKAN TEKS PANEL LAIN
        // -------------------------------------

        if (rakaDialogText != null)
            rakaDialogText.text = "";

        if (gepiDialogText != null)
            gepiDialogText.text = "";


        // -------------------------------------
        // ATUR TOMBOL
        // -------------------------------------

        if (nextButtonLabel != null)
        {
            bool dialogTerakhir =
                currentIndex == daftarDialog.Count - 1;

            nextButtonLabel.text =
                dialogTerakhir
                ? finalButtonText
                : normalButtonText;
        }


        // -------------------------------------
        // JALANKAN TYPEWRITER (SESUAIKAN NAMA PEMAIN)
        // -------------------------------------

        string kalimatDialog = SesuaikanNamaPemain(data.isiDialog, namaPemain);
        MulaiEfekMengetik(kalimatDialog);


        Debug.Log(
            "Dialog " + (currentIndex + 1) +
            "/" + daftarDialog.Count +
            " | Pembicara: " + data.pembicara
        );
    }


    // =========================================
    // SESUAIKAN NAMA PEMAIN DI TEKS DIALOG
    // =========================================

    private string SesuaikanNamaPemain(string teksAsli, string namaPemain)
    {
        if (string.IsNullOrEmpty(teksAsli))
            return "";

        // Gunakan Regex \b (word boundary) agar hanya mengganti kata utuh "Raka"
        // dan tidak mengubah kata seperti "berserakan" atau "gerakan"
        string hasil = teksAsli
            .Replace("{nama}", namaPemain)
            .Replace("{Nama}", namaPemain)
            .Replace("{NAMA}", namaPemain.ToUpper());

        hasil = Regex.Replace(hasil, @"\bRaka\b", namaPemain);
        hasil = Regex.Replace(hasil, @"\bRAKA\b", namaPemain.ToUpper());

        // Rapikan enter/baris baru atau spasi ganda dari Inspector agar kalimat mengalir rapi
        hasil = Regex.Replace(hasil, @"\s+", " ").Trim();

        return hasil;
    }


    // =========================================
    // MEMULAI TYPEWRITER
    // =========================================

    private void MulaiEfekMengetik(string kalimat)
    {
        HentikanEfekMengetik();

        if (activeDialogText == null)
        {
            Debug.LogError("Dialog Text aktif belum ditemukan!");
            return;
        }

        SesuaikanUkuranPanelDenganKalimat(kalimat);

        activeDialogText.text = kalimat;

        activeDialogText.maxVisibleCharacters = 0;

        activeDialogText.ForceMeshUpdate();

        typingCoroutine =
            StartCoroutine(JalankanTypewriter());
    }


    // =========================================
    // PROSES TYPEWRITER
    // =========================================

    private IEnumerator JalankanTypewriter()
    {
        isTyping = true;

        activeDialogText.ForceMeshUpdate();

        int totalKarakter =
            activeDialogText.textInfo.characterCount;

        float jeda =
            1f / Mathf.Max(1f, charactersPerSecond);

        // Jika mode audio panjang (loop berkelanjutan), mulai putar saat kalimat mulai diketik
        if (modeSuaraPanjangLoop && suaraKetik != null && audioSourceKetik != null)
        {
            audioSourceKetik.clip = suaraKetik;
            audioSourceKetik.loop = true;
            audioSourceKetik.pitch = 1f;
            audioSourceKetik.volume = volumeSuaraKetik;
            audioSourceKetik.Play();
        }

        int intervalHuruf = Mathf.Max(1, bunyiTiapBerapaHuruf);
        int penghitungHurufBunyi = 0;

        for (int i = 1; i <= totalKarakter; i++)
        {
            activeDialogText.maxVisibleCharacters = i;

            // Jika mode audio pendek per huruf (loop == false)
            if (!modeSuaraPanjangLoop && suaraKetik != null && audioSourceKetik != null)
            {
                char huruf = ' ';
                if (i - 1 < activeDialogText.textInfo.characterInfo.Length)
                {
                    huruf = activeDialogText.textInfo.characterInfo[i - 1].character;
                }
                else if (!string.IsNullOrEmpty(activeDialogText.text) && i - 1 < activeDialogText.text.Length)
                {
                    huruf = activeDialogText.text[i - 1];
                }

                if (!char.IsWhiteSpace(huruf))
                {
                    if (penghitungHurufBunyi % intervalHuruf == 0)
                    {
                        audioSourceKetik.pitch = Random.Range(0.95f, 1.05f);
                        audioSourceKetik.PlayOneShot(suaraKetik, volumeSuaraKetik);
                    }
                    penghitungHurufBunyi++;
                }
            }

            if (i < totalKarakter)
            {
                yield return new WaitForSecondsRealtime(jeda);
            }
        }

        // Pastikan seluruh kalimat terlihat & hentikan suara ketik tepat saat selesai
        activeDialogText.maxVisibleCharacters =
            totalKarakter;

        HentikanSuaraKetik();

        isTyping = false;

        typingCoroutine = null;

        Debug.Log("Pengetikan dialog selesai!");
    }


    // =========================================
    // HENTIKAN TYPEWRITER & SUARA KETIK
    // =========================================

    private void HentikanSuaraKetik()
    {
        if (audioSourceKetik != null)
        {
            audioSourceKetik.Stop();
            audioSourceKetik.loop = false;
        }
    }

    private void HentikanEfekMengetik()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        HentikanSuaraKetik();

        isTyping = false;
    }


    // =========================================
    // TAMPILKAN SELURUH KALIMAT
    // =========================================

    private void TampilkanSemuaTeks()
    {
        if (activeDialogText == null)
            return;

        HentikanEfekMengetik();

        activeDialogText.ForceMeshUpdate();

        activeDialogText.maxVisibleCharacters =
            activeDialogText.textInfo.characterCount;

        Debug.Log("Seluruh dialog ditampilkan.");
    }


    // =========================================
    // TOMBOL LANJUT
    // =========================================

    public void NextDialogue()
    {
        if (!dialogSudahDimulai)
            return;

        if (currentIndex < 0 ||
            currentIndex >= daftarDialog.Count)
            return;


        // Jika teks masih berjalan:
        // Klik pertama langsung menampilkan semuanya.
        if (isTyping && clickToRevealText)
        {
            TampilkanSemuaTeks();
            return;
        }


        if (string.IsNullOrWhiteSpace(
            daftarDialog[currentIndex].isiDialog))
        {
            Debug.LogWarning("Isi dialog belum diisi!");
            return;
        }


        // Pindah ke dialog berikutnya
        if (currentIndex + 1 < daftarDialog.Count)
        {
            currentIndex++;

            TampilkanDialog();
        }
        else
        {
            MasukKeMateri();
        }
    }


    // =========================================
    // PINDAH KE MATERI
    // =========================================

    private void MasukKeMateri()
    {
        if (string.IsNullOrWhiteSpace(nextSceneName))
        {
            Debug.LogError("Nama scene materi belum diisi!");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogError(
                "Scene " + nextSceneName +
                " belum terdaftar di Build Profiles!"
            );

            return;
        }

        dialogSudahDimulai = false;

        HentikanEfekMengetik();

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        Debug.Log("Masuk ke Materi Level 1.");

        SceneManager.LoadScene(nextSceneName);
    }


    // =========================================
    // ON DISABLE & ON DESTROY
    // =========================================

    private void OnDisable()
    {
        HentikanEfekMengetik();
        HentikanSuaraKetik();

        if (cutsceneController != null)
        {
            cutsceneController.onIntroCutsceneSelesai
                .RemoveListener(MulaiDialog);
        }

        if (nextButton != null)
        {
            nextButton.onClick.RemoveListener(NextDialogue);
        }
    }

    private void OnDestroy()
    {
        HentikanEfekMengetik();
        HentikanSuaraKetik();
    }
}
