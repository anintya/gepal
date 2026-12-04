using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public enum JenisKarakterPemain
{
    BelumDipilih = 0,
    Male = 1,
    Female = 2
}

public class PilihKarakterController : MonoBehaviour
{
    public const string PREF_KARAKTER = "KarakterTerpilih";
    public const string KARAKTER_MALE = "Male";
    public const string KARAKTER_FEMALE = "Female";

    [Header("1. Objek Karakter di Hierarchy")]
    public GameObject objekMale;
    public GameObject objekFemale;
    public Button tombolMale;
    public Button tombolFemale;

    [Header("2. Tombol Pilih (Abu & Aktif)")]
    [Tooltip("buttonpilih1 (abu-abu sebelum karakter dipilih)")]
    public GameObject buttonPilih1;

    [Tooltip("buttonpilih2 (hijau menyala setelah karakter dipilih)")]
    public Button buttonPilih2;

    [Header("3. Efek Visual Pilihan Karakter")]
    public float skalaSaatDipilih = 1.08f;
    public float skalaTidakDipilih = 0.94f;
    public Color warnaSaatDipilih = Color.white;
    public Color warnaTidakDipilih = new Color(0.65f, 0.65f, 0.65f, 0.92f);

    [Header("4. Navigasi Scene")]
    public Button buttonBack;
    public string namaSceneSelanjutnya = "InputNama";
    public string namaSceneKembali = "MenuUtama";

    private JenisKarakterPemain karakterDipilih = JenisKarakterPemain.BelumDipilih;
    private Image imageMale;
    private Image imageFemale;
    private RectTransform rectMale;
    private RectTransform rectFemale;
    private Vector3 skalaAwalMale = Vector3.one;
    private Vector3 skalaAwalFemale = Vector3.one;

