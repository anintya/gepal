using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(Image))]
[RequireComponent(typeof(Button))]
public class EnergyHotspot : MonoBehaviour
{
    [Header("1. Informasi Hotspot Perangkat")]
    [Tooltip("Nama perangkat listrik (contoh: Lampu Kelas 5B, AC Lab Komputer)")]
    public string namaObjek = "Perangkat Listrik";

    [Tooltip("Centang jika ini titik pemborosan listrik di ruangan kosong. Kosongkan jika ini jebakan/decoy di ruangan terpakai.")]
    public bool isPemborosan = true;

    [Tooltip("Pesan singkat yang muncul saat pemain mengklik hotspot ini")]
    [TextArea(1, 3)]
    public string pesanFeedback = "Perangkat berhasil dimatikan!";

    [Header("2. Warna Debug (Hanya Tampil di Edit Mode / Scene View)")]
    [Tooltip("Warna kotak bantuan di Edit Mode untuk target pemborosan (hijau transparan)")]
    public Color warnaDebugPemborosan = new Color(0.10f, 0.85f, 0.25f, 0.38f);

    [Tooltip("Warna kotak bantuan di Edit Mode untuk jebakan/decoy (merah transparan)")]
    public Color warnaDebugJebakan = new Color(0.95f, 0.15f, 0.15f, 0.38f);

    [Tooltip("Matikan jika ingin menyembunyikan warna kotak bantuan sementara di Edit Mode")]
    public bool tampilkanWarnaDebugDiEditor = true;

    [Header("3. Pengaturan Efek Visual Otomatis (Runtime)")]
    [Tooltip("Aktifkan hanya jika ingin menampilkan kotak redup di belakang ikon centang. Default false agar tetap transparan tanpa kotakan.")]
    public bool tampilkanOverlayKotakPadam = false;

    [Tooltip("Warna overlay gelap semi-transparan saat perangkat pemborosan berhasil dimatikan")]
    public Color warnaOverlayPadam = new Color(0.05f, 0.08f, 0.14f, 0f);

    [Tooltip("Warna lencana lingkaran hijau ikon centang")]
    public Color warnaIkonCentang = new Color(0.14f, 0.78f, 0.28f, 0.96f);

    [Tooltip("Warna kedipan merah singkat saat pemain salah mengklik jebakan")]
    public Color warnaKedipJebakan = new Color(0.95f, 0.12f, 0.12f, 0.50f);

    [Tooltip("Durasi kedip merah saat salah klik jebakan (detik)")]
    public float durasiKedipMerah = 0.4f;

    [Tooltip("Cooldown klik pada jebakan agar tidak terjadi double-tap tak sengaja (detik)")]
    public float durasiCooldownJebakan = 0.6f;

    private Image gambarUtama;
    private Button tombol;
    private RectTransform rectTransform;

    private GameObject objekOverlayPadam;
    private Image gambarOverlayPadam;
    private GameObject objekIkonCentang;
    private Image gambarIkonCentang;
    private GameObject objekKedipMerah;
    private Image gambarKedipMerah;

    private bool sudahDimatikan = false;
    private bool sedangCooldown = false;
    private Coroutine coroutineKedip;
    private Coroutine coroutineCooldown;

    private static Sprite cacheSpriteCentangBulat;

    public bool SudahDimatikan => sudahDimatikan;
    public RectTransform HotspotRect => rectTransform != null ? rectTransform : (rectTransform = GetComponent<RectTransform>());

    private void Awake()
    {
        AmbilKomponenUtama();

        if (Application.isPlaying)
        {
            SiapkanModeRuntime();
        }
        else
        {
            TerapkanWarnaDebugEditor();
        }
    }

    private void OnEnable()
    {
        AmbilKomponenUtama();

        if (Application.isPlaying)
        {
            DaftarkanKlikTombol();
        }
        else
        {
            TerapkanWarnaDebugEditor();
        }
    }

    private void Start()
    {
        if (Application.isPlaying)
        {
            // Pastikan tepat saat game mulai kotak tombol transparan penuh (Alpha = 0)
            UbahGambarTombolTransparanPenuh();
        }
    }

    private void OnDisable()
    {
        if (Application.isPlaying && tombol != null)
        {
            tombol.onClick.RemoveListener(SaatHotspotDiklik);
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!Application.isPlaying)
        {
            AmbilKomponenUtama();
            TerapkanWarnaDebugEditor();
        }
    }

