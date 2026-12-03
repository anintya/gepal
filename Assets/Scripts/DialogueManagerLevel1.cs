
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
        // 1. Rapikan properti teks dialog Raka (tanpa mengubah posisi/ukuran RectTransform dari Inspector)
        if (rakaDialogText != null)
        {
            rakaDialogText.margin = Vector4.zero;
            rakaDialogText.textWrappingMode = TextWrappingModes.Normal;
            rakaDialogText.overflowMode = TextOverflowModes.Overflow;
        }

        // 2. Rapikan properti teks dialog Gepi (tanpa mengubah posisi/ukuran RectTransform dari Inspector)
        if (gepiDialogText != null)
        {
            gepiDialogText.margin = Vector4.zero;
            gepiDialogText.textWrappingMode = TextWrappingModes.Normal;
            gepiDialogText.overflowMode = TextOverflowModes.Overflow;
        }

        // 3. Rapikan label nama Pemain (RakaNameText) agar tidak turun baris jika namanya panjang
        if (rakaNameText != null)
        {
            rakaNameText.margin = Vector4.zero;
            rakaNameText.textWrappingMode = TextWrappingModes.NoWrap;
            rakaNameText.enableAutoSizing = true;
            rakaNameText.fontSizeMin = 18f;
            rakaNameText.fontSizeMax = 36f;
        }

        // 4. Rapikan label nama Gepi (GepiNameText)
        if (gepiNameText != null)
        {
            gepiNameText.margin = Vector4.zero;
            gepiNameText.textWrappingMode = TextWrappingModes.NoWrap;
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
