using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelectController : MonoBehaviour
{
    public const string PREF_LEVEL_TERBUKA = "LevelTerbuka";

    [Header("Tombol Kartu Level")]
    public Button Btnlevel1;
    public Button Btnlevel2;
    public Button Btnlevel3;
    public Button Btnlevel4;

    [Header("Overlay & Gembok Level Terkunci")]
    public GameObject gembok2;
    public GameObject gembok3;
    public GameObject gembok4;

    [Tooltip("Warna overlay gelap untuk menutupi kartu level yang masih terkunci")]
    public Color warnaOverlayTerkunci = new Color(0f, 0f, 0f, 0.58f);

    [Header("Navigasi Kembali")]
    public Button buttonBack;
    public string namaSceneKembali = "InputNama";

    [Header("Bintang Perolehan Tiap Level")]
    [Tooltip("Sprite bintang (Bintang_1) yang akan diwarnai kuning di atas slot bintang kartu level")]
    public Sprite spriteBintang;
    public Color warnaBintangDiperoleh = new Color(1f, 0.84f, 0f, 1f);
    [Tooltip("Posisi 3 slot bintang relatif terhadap tengah kartu level (ukuran kartu 350 x 500)")]
    public Vector2[] posisiSlotBintang = new Vector2[]
    {
        new Vector2(-68.5f, -149.8f),
        new Vector2(2.7f, -149.8f),
        new Vector2(74f, -149.8f)
    };
    public Vector2 ukuranBintang = new Vector2(52f, 50f);

    public const string PREF_BINTANG_LEVEL = "BintangLevel";

    /// <summary>
    /// Mengambil jumlah bintang terbaik (0-3) yang pernah diperoleh pemain pada suatu level.
    /// </summary>
    public static int GetBintangLevel(int nomorLevel)
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(PREF_BINTANG_LEVEL + nomorLevel, 0), 0, 3);
    }

    /// <summary>
    /// Menyimpan perolehan bintang suatu level. Hanya disimpan jika lebih tinggi dari rekor sebelumnya.
    /// </summary>
    public static void SimpanBintangLevel(int nomorLevel, int jumlahBintang)
    {
        if (nomorLevel < 1) return;

        jumlahBintang = Mathf.Clamp(jumlahBintang, 0, 3);
        if (jumlahBintang > GetBintangLevel(nomorLevel))
        {
            PlayerPrefs.SetInt(PREF_BINTANG_LEVEL + nomorLevel, jumlahBintang);
            PlayerPrefs.Save();
            Debug.Log("[LevelSelectController] Rekor baru Level " + nomorLevel + ": " + jumlahBintang + " bintang.");
        }
    }

    /// <summary>
    /// Mengambil level tertinggi yang sudah terbuka saat ini (default minimal Level 1).
    /// </summary>
    public static int GetLevelTerbuka()
    {
        return Mathf.Max(1, PlayerPrefs.GetInt(PREF_LEVEL_TERBUKA, 1));
    }

    /// <summary>
    /// Membuka level selanjutnya setelah pemain menyelesaikan suatu level.
    /// Contoh: SelesaikanLevel(1) membuka Level 2; SelesaikanLevel(2) membuka Level 3, dst.
    /// </summary>
    public static void SelesaikanLevel(int levelYangSelesai)
    {
        if (levelYangSelesai < 1) return;

        int levelBerikutnya = levelYangSelesai + 1;
        int levelSaatIniTerbuka = GetLevelTerbuka();

        if (levelBerikutnya > levelSaatIniTerbuka)
        {
            PlayerPrefs.SetInt(PREF_LEVEL_TERBUKA, levelBerikutnya);
            PlayerPrefs.Save();
            Debug.Log("[LevelSelectController] Level " + levelYangSelesai + " selesai! Level " + levelBerikutnya + " sekarang TERBUKA.");
        }
    }

    /// <summary>
    /// Mendeteksi nomor level secara otomatis dari nama scene (misal "Level1_Kuis" -> 1, "Level2_Game" -> 2).
    /// </summary>
    public static int DeteksiNomorLevelDariNamaScene(string namaScene)
    {
        if (string.IsNullOrEmpty(namaScene)) return 0;

        int idx = namaScene.IndexOf("Level", System.StringComparison.OrdinalIgnoreCase);
        if (idx >= 0)
        {
            int i = idx + 5;
            while (i < namaScene.Length && namaScene[i] == ' ') i++;

            int startDigit = i;
            while (i < namaScene.Length && char.IsDigit(namaScene[i])) i++;

            if (i > startDigit && int.TryParse(namaScene.Substring(startDigit, i - startDigit), out int nomorLevel))
            {
                return nomorLevel;
            }
        }

        return 0;
    }

    /// <summary>
    /// Membuka level selanjutnya berdasarkan scene yang sedang aktif.
    /// </summary>
    public static void SelesaikanLevelDariSceneAktif()
    {
        string namaScene = SceneManager.GetActiveScene().name;
        int nomorLevel = DeteksiNomorLevelDariNamaScene(namaScene);
        if (nomorLevel >= 1)
        {
            SelesaikanLevel(nomorLevel);
        }
    }

    private void Awake()
    {
        CariReferensiOtomatis();
        SiapkanTombolBack();
    }

    private void OnEnable()
    {
        UpdateTombolLevel();
    }

    private void Start()
    {
        Time.timeScale = 1f;
        UpdateTombolLevel();
    }

    private void CariReferensiOtomatis()
    {
        if (Btnlevel1 == null)
        {
            GameObject obj = GameObject.Find("Btnlevel1");
            if (obj != null) Btnlevel1 = obj.GetComponent<Button>();
        }
        if (Btnlevel2 == null)
        {
            GameObject obj = GameObject.Find("Btnlevel2");
            if (obj != null) Btnlevel2 = obj.GetComponent<Button>();
        }
        if (Btnlevel3 == null)
        {
            GameObject obj = GameObject.Find("Btnlevel3");
            if (obj != null) Btnlevel3 = obj.GetComponent<Button>();
        }
        if (Btnlevel4 == null)
        {
            GameObject obj = GameObject.Find("Btnlevel4");
            if (obj != null) Btnlevel4 = obj.GetComponent<Button>();
        }

        if (gembok2 == null && Btnlevel2 != null)
        {
            gembok2 = CariOverlayPadaTombol(Btnlevel2.transform);
        }
        if (gembok3 == null && Btnlevel3 != null)
        {
            gembok3 = CariOverlayPadaTombol(Btnlevel3.transform);
        }
        if (gembok4 == null && Btnlevel4 != null)
        {
            gembok4 = CariOverlayPadaTombol(Btnlevel4.transform);
        }
    }

    private GameObject CariOverlayPadaTombol(Transform tombolTransform)
    {
        if (tombolTransform == null || tombolTransform.childCount == 0) return null;

        for (int i = 0; i < tombolTransform.childCount; i++)
        {
            Transform child = tombolTransform.GetChild(i);
            if (child != null && child.name.IndexOf("Overlay", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return child.gameObject;
            }
        }

        return tombolTransform.GetChild(0).gameObject;
    }

    private void SiapkanTombolBack()
    {
        if (buttonBack == null)
        {
            GameObject objBack = GameObject.Find("bottonback");
            if (objBack == null)
            {
                objBack = GameObject.Find("buttonback");
            }

            if (objBack != null)
            {
                buttonBack = objBack.GetComponent<Button>();
            }
        }

        if (buttonBack != null)
        {
            buttonBack.onClick = new Button.ButtonClickedEvent();
            buttonBack.onClick.AddListener(KembaliKeInputNama);
        }
    }

    public void UpdateTombolLevel()
    {
        int terbuka = GetLevelTerbuka();

        AturTombol(Btnlevel1, terbuka >= 1, null);
        AturTombol(Btnlevel2, terbuka >= 2, ref gembok2);
        AturTombol(Btnlevel3, terbuka >= 3, ref gembok3);
        AturTombol(Btnlevel4, terbuka >= 4, ref gembok4);

        TampilkanBintangKartu(Btnlevel1, 1);
        TampilkanBintangKartu(Btnlevel2, 2);
        TampilkanBintangKartu(Btnlevel3, 3);
        TampilkanBintangKartu(Btnlevel4, 4);
    }

    private void TampilkanBintangKartu(Button tombol, int nomorLevel)
    {
        if (tombol == null) return;

#if UNITY_EDITOR
        if (spriteBintang == null)
        {
            spriteBintang = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel/Level 1/Bintang_1.png");
        }
#endif

        // Level terkunci tidak menampilkan bintang perolehan
        int jumlahBintang = (GetLevelTerbuka() >= nomorLevel) ? GetBintangLevel(nomorLevel) : 0;

        Transform wadah = tombol.transform.Find("BintangPerolehan");
        if (wadah == null)
        {
            GameObject objWadah = new GameObject("BintangPerolehan", typeof(RectTransform));
            objWadah.layer = tombol.gameObject.layer;
            wadah = objWadah.transform;
            wadah.SetParent(tombol.transform, false);

            RectTransform rtWadah = (RectTransform)wadah;
            rtWadah.anchorMin = new Vector2(0.5f, 0.5f);
            rtWadah.anchorMax = new Vector2(0.5f, 0.5f);
            rtWadah.pivot = new Vector2(0.5f, 0.5f);
            rtWadah.anchoredPosition = Vector2.zero;
            rtWadah.sizeDelta = new Vector2(350f, 500f);
        }

        // Bintang berada tepat di atas gambar kartu, namun di bawah OverlayKunci
        wadah.SetSiblingIndex(0);

        for (int i = 0; i < 3; i++)
        {
            string namaBintang = "Bintang_" + (i + 1);
            Transform tStar = wadah.Find(namaBintang);
            if (tStar == null)
            {
                GameObject objStar = new GameObject(namaBintang, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                objStar.layer = tombol.gameObject.layer;
                tStar = objStar.transform;
                tStar.SetParent(wadah, false);
            }

            RectTransform rtStar = (RectTransform)tStar;
            rtStar.anchorMin = new Vector2(0.5f, 0.5f);
            rtStar.anchorMax = new Vector2(0.5f, 0.5f);
            rtStar.pivot = new Vector2(0.5f, 0.5f);
            Vector2 pos = (posisiSlotBintang != null && i < posisiSlotBintang.Length) ? posisiSlotBintang[i] : Vector2.zero;
            rtStar.anchoredPosition = pos;
            rtStar.sizeDelta = ukuranBintang;
            rtStar.localScale = Vector3.one;

            Image imgStar = tStar.GetComponent<Image>();
            imgStar.sprite = spriteBintang;
            imgStar.preserveAspect = true;
            imgStar.raycastTarget = false;
            imgStar.color = warnaBintangDiperoleh;

            // Hanya bintang yang diperoleh yang ditampilkan (kuning); sisanya tetap slot kosong bawaan kartu
            tStar.gameObject.SetActive(i < jumlahBintang && spriteBintang != null);
        }
    }

    private void AturTombol(Button tombol, bool terbuka, GameObject overlayKunci)
    {
        GameObject tempOverlay = overlayKunci;
        AturTombol(tombol, terbuka, ref tempOverlay);
    }

    private void AturTombol(Button tombol, bool terbuka, ref GameObject overlayKunci)
    {
        if (tombol == null) return;

        // Matikan tint bawaan Unity supaya kartu level tetap tajam (tidak transparan/blur)
        tombol.transition = Selectable.Transition.None;

        Image gambarKartu = tombol.GetComponent<Image>();
        if (gambarKartu != null)
        {
            gambarKartu.color = Color.white;
            gambarKartu.canvasRenderer.SetColor(Color.white);
        }

        tombol.interactable = terbuka;

        if (!terbuka && overlayKunci == null)
        {
            overlayKunci = CariOverlayPadaTombol(tombol.transform);
            if (overlayKunci == null)
            {
                overlayKunci = new GameObject("OverlayKunci", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                overlayKunci.layer = tombol.gameObject.layer;
                overlayKunci.transform.SetParent(tombol.transform, false);
            }
        }

        if (overlayKunci == null) return;

        if (!terbuka)
        {
            overlayKunci.SetActive(true);
            overlayKunci.transform.SetAsLastSibling();

            // Penuhi seluruh area kartu level agar overlay gelap menutup kartu secara utuh
            RectTransform rtOverlay = overlayKunci.GetComponent<RectTransform>();
            if (rtOverlay != null)
            {
                rtOverlay.anchorMin = Vector2.zero;
                rtOverlay.anchorMax = Vector2.one;
                rtOverlay.pivot = new Vector2(0.5f, 0.5f);
                rtOverlay.anchoredPosition = Vector2.zero;
                rtOverlay.sizeDelta = Vector2.zero;
                rtOverlay.localScale = Vector3.one;
            }

            // Gunakan sprite siluet kartu yang sama dengan warna hitam semi-transparan
            // sehingga penggelapan mengikuti lekukan bentuk kartu dengan rapi tanpa kotak hitam di luar kartu
            Image imgOverlay = overlayKunci.GetComponent<Image>();
            if (imgOverlay == null)
            {
                imgOverlay = overlayKunci.AddComponent<Image>();
            }

            imgOverlay.enabled = true;
            if (gambarKartu != null && gambarKartu.sprite != null)
            {
                imgOverlay.sprite = gambarKartu.sprite;
                imgOverlay.type = gambarKartu.type;
                imgOverlay.preserveAspect = gambarKartu.preserveAspect;
            }

            Color warnaGelap = warnaOverlayTerkunci;
            if (warnaGelap.a <= 0.05f)
            {
                warnaGelap = new Color(0f, 0f, 0f, 0.58f);
            }

            imgOverlay.color = warnaGelap;
            imgOverlay.canvasRenderer.SetColor(Color.white);
            imgOverlay.canvasRenderer.SetAlpha(1f);
            imgOverlay.raycastTarget = false;

            // Pastikan ikon gembok di atas overlay tetap aktif dan terang (putih penuh)
            for (int i = 0; i < overlayKunci.transform.childCount; i++)
            {
                Transform child = overlayKunci.transform.GetChild(i);
                if (child == null) continue;

                child.gameObject.SetActive(true);

                RectTransform rtChild = child.GetComponent<RectTransform>();
                if (rtChild != null)
                {
                    rtChild.anchorMin = new Vector2(0.5f, 0.5f);
                    rtChild.anchorMax = new Vector2(0.5f, 0.5f);
                    rtChild.anchoredPosition = Vector2.zero;
                }

                Image imgChild = child.GetComponent<Image>();
                if (imgChild != null)
                {
                    imgChild.enabled = true;
                    imgChild.color = Color.white;
                    imgChild.canvasRenderer.SetColor(Color.white);
                    imgChild.raycastTarget = false;
                }
            }
        }
        else
        {
            overlayKunci.SetActive(false);
        }
    }

    private void BukaSceneLevel(int nomorLevel)
    {
        Time.timeScale = 1f;

        string[] kandidatScene = new string[]
        {
            "Level" + nomorLevel + "_Cutscene",
            "Level" + nomorLevel + "_Materi",
            "Level" + nomorLevel + "_Game",
            "Level" + nomorLevel
        };

        foreach (string namaScene in kandidatScene)
        {
            if (Application.CanStreamedLevelBeLoaded(namaScene))
            {
                SceneManager.LoadScene(namaScene);
                return;
            }
        }

        Debug.LogWarning("[LevelSelectController] Scene untuk Level " + nomorLevel + " belum terdaftar di Build Settings!");
    }

    public void OnLevel1()
    {
        if (GetLevelTerbuka() >= 1)
        {
            BukaSceneLevel(1);
        }
    }

    public void OnLevel2()
    {
        if (GetLevelTerbuka() >= 2)
        {
            BukaSceneLevel(2);
        }
    }

    public void OnLevel3()
    {
        if (GetLevelTerbuka() >= 3)
        {
            BukaSceneLevel(3);
        }
    }

    public void OnLevel4()
    {
        if (GetLevelTerbuka() >= 4)
        {
            BukaSceneLevel(4);
        }
    }

    public void KembaliKeInputNama()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(namaSceneKembali);
    }

    public void KembaliKeMenuUtama()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuUtama");
    }

    [ContextMenu("Reset Progress Level (Hanya Level 1 Terbuka)")]
    public void ResetProgressLevel()
    {
        for (int i = 1; i <= 4; i++)
        {
            PlayerPrefs.DeleteKey(PREF_BINTANG_LEVEL + i);
        }
        PlayerPrefs.SetInt(PREF_LEVEL_TERBUKA, 1);
        PlayerPrefs.Save();
        UpdateTombolLevel();
        Debug.Log("[LevelSelectController] Progress direset: Hanya Level 1 yang terbuka.");
    }

    [ContextMenu("Buka Semua Level (Testing)")]
    public void BukaSemuaLevelTesting()
    {
        PlayerPrefs.SetInt(PREF_LEVEL_TERBUKA, 4);
        PlayerPrefs.Save();
        UpdateTombolLevel();
        Debug.Log("[LevelSelectController] Semua level (1-4) dibuka untuk testing.");
    }
}
