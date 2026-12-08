using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SaklarLampuKelasController : MonoBehaviour
{
    [Header("1. Referensi Lampu & Saklar di Hierarchy")]
    [Tooltip("Induk grup lampu (otomatis mencari objek 'Lampumati')")]
    public Transform indukLampuMati;

    [Tooltip("Daftar objek lampu plafon (gelap, gelap (1), gelap (2))")]
    public List<GameObject> daftarLampu = new List<GameObject>();

    [Tooltip("Objek saklar untuk menyalakan lampu (otomatis mencari 'nyalakan')")]
    public GameObject objekSaklarNyalakan;

    [Tooltip("Objek saklar untuk mematikan lampu (otomatis mencari 'matikan')")]
    public GameObject objekSaklarMatikan;

    [Header("2. Sprite & Pengaturan Efek Lampu Menyala Terang")]
    [Tooltip("Sprite lampu menyala (otomatis memuat 'Assets/Sprites/UI/lampu nyala.png' di Editor)")]
    public Sprite spriteLampuNyala;

    public Color warnaIntiCahaya = new Color(1f, 0.98f, 0.78f, 0.82f);
    public Color warnaSorotCahaya = new Color(1f, 0.95f, 0.58f, 0.55f);
    public Color warnaTerangRuangan = new Color(1f, 0.98f, 0.82f, 0.16f);
    public Vector2 skalaHaloInti = new Vector2(8.8f, 4.4f);
    public Vector2 skalaSorotBawah = new Vector2(11.5f, 11.2f);

    [Header("3. Pengaturan Skor & Status")]
    [Tooltip("Skor yang didapat saat pemain mematikan lampu")]
    public int poinMatikanLampu = 20;

    [Tooltip("Jika aktif, skor dari mematikan saklar ini hanya diberikan satu kali (mencegah farming skor berulang)")]
    public bool skorHanyaSekali = true;

    public bool lampuSedangMenyala = true;

    private readonly List<GameObject> daftarEfekLampu = new List<GameObject>();
    private readonly List<SpriteRenderer> daftarRendererSorot = new List<SpriteRenderer>();
    private readonly List<SpriteRenderer> daftarRendererHalo = new List<SpriteRenderer>();
    private GameObject objekTerangRuangan;
    private SpriteRenderer rendererTerangRuangan;

    private bool saklarBertumpuk = true;
    private bool sudahDapatSkor = false;
    private float waktuKlikTerakhir = -10f;
    private Vector3 skalaAwalMatikan = Vector3.one;
    private Vector3 skalaAwalNyalakan = Vector3.one;

    private static Sprite cacheSpriteHalo;
    private static Sprite cacheSpriteSorot;
    private static Sprite cacheSpriteTabungFallback;
    private static bool eventSceneTerdaftar = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void PasangOtomatisJikaAdaAreaKelas()
    {
        if (!eventSceneTerdaftar)
        {
            SceneManager.sceneLoaded += OnSceneLoadedStatic;
            eventSceneTerdaftar = true;
        }

        CobaPasangDiSceneAktif();
    }

    private static void OnSceneLoadedStatic(Scene scene, LoadSceneMode mode)
    {
        CobaPasangDiSceneAktif();
    }

    private static void CobaPasangDiSceneAktif()
    {
        SaklarLampuKelasController existing = FindFirstObjectByType<SaklarLampuKelasController>(FindObjectsInactive.Include);
        if (existing != null) return;

        GameObject targetHost = CariObjekGlobal("AreaKelas");
        GameObject cekLampu = CariObjekGlobal("Lampumati");
        GameObject cekSaklar = CariObjekGlobal("Saklar");

        if (targetHost == null)
        {
            targetHost = cekLampu != null ? cekLampu : cekSaklar;
        }

        if (targetHost != null && (cekLampu != null || cekSaklar != null))
        {
            targetHost.AddComponent<SaklarLampuKelasController>();
        }
    }

    private static GameObject CariObjekGlobal(string namaTarget)
    {
        if (string.IsNullOrEmpty(namaTarget)) return null;

        GameObject ditemukan = GameObject.Find(namaTarget);
        if (ditemukan != null) return ditemukan;

        Transform[] semua = Resources.FindObjectsOfTypeAll<Transform>();
        foreach (Transform t in semua)
        {
            if (t != null && t.hideFlags == HideFlags.None && t.gameObject.scene.isLoaded)
            {
                if (string.Equals(t.name.Trim(), namaTarget, System.StringComparison.OrdinalIgnoreCase))
                {
                    return t.gameObject;
                }
            }
        }

        return null;
    }

    private void Reset()
    {
        CariReferensiOtomatis();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (spriteLampuNyala == null)
        {
            spriteLampuNyala = MuatSpriteLampuNyalaEditor();
        }
    }

    private static Sprite MuatSpriteLampuNyalaEditor()
    {
        Object[] semua = UnityEditor.AssetDatabase.LoadAllAssetsAtPath("Assets/Sprites/UI/lampu nyala.png");
        Sprite terbaik = null;
        float luasTerbesar = -1f;

        if (semua != null)
        {
            foreach (Object obj in semua)
            {
                if (obj is Sprite sp)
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
            terbaik = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/lampu nyala.png");
        }

        return terbaik;
    }
#endif

    private void Awake()
    {
        CariReferensiOtomatis();
        SiapkanEfekCahayaSemuaLampu();
        SiapkanInteraksiSaklar();
    }

    private void Start()
    {
        // Saat memasuki game, lampu menyala terang dan disambungkan ke saklar
        sudahDapatSkor = false;
        AturStatusLampu(true);
    }

    private void Update()
    {
        if (IsInteraksiTerkunci()) return;

        // Animasi halus denyut cahaya saat lampu menyala terang
        if (lampuSedangMenyala)
        {
            float gelombang = 0.94f + 0.06f * Mathf.Sin(Time.time * 3.2f);

            for (int i = 0; i < daftarRendererSorot.Count; i++)
            {
                if (daftarRendererSorot[i] != null)
                {
                    Color c = warnaSorotCahaya;
                    c.a *= gelombang;
                    daftarRendererSorot[i].color = c;
                }
            }

            for (int i = 0; i < daftarRendererHalo.Count; i++)
            {
                if (daftarRendererHalo[i] != null)
                {
                    Color c = warnaIntiCahaya;
                    c.a *= (0.95f + 0.05f * Mathf.Sin(Time.time * 4.1f));
                    daftarRendererHalo[i].color = c;
                }
            }
        }

        // Deteksi klik / sentuhan langsung ke Collider2D saklar (pengaman tambahan selain OnMouseDown)
        CekKlikPointerKeSaklar();
    }

    private bool IsInteraksiTerkunci()
    {
        if (Time.timeScale <= 0f) return true;
        if (GameManager.instance != null && GameManager.instance.gameSelesai) return true;
        return false;
    }

    private void CariReferensiOtomatis()
    {
#if UNITY_EDITOR
        if (spriteLampuNyala == null)
        {
            spriteLampuNyala = MuatSpriteLampuNyalaEditor();
        }
#endif

        if (indukLampuMati == null)
        {
            GameObject objLampu = CariObjekGlobal("Lampumati");
            if (objLampu == null) objLampu = CariObjekGlobal("Lampu mati");
            if (objLampu != null) indukLampuMati = objLampu.transform;
        }

        if (indukLampuMati != null && (daftarLampu == null || daftarLampu.Count == 0))
        {
            daftarLampu = new List<GameObject>();
            for (int i = 0; i < indukLampuMati.childCount; i++)
            {
                Transform anak = indukLampuMati.GetChild(i);
                if (anak == null || anak.name.StartsWith("EfekCahaya")) continue;

                if (anak.GetComponent<SpriteRenderer>() != null || anak.GetComponent<Image>() != null)
                {
                    daftarLampu.Add(anak.gameObject);
                }
            }
        }

        GameObject objSaklarInduk = CariObjekGlobal("Saklar");
        if (objSaklarInduk != null)
        {
            Transform[] anakSaklar = objSaklarInduk.GetComponentsInChildren<Transform>(true);
            foreach (Transform t in anakSaklar)
            {
                if (t == null || t == objSaklarInduk.transform) continue;
                string namaLower = t.name.Trim().ToLowerInvariant();

                if (objekSaklarNyalakan == null && namaLower.Contains("nyala"))
                {
                    objekSaklarNyalakan = t.gameObject;
                }
                else if (objekSaklarMatikan == null && namaLower.Contains("mati"))
                {
                    objekSaklarMatikan = t.gameObject;
                }
            }
        }

        if (objekSaklarNyalakan == null) objekSaklarNyalakan = CariObjekGlobal("nyalakan");
        if (objekSaklarMatikan == null) objekSaklarMatikan = CariObjekGlobal("matikan");
    }

    private void SiapkanInteraksiSaklar()
    {
        if (objekSaklarMatikan != null)
        {
            skalaAwalMatikan = objekSaklarMatikan.transform.localScale;
            PasangKomponenKlikPadaObjekSaklar(objekSaklarMatikan, false);
        }

        if (objekSaklarNyalakan != null)
        {
            skalaAwalNyalakan = objekSaklarNyalakan.transform.localScale;
            PasangKomponenKlikPadaObjekSaklar(objekSaklarNyalakan, true);
        }

        // Cek apakah saklar 'nyalakan' dan 'matikan' ditumpuk di posisi dinding yang sama
        if (objekSaklarMatikan != null && objekSaklarNyalakan != null)
        {
            float jarak = Vector2.Distance(objekSaklarMatikan.transform.position, objekSaklarNyalakan.transform.position);
            saklarBertumpuk = jarak < 0.4f;
        }
    }

    private void PasangKomponenKlikPadaObjekSaklar(GameObject objSaklar, bool adalahTombolNyalakan)
    {
        if (objSaklar == null) return;

        // 1. Jika objek berupa UI (di dalam Canvas)
        Image uiImage = objSaklar.GetComponent<Image>();
        if (uiImage != null)
        {
            uiImage.raycastTarget = true;
            Button btn = objSaklar.GetComponent<Button>();
            if (btn == null) btn = objSaklar.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.onClick = new Button.ButtonClickedEvent();

            if (adalahTombolNyalakan)
                btn.onClick.AddListener(KlikSaklarNyalakan);
            else
                btn.onClick.AddListener(KlikSaklarMatikan);

            return;
        }

        // 2. Jika objek berupa SpriteRenderer (World Space di AreaKelas)
        SpriteRenderer sr = objSaklar.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            // Pastikan urutan render saklar di atas dinding kelas
            if (sr.sortingOrder < 3)
            {
                sr.sortingOrder = 3;
            }

            Collider2D col = objSaklar.GetComponent<Collider2D>();
            if (col == null)
            {
                BoxCollider2D box = objSaklar.AddComponent<BoxCollider2D>();
                if (sr.sprite != null)
                {
                    // Perbesar sedikit area klik (1.35x) supaya saklar di dinding mudah diklik pemain
                    box.size = sr.sprite.bounds.size * 1.35f;
                    box.offset = sr.sprite.bounds.center;
                }
            }

            SaklarKlikReceiver receiver = objSaklar.GetComponent<SaklarKlikReceiver>();
            if (receiver == null)
            {
                receiver = objSaklar.AddComponent<SaklarKlikReceiver>();
            }
            receiver.Inisialisasi(this, adalahTombolNyalakan);
        }
    }

    private void CekKlikPointerKeSaklar()
    {
        bool adaKlik = false;
        Vector3 posisiLayar = Vector3.zero;

        if (Input.touchCount > 0)
        {
            Touch sentuhan = Input.GetTouch(0);
            if (sentuhan.phase == TouchPhase.Began)
            {
                adaKlik = true;
                posisiLayar = sentuhan.position;
            }
        }
        else if (Input.GetMouseButtonDown(0))
        {
            adaKlik = true;
            posisiLayar = Input.mousePosition;
        }

        if (!adaKlik) return;

        // Abaikan jika pemain sedang mengklik tombol UI seperti tombol Pause
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null)
        {
            Button btnUI = EventSystem.current.currentSelectedGameObject.GetComponent<Button>();
            if (btnUI != null &&
                btnUI.gameObject != objekSaklarMatikan &&
                btnUI.gameObject != objekSaklarNyalakan)
            {
                return;
            }
        }

        Camera cam = Camera.main;
        if (cam == null) return;

        posisiLayar.z = Mathf.Abs(cam.transform.position.z);
        Vector3 titikDunia = cam.ScreenToWorldPoint(posisiLayar);
        Collider2D[] kena = Physics2D.OverlapPointAll(new Vector2(titikDunia.x, titikDunia.y));

        if (kena == null || kena.Length == 0) return;

        foreach (Collider2D c in kena)
        {
            if (c == null || !c.gameObject.activeInHierarchy) continue;

            if (objekSaklarMatikan != null && c.gameObject == objekSaklarMatikan)
            {
                KlikSaklarMatikan();
                return;
            }

            if (objekSaklarNyalakan != null && c.gameObject == objekSaklarNyalakan)
            {
                KlikSaklarNyalakan();
                return;
            }
        }
    }

    public void KlikSaklarMatikan()
    {
        if (IsInteraksiTerkunci()) return;
        if (Time.unscaledTime - waktuKlikTerakhir < 0.15f) return;
        waktuKlikTerakhir = Time.unscaledTime;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PutarSuaraKlik();
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.MulaiSentuhSampah();
            GameManager.instance.SelesaiSentuhSampah();
        }

        if (lampuSedangMenyala)
        {
            AturStatusLampu(false);

            if (GameManager.instance != null)
            {
                if (!skorHanyaSekali || !sudahDapatSkor)
                {
                    sudahDapatSkor = true;
                    GameManager.instance.TambahSkor(poinMatikanLampu);
                }

                GameManager.instance.TampilkanEkspresiHore();
            }
        }

        GameObject targetVisual = (objekSaklarNyalakan != null && objekSaklarNyalakan.activeInHierarchy)
            ? objekSaklarNyalakan
            : objekSaklarMatikan;

        if (targetVisual != null && targetVisual.activeInHierarchy)
        {
            Vector3 skalaDasar = targetVisual == objekSaklarNyalakan ? skalaAwalNyalakan : skalaAwalMatikan;
            StartCoroutine(AnimasiTekanSaklar(targetVisual.transform, skalaDasar));
        }
    }

    public void KlikSaklarNyalakan()
    {
        if (IsInteraksiTerkunci()) return;
        if (Time.unscaledTime - waktuKlikTerakhir < 0.15f) return;
        waktuKlikTerakhir = Time.unscaledTime;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PutarSuaraKlik();
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.MulaiSentuhSampah();
            GameManager.instance.SelesaiSentuhSampah();
        }

        // Menyalakan lampu di siang hari = boros listrik -> nyawa berkurang & lampu menyala terang kembali
        AturStatusLampu(true);

        if (GameManager.instance != null)
        {
            GameManager.instance.KurangNyawa();
            GameManager.instance.TampilkanEkspresiNangis();
        }

        GameObject targetVisual = (objekSaklarMatikan != null && objekSaklarMatikan.activeInHierarchy)
            ? objekSaklarMatikan
            : objekSaklarNyalakan;

        if (targetVisual != null && targetVisual.activeInHierarchy)
        {
            Vector3 skalaDasar = targetVisual == objekSaklarMatikan ? skalaAwalMatikan : skalaAwalNyalakan;
            StartCoroutine(AnimasiTekanSaklar(targetVisual.transform, skalaDasar));
        }
    }

    public void AturStatusLampu(bool menyala)
    {
        lampuSedangMenyala = menyala;

        for (int i = 0; i < daftarEfekLampu.Count; i++)
        {
            if (daftarEfekLampu[i] != null)
            {
                daftarEfekLampu[i].SetActive(menyala);
            }
        }

        if (objekTerangRuangan != null)
        {
            objekTerangRuangan.SetActive(menyala);
        }

        // Atur visibilitas saklar jika 'nyalakan' dan 'matikan' ditumpuk pada satu tempat di dinding:
        // - Saat lampu sedang menyala: tampilkan saklar 'matikan' agar bisa diklik untuk mematikan lampu
        // - Saat lampu sudah mati: tampilkan saklar 'nyalakan' (jika diklik pemain, nyawa berkurang)
        if (saklarBertumpuk && objekSaklarMatikan != null && objekSaklarNyalakan != null)
        {
            objekSaklarMatikan.SetActive(menyala);
            objekSaklarNyalakan.SetActive(!menyala);
        }
    }

    private IEnumerator AnimasiTekanSaklar(Transform target, Vector3 skalaDasar)
    {
        if (target == null) yield break;

        float durasi = 0.12f;
        float t = 0f;
        while (t < durasi)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Sin(Mathf.Clamp01(t / durasi) * Mathf.PI);
            float faktor = 1f - 0.12f * p;
            target.localScale = new Vector3(skalaDasar.x * faktor, skalaDasar.y * faktor, skalaDasar.z);
            yield return null;
        }

        if (target != null)
        {
            target.localScale = skalaDasar;
        }
    }

    private void SiapkanEfekCahayaSemuaLampu()
    {
        daftarEfekLampu.Clear();
        daftarRendererSorot.Clear();
        daftarRendererHalo.Clear();

        PastikanSpriteCahayaTersedia();

        Material materialSpriteDefault = null;
        int sortingLayerKelas = 0;
        int orderDasarLampu = 2;

        if (daftarLampu != null)
        {
            foreach (GameObject objLampu in daftarLampu)
            {
                if (objLampu == null) continue;

                SpriteRenderer srLampu = objLampu.GetComponent<SpriteRenderer>();
                if (srLampu != null)
                {
                    if (materialSpriteDefault == null)
                    {
                        materialSpriteDefault = srLampu.sharedMaterial;
                    }
                    sortingLayerKelas = srLampu.sortingLayerID;
                    if (srLampu.sortingOrder < 2)
                    {
                        srLampu.sortingOrder = 2;
                    }
                    orderDasarLampu = Mathf.Max(orderDasarLampu, srLampu.sortingOrder);

                    BuatEfekPadaSatuLampuSprite(objLampu.transform, srLampu);
                }
                else
                {
                    Image imgLampu = objLampu.GetComponent<Image>();
                    if (imgLampu != null)
                    {
                        BuatEfekPadaSatuLampuUI(objLampu.transform, imgLampu);
                    }
                }
            }
        }

        // Buat pencahayaan terang menyeluruh yang lembut di ruangan kelas saat lampu menyala
        BuatOverlayTerangRuangan(materialSpriteDefault, sortingLayerKelas, Mathf.Max(1, orderDasarLampu - 1));
    }

    private void BuatEfekPadaSatuLampuSprite(Transform indukLampu, SpriteRenderer srLampuMati)
    {
        Transform lama = indukLampu.Find("EfekCahayaTerang");
        if (lama != null)
        {
            Destroy(lama.gameObject);
        }

        GameObject rootEfek = new GameObject("EfekCahayaTerang");
        rootEfek.layer = indukLampu.gameObject.layer;
        rootEfek.transform.SetParent(indukLampu, false);
        rootEfek.transform.localPosition = Vector3.zero;
        rootEfek.transform.localRotation = Quaternion.identity;
        rootEfek.transform.localScale = Vector3.one;

        // 1. Visual tabung lampu menyala (menggunakan 'lampu nyala.png' sejajar presisi di atas 'lampu mati.png')
        GameObject objVisualNyala = new GameObject("VisualLampuNyala");
        objVisualNyala.layer = indukLampu.gameObject.layer;
        objVisualNyala.transform.SetParent(rootEfek.transform, false);

        SpriteRenderer srVisualNyala = objVisualNyala.AddComponent<SpriteRenderer>();
        if (srLampuMati.sharedMaterial != null)
        {
            srVisualNyala.sharedMaterial = srLampuMati.sharedMaterial;
        }
        srVisualNyala.sortingLayerID = srLampuMati.sortingLayerID;
        srVisualNyala.sortingOrder = srLampuMati.sortingOrder + 2;

        if (spriteLampuNyala != null)
        {
            srVisualNyala.sprite = spriteLampuNyala;
            srVisualNyala.color = Color.white;
            Vector2 offset = HitungOffsetSpriteSejajar(srLampuMati.sprite, spriteLampuNyala);
            objVisualNyala.transform.localPosition = new Vector3(offset.x, offset.y, -0.02f);
            objVisualNyala.transform.localScale = Vector3.one;
        }
        else
        {
            // Fallback jika di Build sprite belum terhubung di Inspector
            srVisualNyala.sprite = cacheSpriteTabungFallback;
            srVisualNyala.color = new Color(1f, 0.96f, 0.55f, 0.95f);
            objVisualNyala.transform.localPosition = new Vector3(0f, -2.35f, -0.02f);
            objVisualNyala.transform.localScale = new Vector3(5.2f, 1.15f, 1f);
        }

        // 2. Sorot pancaran sinar cahaya terang melebar ke bawah menerangi kelas
        GameObject objSorot = new GameObject("SorotCahayaBawah");
        objSorot.layer = indukLampu.gameObject.layer;
        objSorot.transform.SetParent(rootEfek.transform, false);
        objSorot.transform.localPosition = new Vector3(0f, -2.75f, -0.01f);
        objSorot.transform.localScale = new Vector3(skalaSorotBawah.x, skalaSorotBawah.y, 1f);

        SpriteRenderer srSorot = objSorot.AddComponent<SpriteRenderer>();
        if (srLampuMati.sharedMaterial != null)
        {
            srSorot.sharedMaterial = srLampuMati.sharedMaterial;
        }
        srSorot.sprite = cacheSpriteSorot;
        srSorot.color = warnaSorotCahaya;
        srSorot.sortingLayerID = srLampuMati.sortingLayerID;
        srSorot.sortingOrder = srLampuMati.sortingOrder + 1;

        // 3. Halo cahaya inti putih-kuning terang di sekitar lampu neon
        GameObject objHalo = new GameObject("HaloIntiTerang");
        objHalo.layer = indukLampu.gameObject.layer;
        objHalo.transform.SetParent(rootEfek.transform, false);
        objHalo.transform.localPosition = new Vector3(0f, -2.45f, -0.03f);
        objHalo.transform.localScale = new Vector3(skalaHaloInti.x, skalaHaloInti.y, 1f);

        SpriteRenderer srHalo = objHalo.AddComponent<SpriteRenderer>();
        if (srLampuMati.sharedMaterial != null)
        {
            srHalo.sharedMaterial = srLampuMati.sharedMaterial;
        }
        srHalo.sprite = cacheSpriteHalo;
        srHalo.color = warnaIntiCahaya;
        srHalo.sortingLayerID = srLampuMati.sortingLayerID;
        srHalo.sortingOrder = srLampuMati.sortingOrder + 3;

        daftarEfekLampu.Add(rootEfek);
        daftarRendererSorot.Add(srSorot);
        daftarRendererHalo.Add(srHalo);
    }

    private void BuatEfekPadaSatuLampuUI(Transform indukLampu, Image imgLampuMati)
    {
        Transform lama = indukLampu.Find("EfekCahayaTerang");
        if (lama != null)
        {
            Destroy(lama.gameObject);
        }

        GameObject rootEfek = new GameObject("EfekCahayaTerang", typeof(RectTransform));
        rootEfek.layer = indukLampu.gameObject.layer;
        RectTransform rtRoot = rootEfek.GetComponent<RectTransform>();
        rtRoot.SetParent(indukLampu, false);
        rtRoot.anchorMin = Vector2.zero;
        rtRoot.anchorMax = Vector2.one;
        rtRoot.anchoredPosition = Vector2.zero;
        rtRoot.sizeDelta = Vector2.zero;

        GameObject objSorot = new GameObject("SorotCahayaUI", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        objSorot.layer = indukLampu.gameObject.layer;
        RectTransform rtSorot = objSorot.GetComponent<RectTransform>();
        rtSorot.SetParent(rtRoot, false);
        rtSorot.anchorMin = new Vector2(0.5f, 0f);
        rtSorot.anchorMax = new Vector2(0.5f, 0f);
        rtSorot.pivot = new Vector2(0.5f, 1f);
        rtSorot.anchoredPosition = new Vector2(0f, 12f);
        Rect rectInduk = imgLampuMati.rectTransform.rect;
        float w = rectInduk.width > 10f ? rectInduk.width : 260f;
        float h = rectInduk.height > 10f ? rectInduk.height : 120f;
        rtSorot.sizeDelta = new Vector2(w * 1.65f, h * 3.2f);

        Image imgSorot = objSorot.GetComponent<Image>();
        imgSorot.sprite = cacheSpriteSorot;
        imgSorot.color = warnaSorotCahaya;
        imgSorot.raycastTarget = false;

        if (spriteLampuNyala != null)
        {
            GameObject objNyala = new GameObject("VisualLampuNyalaUI", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            objNyala.layer = indukLampu.gameObject.layer;
            RectTransform rtNyala = objNyala.GetComponent<RectTransform>();
            rtNyala.SetParent(rtRoot, false);
            rtNyala.anchorMin = Vector2.zero;
            rtNyala.anchorMax = Vector2.one;
            rtNyala.anchoredPosition = Vector2.zero;
            rtNyala.sizeDelta = Vector2.zero;

            Image imgNyala = objNyala.GetComponent<Image>();
            imgNyala.sprite = spriteLampuNyala;
            imgNyala.preserveAspect = imgLampuMati.preserveAspect;
            imgNyala.color = Color.white;
            imgNyala.raycastTarget = false;
        }

        daftarEfekLampu.Add(rootEfek);
    }

    private void BuatOverlayTerangRuangan(Material matDefault, int sortingLayerID, int sortingOrder)
    {
        if (objekTerangRuangan != null)
        {
            Destroy(objekTerangRuangan);
        }

        objekTerangRuangan = new GameObject("CahayaTerangRuangan");
        objekTerangRuangan.transform.SetParent(transform, false);
        objekTerangRuangan.transform.position = new Vector3(0f, 0.8f, -0.05f);
        objekTerangRuangan.transform.localScale = new Vector3(9.5f, 9.5f, 1f);

        rendererTerangRuangan = objekTerangRuangan.AddComponent<SpriteRenderer>();
        if (matDefault != null)
        {
            rendererTerangRuangan.sharedMaterial = matDefault;
        }

        rendererTerangRuangan.sprite = cacheSpriteHalo;
        rendererTerangRuangan.color = warnaTerangRuangan;
        rendererTerangRuangan.sortingLayerID = sortingLayerID;
        rendererTerangRuangan.sortingOrder = sortingOrder;
    }

    private static Vector2 HitungOffsetSpriteSejajar(Sprite spriteMati, Sprite spriteNyala)
    {
        if (spriteMati == null || spriteNyala == null) return Vector2.zero;

        float ppu = spriteMati.pixelsPerUnit > 0f ? spriteMati.pixelsPerUnit : 100f;
        Vector2 pivotTexMati = new Vector2(spriteMati.rect.x + spriteMati.pivot.x, spriteMati.rect.y + spriteMati.pivot.y);
        Vector2 pivotTexNyala = new Vector2(spriteNyala.rect.x + spriteNyala.pivot.x, spriteNyala.rect.y + spriteNyala.pivot.y);

        return (pivotTexNyala - pivotTexMati) / ppu;
    }

    private static void PastikanSpriteCahayaTersedia()
    {
        if (cacheSpriteHalo == null)
        {
            const int lebar = 256;
            const int tinggi = 128;
            Texture2D texHalo = new Texture2D(lebar, tinggi, TextureFormat.RGBA32, false);
            texHalo.wrapMode = TextureWrapMode.Clamp;
            texHalo.filterMode = FilterMode.Bilinear;

            Color[] piksel = new Color[lebar * tinggi];
            for (int y = 0; y < tinggi; y++)
            {
                float ny = ((y + 0.5f) / tinggi - 0.5f) * 2f;
                for (int x = 0; x < lebar; x++)
                {
                    float nx = ((x + 0.5f) / lebar - 0.5f) * 2f;
                    // Elips horizontal memanjang mengikuti bentuk lampu neon plafon
                    float dx = Mathf.Max(0f, Mathf.Abs(nx) - 0.38f) / 0.62f;
                    float jarak = Mathf.Sqrt(dx * dx + ny * ny);
                    float a = Mathf.Pow(Mathf.Clamp01(1f - jarak), 2.1f);
                    piksel[y * lebar + x] = new Color(1f, 1f, 1f, a);
                }
            }

            texHalo.SetPixels(piksel);
            texHalo.Apply();
            cacheSpriteHalo = Sprite.Create(texHalo, new Rect(0, 0, lebar, tinggi), new Vector2(0.5f, 0.5f), 100f);
        }

        if (cacheSpriteSorot == null)
        {
            const int ukuran = 256;
            Texture2D texSorot = new Texture2D(ukuran, ukuran, TextureFormat.RGBA32, false);
            texSorot.wrapMode = TextureWrapMode.Clamp;
            texSorot.filterMode = FilterMode.Bilinear;

            Color[] piksel = new Color[ukuran * ukuran];
            for (int y = 0; y < ukuran; y++)
            {
                // v = 1 di bagian atas (tepat di bawah lampu), v = 0 di ujung bawah pancaran sinar
                float v = (y + 0.5f) / ukuran;
                float turunDariAtas = 1f - v;

                // Trapesium cahaya melebar dari lebar 0.52 di atas menjadi 0.96 di bawah
                float setengahLebar = Mathf.Lerp(0.26f, 0.48f, turunDariAtas);
                float pudarVertikal = Mathf.Pow(Mathf.Clamp01(v), 1.35f) * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(turunDariAtas / 0.06f));

                for (int x = 0; x < ukuran; x++)
                {
                    float u = (x + 0.5f) / ukuran - 0.5f;
                    float rasioSamping = Mathf.Abs(u) / Mathf.Max(0.001f, setengahLebar);
                    float pudarHorizontal = Mathf.Pow(Mathf.Clamp01(1f - rasioSamping), 1.65f);

                    // Tambahan garis berkas sinar lembut agar efek lampu terlihat hidup & nyata
                    float berkas = 0.88f + 0.12f * Mathf.Cos((u / Mathf.Max(0.01f, setengahLebar)) * Mathf.PI * 3f);
                    float alpha = pudarVertikal * pudarHorizontal * berkas;

                    piksel[y * ukuran + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(alpha));
                }
            }

            texSorot.SetPixels(piksel);
            texSorot.Apply();
            // Pivot di tengah atas (0.5, 1.0) agar pangkal cahaya menempel tepat di bawah lampu
            cacheSpriteSorot = Sprite.Create(texSorot, new Rect(0, 0, ukuran, ukuran), new Vector2(0.5f, 1f), 100f);
        }

        if (cacheSpriteTabungFallback == null)
        {
            const int w = 256;
            const int h = 64;
            Texture2D texTabung = new Texture2D(w, h, TextureFormat.RGBA32, false);
            texTabung.wrapMode = TextureWrapMode.Clamp;
            texTabung.filterMode = FilterMode.Bilinear;

            Color[] piksel = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                float ny = Mathf.Abs((y + 0.5f) / h - 0.5f) * 2f;
                for (int x = 0; x < w; x++)
                {
                    float nx = Mathf.Abs((x + 0.5f) / w - 0.5f) * 2f;
                    float tepiX = Mathf.SmoothStep(1f, 0.82f, nx);
                    float tepiY = Mathf.SmoothStep(1f, 0.35f, ny);
                    piksel[y * w + x] = new Color(1f, 1f, 1f, tepiX * tepiY);
                }
            }

            texTabung.SetPixels(piksel);
            texTabung.Apply();
            cacheSpriteTabungFallback = Sprite.Create(texTabung, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}

public class SaklarKlikReceiver : MonoBehaviour
{
    private SaklarLampuKelasController controller;
    private bool adalahNyalakan;

    public void Inisialisasi(SaklarLampuKelasController targetController, bool tombolNyalakan)
    {
        controller = targetController;
        adalahNyalakan = tombolNyalakan;
    }

    private void OnMouseDown()
    {
        if (controller == null) return;

        if (adalahNyalakan)
        {
            controller.KlikSaklarNyalakan();
        }
        else
        {
            controller.KlikSaklarMatikan();
        }
    }
}