    private void OnDrawGizmos()
    {
        if (Application.isPlaying || !tampilkanWarnaDebugDiEditor)
        {
            return;
        }

        RectTransform rt = HotspotRect;
        if (rt == null)
        {
            return;
        }

        Vector3[] sudut = new Vector3[4];
        rt.GetWorldCorners(sudut);

        Gizmos.color = isPemborosan
            ? new Color(0.15f, 0.95f, 0.30f, 0.90f)
            : new Color(1.00f, 0.20f, 0.20f, 0.90f);

        Gizmos.DrawLine(sudut[0], sudut[1]);
        Gizmos.DrawLine(sudut[1], sudut[2]);
        Gizmos.DrawLine(sudut[2], sudut[3]);
        Gizmos.DrawLine(sudut[3], sudut[0]);
    }
#endif

    private void AmbilKomponenUtama()
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }

        if (gambarUtama == null)
        {
            gambarUtama = GetComponent<Image>();
        }

        if (tombol == null)
        {
            tombol = GetComponent<Button>();
        }
    }

    public void TerapkanWarnaDebugEditor()
    {
        if (gambarUtama == null)
        {
            return;
        }

        if (!tampilkanWarnaDebugDiEditor)
        {
            gambarUtama.color = new Color(1f, 1f, 1f, 0f);
            return;
        }

        gambarUtama.color = isPemborosan ? warnaDebugPemborosan : warnaDebugJebakan;
        gambarUtama.raycastTarget = true;

        if (tombol != null)
        {
            tombol.transition = Selectable.Transition.None;
            tombol.targetGraphic = gambarUtama;
        }
    }

    private void SiapkanModeRuntime()
    {
        sudahDimatikan = false;
        sedangCooldown = false;

        UbahGambarTombolTransparanPenuh();

        if (tombol != null)
        {
            tombol.transition = Selectable.Transition.None;
            tombol.interactable = true;
        }

        DaftarkanKlikTombol();
        BuatVisualFeedbackRuntimeJikaPerlu();
    }

    private void UbahGambarTombolTransparanPenuh()
    {
        if (gambarUtama != null)
        {
            Color transparan = gambarUtama.color;
            transparan.r = 1f;
            transparan.g = 1f;
            transparan.b = 1f;
            transparan.a = 0f;
            gambarUtama.color = transparan;
            gambarUtama.raycastTarget = true;
        }
    }

    private void DaftarkanKlikTombol()
    {
        if (tombol == null)
        {
            return;
        }

        tombol.onClick.RemoveListener(SaatHotspotDiklik);
        tombol.onClick.AddListener(SaatHotspotDiklik);
    }

    private void BuatVisualFeedbackRuntimeJikaPerlu()
    {
        // 1. Overlay gelap semi-transparan (efek perangkat sudah padam)
        if (objekOverlayPadam == null)
        {
            Transform existingPadam = transform.Find("OverlayPadam_Auto");
            if (existingPadam != null)
            {
                objekOverlayPadam = existingPadam.gameObject;
                gambarOverlayPadam = objekOverlayPadam.GetComponent<Image>();
            }
            else
            {
                objekOverlayPadam = new GameObject("OverlayPadam_Auto", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                objekOverlayPadam.layer = gameObject.layer;

                RectTransform rt = objekOverlayPadam.GetComponent<RectTransform>();
                rt.SetParent(transform, false);
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;

                gambarOverlayPadam = objekOverlayPadam.GetComponent<Image>();
                gambarOverlayPadam.raycastTarget = false;
            }
        }

        if (gambarOverlayPadam != null)
        {
            gambarOverlayPadam.color = warnaOverlayPadam;
        }
        if (objekOverlayPadam != null)
        {
            objekOverlayPadam.SetActive(false);
        }

        // 2. Ikon lencana centang hijau prosedural (tanpa memerlukan sprite eksternal)
        if (objekIkonCentang == null)
        {
            Transform existingCentang = transform.Find("IkonCentang_Auto");
            if (existingCentang != null)
            {
                objekIkonCentang = existingCentang.gameObject;
                gambarIkonCentang = objekIkonCentang.GetComponent<Image>();
            }
            else
            {
                objekIkonCentang = new GameObject("IkonCentang_Auto", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                objekIkonCentang.layer = gameObject.layer;

                RectTransform rt = objekIkonCentang.GetComponent<RectTransform>();
                rt.SetParent(transform, false);
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;

                float sisiHotspotTerkecil = rectTransform != null
                    ? Mathf.Min(Mathf.Max(48f, rectTransform.rect.width), Mathf.Max(48f, rectTransform.rect.height))
                    : 64f;
                float ukuranBadge = Mathf.Clamp(sisiHotspotTerkecil * 0.52f, 44f, 68f);
                rt.sizeDelta = new Vector2(ukuranBadge, ukuranBadge);

                gambarIkonCentang = objekIkonCentang.GetComponent<Image>();
                gambarIkonCentang.sprite = AmbilAtauBuatSpriteCentang();
                gambarIkonCentang.preserveAspect = true;
                gambarIkonCentang.raycastTarget = false;
            }
        }

        if (gambarIkonCentang != null)
        {
            gambarIkonCentang.color = Color.white;
        }
        if (objekIkonCentang != null)
        {
            objekIkonCentang.SetActive(false);
        }

        // 3. Overlay kedip merah untuk jebakan (decoy)
        if (objekKedipMerah == null)
        {
            Transform existingKedip = transform.Find("OverlayKedipMerah_Auto");
            if (existingKedip != null)
            {
                objekKedipMerah = existingKedip.gameObject;
                gambarKedipMerah = objekKedipMerah.GetComponent<Image>();
            }
            else
            {
                objekKedipMerah = new GameObject("OverlayKedipMerah_Auto", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                objekKedipMerah.layer = gameObject.layer;

                RectTransform rt = objekKedipMerah.GetComponent<RectTransform>();
                rt.SetParent(transform, false);
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;

                gambarKedipMerah = objekKedipMerah.GetComponent<Image>();
                gambarKedipMerah.raycastTarget = false;
            }
        }

        if (gambarKedipMerah != null)
        {
            gambarKedipMerah.color = warnaKedipJebakan;
        }
        if (objekKedipMerah != null)
        {
            objekKedipMerah.SetActive(false);
        }
    }

    public void SaatHotspotDiklik()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        // Cegah klik saat game pause atau sudah berakhir
        if (Time.timeScale <= 0f)
        {
            return;
        }

        if (Level2GameManager.Instance != null && !Level2GameManager.Instance.BolehInteraksiHotspot())
        {
            return;
        }

        if (isPemborosan)
        {
            if (sudahDimatikan)
            {
                return;
            }

            EksekusiKlikPemborosanBenar();
        }
        else
        {
            if (sedangCooldown)
            {
                return;
            }

            EksekusiKlikJebakanSalah();
        }
    }

    private void EksekusiKlikPemborosanBenar()
    {
        sudahDimatikan = true;

        if (tombol != null)
        {
            tombol.interactable = false;
        }

        if (gambarUtama != null)
        {
            gambarUtama.raycastTarget = false;
        }

        BuatVisualFeedbackRuntimeJikaPerlu();

        if (objekOverlayPadam != null)
        {
            if (tampilkanOverlayKotakPadam && warnaOverlayPadam.a > 0.001f)
            {
                if (gambarOverlayPadam != null)
                {
                    gambarOverlayPadam.color = warnaOverlayPadam;
                }
                objekOverlayPadam.SetActive(true);
            }
            else
            {
                objekOverlayPadam.SetActive(false);
            }
        }

        if (objekIkonCentang != null)
        {
            objekIkonCentang.SetActive(true);
            StartCoroutine(AnimasiPopIkonCentang(objekIkonCentang.transform));
        }

        if (Level2GameManager.Instance != null)
        {
            Level2GameManager.Instance.LaporHotspotPemborosanDitemukan(this);
        }
        else
        {
            string teks = string.IsNullOrWhiteSpace(pesanFeedback) ? "+25" : ("+25\n" + pesanFeedback);
            FloatingFeedbackText.SpawnDariHotspot(HotspotRect, teks, true);
        }
    }

    private void EksekusiKlikJebakanSalah()
    {
        BuatVisualFeedbackRuntimeJikaPerlu();

        if (coroutineCooldown != null)
        {
            StopCoroutine(coroutineCooldown);
        }
        coroutineCooldown = StartCoroutine(JalankanCooldownJebakan());

        if (coroutineKedip != null)
        {
            StopCoroutine(coroutineKedip);
        }
        coroutineKedip = StartCoroutine(AnimasiKedipMerah());

        if (Level2GameManager.Instance != null)
        {
            Level2GameManager.Instance.LaporHotspotJebakanDiklik(this);
        }
        else
        {
            string pesan = string.IsNullOrWhiteSpace(pesanFeedback)
                ? "-10\nRuangan ini masih dipakai belajar!"
                : ("-10\n" + pesanFeedback);
            FloatingFeedbackText.SpawnDariHotspot(HotspotRect, pesan, false);
        }
    }

    private IEnumerator JalankanCooldownJebakan()
    {
        sedangCooldown = true;
        yield return new WaitForSeconds(Mathf.Max(0.1f, durasiCooldownJebakan));
        sedangCooldown = false;
        coroutineCooldown = null;
    }

    private IEnumerator AnimasiKedipMerah()
    {
        if (objekKedipMerah == null || gambarKedipMerah == null)
        {
            yield break;
        }

        objekKedipMerah.SetActive(true);
        float durasi = Mathf.Max(0.1f, durasiKedipMerah);
        float waktu = 0f;
        float alphaMaks = Mathf.Clamp(warnaKedipJebakan.a, 0.25f, 0.85f);

        while (waktu < durasi)
        {
            waktu += Time.deltaTime;
            float t = Mathf.Clamp01(waktu / durasi);
            // Dua denyut kedip singkat lalu memudar ke 0
            float denyut = Mathf.Sin(t * Mathf.PI * 2f) * 0.35f + (1f - t);
            Color c = warnaKedipJebakan;
            c.a = Mathf.Clamp01(denyut) * alphaMaks;
            gambarKedipMerah.color = c;
            yield return null;
        }

        objekKedipMerah.SetActive(false);
        coroutineKedip = null;
    }

    private IEnumerator AnimasiPopIkonCentang(Transform target)
    {
        if (target == null)
        {
            yield break;
        }

        float durasi = 0.22f;
        float waktu = 0f;
        target.localScale = Vector3.zero;

        while (waktu < durasi && target != null)
        {
            waktu += Time.deltaTime;
            float t = Mathf.Clamp01(waktu / durasi);
            float skala = t < 0.65f
                ? Mathf.Lerp(0f, 1.18f, t / 0.65f)
                : Mathf.Lerp(1.18f, 1f, (t - 0.65f) / 0.35f);
            target.localScale = new Vector3(skala, skala, 1f);
            yield return null;
        }

        if (target != null)
        {
            target.localScale = Vector3.one;
        }
    }

    /// <summary>
    /// Membuat sprite lencana lingkaran hijau dengan tanda centang putih tajam secara prosedural
    /// sehingga tidak memerlukan file gambar eksternal dan bebas masalah missing glyph font.
    /// </summary>
    private Sprite AmbilAtauBuatSpriteCentang()
    {
        if (cacheSpriteCentangBulat != null)
        {
            return cacheSpriteCentangBulat;
        }

        const int ukuran = 96;
        Texture2D tex = new Texture2D(ukuran, ukuran, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        Vector2 pusat = new Vector2((ukuran - 1) * 0.5f, (ukuran - 1) * 0.5f);
        float radiusLuar = ukuran * 0.46f;
        float radiusPutihPinggir = ukuran * 0.40f;

        // Tiga titik pembentuk garis centang (✓)
        Vector2 pKiri = new Vector2(ukuran * 0.28f, ukuran * 0.50f);
        Vector2 pBawah = new Vector2(ukuran * 0.43f, ukuran * 0.34f);
        Vector2 pKananAtas = new Vector2(ukuran * 0.73f, ukuran * 0.67f);
        float tebalCentang = ukuran * 0.062f;

        Color warnaHijau = warnaIkonCentang;
        Color[] pixels = new Color[ukuran * ukuran];

        for (int y = 0; y < ukuran; y++)
        {
            for (int x = 0; x < ukuran; x++)
            {
                Vector2 p = new Vector2(x, y);
                float distPusat = Vector2.Distance(p, pusat);

                if (distPusat > radiusLuar + 1.2f)
                {
                    pixels[y * ukuran + x] = Color.clear;
                    continue;
                }

                float alphaTepi = Mathf.Clamp01(radiusLuar + 0.8f - distPusat);

                // Ring putih tipis di tepi lingkaran hijau
                bool diRingTepi = distPusat >= radiusPutihPinggir;
                Color warnaDasar = diRingTepi
                    ? Color.Lerp(warnaHijau, Color.white, Mathf.Clamp01((distPusat - radiusPutihPinggir) / 2.2f))
                    : warnaHijau;

                // Jarak ke dua segmen garis centang
                float d1 = JarakTitikKeSegmen(p, pKiri, pBawah);
                float d2 = JarakTitikKeSegmen(p, pBawah, pKananAtas);
                float dCentang = Mathf.Min(d1, d2);

                if (dCentang <= tebalCentang + 1.0f)
                {
                    float campurPutih = Mathf.Clamp01(tebalCentang + 0.8f - dCentang);
                    warnaDasar = Color.Lerp(warnaDasar, Color.white, campurPutih);
                }

                warnaDasar.a *= alphaTepi;
                pixels[y * ukuran + x] = warnaDasar;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        cacheSpriteCentangBulat = Sprite.Create(
            tex,
            new Rect(0, 0, ukuran, ukuran),
            new Vector2(0.5f, 0.5f),
            100f
        );
        cacheSpriteCentangBulat.name = "ProceduralCheckmarkBadge";
        return cacheSpriteCentangBulat;
    }

    private static float JarakTitikKeSegmen(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float panjangKuadrat = ab.sqrMagnitude;
        if (panjangKuadrat < 0.0001f)
        {
            return Vector2.Distance(p, a);
        }

        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / panjangKuadrat);
        Vector2 proyeksi = a + t * ab;
        return Vector2.Distance(p, proyeksi);
    }
}