    /// <summary>
    /// Mengecek apakah pemain memilih karakter Female. Default adalah Male jika belum pernah memilih.
    /// </summary>
    public static bool IsFemaleSelected()
    {
        string tersimpan = PlayerPrefs.GetString(PREF_KARAKTER, KARAKTER_MALE);
        return string.Equals(tersimpan, KARAKTER_FEMALE, System.StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Menyimpan pilihan karakter ("Male" atau "Female") ke PlayerPrefs.
    /// </summary>
    public static void SimpanPilihanKarakter(bool pilihFemale)
    {
        PlayerPrefs.SetString(PREF_KARAKTER, pilihFemale ? KARAKTER_FEMALE : KARAKTER_MALE);
        PlayerPrefs.Save();
    }

    private void Awake()
    {
        CariReferensiOtomatis();
        SiapkanKomponenKarakter();
        PasangListenerTombol();
    }

    private void Start()
    {
        Time.timeScale = 1f;
        karakterDipilih = JenisKarakterPemain.BelumDipilih;
        PerbaruiTampilanPilihan();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PasangSuaraKeSemuaTombol();
        }
    }

    private void CariReferensiOtomatis()
    {
        if (objekMale == null)
        {
            objekMale = GameObject.Find("male");
        }

        if (objekFemale == null)
        {
            objekFemale = GameObject.Find("female");
        }

        if (buttonPilih1 == null)
        {
            buttonPilih1 = GameObject.Find("buttonpilih1");
        }

        if (buttonPilih2 == null)
        {
            GameObject objBtn2 = GameObject.Find("buttonpilih2");
            if (objBtn2 != null)
            {
                buttonPilih2 = objBtn2.GetComponent<Button>();
            }
        }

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
    }

    private void SiapkanKomponenKarakter()
    {
        if (objekMale != null)
        {
            rectMale = objekMale.GetComponent<RectTransform>();
            if (rectMale != null)
            {
                skalaAwalMale = rectMale.localScale;
            }

            imageMale = objekMale.GetComponent<Image>();
            if (imageMale != null)
            {
                imageMale.raycastTarget = true;
            }

            if (tombolMale == null)
            {
                tombolMale = objekMale.GetComponent<Button>();
                if (tombolMale == null)
                {
                    tombolMale = objekMale.AddComponent<Button>();
                }
            }

            tombolMale.transition = Selectable.Transition.None;
            if (imageMale != null)
            {
                tombolMale.targetGraphic = imageMale;
            }
        }

        if (objekFemale != null)
        {
            rectFemale = objekFemale.GetComponent<RectTransform>();
            if (rectFemale != null)
            {
                skalaAwalFemale = rectFemale.localScale;
            }

            imageFemale = objekFemale.GetComponent<Image>();
            if (imageFemale != null)
            {
                imageFemale.raycastTarget = true;
            }

            if (tombolFemale == null)
            {
                tombolFemale = objekFemale.GetComponent<Button>();
                if (tombolFemale == null)
                {
                    tombolFemale = objekFemale.AddComponent<Button>();
                }
            }

            tombolFemale.transition = Selectable.Transition.None;
            if (imageFemale != null)
            {
                tombolFemale.targetGraphic = imageFemale;
            }
        }

        if (buttonPilih1 != null)
        {
            Button btn1 = buttonPilih1.GetComponent<Button>();
            if (btn1 != null)
            {
                btn1.transition = Selectable.Transition.None;
                ColorBlock cb = btn1.colors;
                cb.normalColor = Color.white;
                cb.disabledColor = Color.white;
                btn1.colors = cb;
                btn1.interactable = false;
            }

            Image img1 = buttonPilih1.GetComponent<Image>();
            if (img1 != null)
            {
                img1.color = Color.white;
                img1.canvasRenderer.SetColor(Color.white);
            }
        }
    }

    private void PasangListenerTombol()
    {
        if (tombolMale != null)
        {
            tombolMale.onClick.RemoveListener(PilihKarakterMale);
            tombolMale.onClick.AddListener(PilihKarakterMale);
        }

        if (tombolFemale != null)
        {
            tombolFemale.onClick.RemoveListener(PilihKarakterFemale);
            tombolFemale.onClick.AddListener(PilihKarakterFemale);
        }

        if (buttonPilih2 != null)
        {
            buttonPilih2.onClick = new Button.ButtonClickedEvent();
            buttonPilih2.onClick.AddListener(KonfirmasiPilihan);
        }

        if (buttonBack != null)
        {
            buttonBack.onClick = new Button.ButtonClickedEvent();
            buttonBack.onClick.AddListener(KembaliKeMenuUtama);
        }
    }

    public void PilihKarakterMale()
    {
        karakterDipilih = JenisKarakterPemain.Male;
        SimpanPilihanKarakter(false);
        PerbaruiTampilanPilihan();
    }

    public void PilihKarakterFemale()
    {
        karakterDipilih = JenisKarakterPemain.Female;
        SimpanPilihanKarakter(true);
        PerbaruiTampilanPilihan();
    }

    private void PerbaruiTampilanPilihan()
    {
        bool sudahMemilih = karakterDipilih != JenisKarakterPemain.BelumDipilih;

        // Tampilkan buttonpilih1 (abu-abu tajam tanpa pudar) jika belum memilih, dan buttonpilih2 (hijau menyala) setelah memilih
        if (buttonPilih1 != null)
        {
            buttonPilih1.SetActive(!sudahMemilih);
            if (!sudahMemilih)
            {
                Image img1 = buttonPilih1.GetComponent<Image>();
                if (img1 != null)
                {
                    img1.color = Color.white;
                    img1.canvasRenderer.SetColor(Color.white);
                }
            }
        }

        if (buttonPilih2 != null)
        {
            buttonPilih2.gameObject.SetActive(sudahMemilih);
            buttonPilih2.interactable = sudahMemilih;
        }

        if (!sudahMemilih)
        {
            if (rectMale != null) rectMale.localScale = skalaAwalMale;
            if (rectFemale != null) rectFemale.localScale = skalaAwalFemale;
            if (imageMale != null) imageMale.color = Color.white;
            if (imageFemale != null) imageFemale.color = Color.white;
            return;
        }

        bool isMale = karakterDipilih == JenisKarakterPemain.Male;

        if (rectMale != null)
        {
            rectMale.localScale = skalaAwalMale * (isMale ? skalaSaatDipilih : skalaTidakDipilih);
        }

        if (imageMale != null)
        {
            imageMale.color = isMale ? warnaSaatDipilih : warnaTidakDipilih;
        }

        if (rectFemale != null)
        {
            rectFemale.localScale = skalaAwalFemale * (!isMale ? skalaSaatDipilih : skalaTidakDipilih);
        }

        if (imageFemale != null)
        {
            imageFemale.color = !isMale ? warnaSaatDipilih : warnaTidakDipilih;
        }
    }

    public void KonfirmasiPilihan()
    {
        if (karakterDipilih == JenisKarakterPemain.BelumDipilih)
        {
            return;
        }

        SimpanPilihanKarakter(karakterDipilih == JenisKarakterPemain.Female);

        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(namaSceneSelanjutnya))
        {
            SceneManager.LoadScene(namaSceneSelanjutnya);
        }
    }

    public void KembaliKeMenuUtama()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(namaSceneKembali))
        {
            SceneManager.LoadScene(namaSceneKembali);
        }
    }
}
