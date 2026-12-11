using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum JenisAlatTanam
{
    TidakDiketahui = 0,
    Benih = 1,
    Pupuk = 2,
    Air = 3,
    Gunting = 4
}

public enum TahapSiklusTanaman
{
    Kosong = 0,
    Tunas = 1,
    TanamanMuda = 2,
    GulmaKering = 3,
    DewasaSiapPanen = 4
}

public class MenanamLevel3Controller : MonoBehaviour
{
    public static MenanamLevel3Controller instance;

    [Header("1. Referensi Induk UI Level 3")]
    [Tooltip("Objek induk Areatanam yang berisi petak-petak tanaman")]
    public Transform indukAreaTanam;

    [Tooltip("Objek induk Panelalat yang berisi alat Benih, Gembor, Pupuk, dan Gunting")]
    public Transform indukPanelAlat;

    [Header("2. Ikon Kebutuhan untuk Bubble")]
    public Sprite spriteIkonBenih;
    public Sprite spriteIkonPupuk;
    public Sprite spriteIkonAir;
    public Sprite spriteIkonGunting;

    [Header("3. Pengaturan Skor Siklus Tanaman")]
    public int skorTahapTunas = 10;
    public int skorTahapMuda = 15;
    public int skorTahapGulmaKering = 20;
    public int skorTahapDewasa = 25;
    public int penaltiSalahAlat = 10;

    [Header("4. Status Permainan (Read-Only)")]
    public List<PetakTanamanLevel3> daftarPetakAktif = new List<PetakTanamanLevel3>();
    public List<AlatTanamDraggable> daftarAlat = new List<AlatTanamDraggable>();
    public int jumlahTanamanDewasa = 0;

    private static bool eventSceneTerdaftar = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void PasangOtomatisJikaLevel3()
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
        Scene sceneAktif = SceneManager.GetActiveScene();
        if (!sceneAktif.IsValid() || !sceneAktif.isLoaded)
        {
            return;
        }

        MenanamLevel3Controller existing = FindFirstObjectByType<MenanamLevel3Controller>(FindObjectsInactive.Include);
        if (existing != null)
        {
            return;
        }

        Transform areaTanam = CariTransformDiScene(sceneAktif, "Areatanam", "AreaTanam", "Area Tanam");
        Transform panelAlat = CariTransformDiScene(sceneAktif, "Panelalat", "PanelAlat", "Panel Alat", "PapanAlat", "Papan alat");
        Transform menanamRoot = CariTransformDiScene(sceneAktif, "Menanam");

        if (areaTanam == null && panelAlat == null && sceneAktif.name != "Level3_Game")
        {
            return;
        }

        GameObject host = null;
        if (menanamRoot != null)
        {
            host = menanamRoot.gameObject;
        }
        else if (areaTanam != null)
        {
            host = areaTanam.gameObject;
        }
        else if (panelAlat != null)
        {
            host = panelAlat.gameObject;
        }

        if (host != null)
        {
            host.AddComponent<MenanamLevel3Controller>();
        }
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(this);
            return;
        }
    }

    private void Start()
    {
        InisialisasiLevel3();
    }

    public void InisialisasiLevel3()
    {
        Scene sceneAktif = gameObject.scene;

        PastikanEventSystemDanRaycaster(sceneAktif);
        AmankanRaycastKarakterDekoratif(sceneAktif);

        if (indukAreaTanam == null)
        {
            indukAreaTanam = CariTransformDiScene(sceneAktif, "Areatanam", "AreaTanam", "Area Tanam");
        }

        if (indukPanelAlat == null)
        {
            indukPanelAlat = CariTransformDiScene(sceneAktif, "Panelalat", "PanelAlat", "Panel Alat", "PapanAlat", "Papan alat");
        }

        SiapkanAlatDraggable(sceneAktif);
        MuatSpriteIkonFallbackEditor();
        SiapkanSemuaPetakTanaman();
    }

    private void PastikanEventSystemDanRaycaster(Scene scene)
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject esObj = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            SceneManager.MoveGameObjectToScene(esObj, scene);
        }

        Canvas[] semuaCanvas = FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < semuaCanvas.Length; i++)
        {
            Canvas c = semuaCanvas[i];
            if (c == null || !c.gameObject.scene.isLoaded)
            {
                continue;
            }

            if (c.GetComponent<GraphicRaycaster>() == null)
            {
                c.gameObject.AddComponent<GraphicRaycaster>();
            }
        }
    }

    private void AmankanRaycastKarakterDekoratif(Scene scene)
    {
        // Pastikan gambar karakter Player di pojok kiri bawah tidak menghalangi klik/drag pada tombol Bibit di Panelalat
        GameObject[] roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            Image[] semuaImg = roots[i].GetComponentsInChildren<Image>(true);
            for (int j = 0; j < semuaImg.Length; j++)
            {
                Image img = semuaImg[j];
                if (img != null && string.Equals(img.gameObject.name.Trim(), "Player", System.StringComparison.OrdinalIgnoreCase))
                {
                    if (img.GetComponent<Button>() == null)
                    {
                        img.raycastTarget = false;
                    }
                }
            }
        }
    }

    private void SiapkanAlatDraggable(Scene scene)
    {
        daftarAlat.Clear();
        List<GameObject> kandidatObjekAlat = new List<GameObject>();

        if (indukPanelAlat != null)
        {
            // Jika indukPanelAlat memiliki gambar papan latar (papan alat), matikan raycast pada papan latar agar tidak menutupi 4 ikon alat
            Image imgInduk = indukPanelAlat.GetComponent<Image>();
            if (imgInduk != null && indukPanelAlat.childCount > 0)
            {
                imgInduk.raycastTarget = false;
            }

            for (int i = 0; i < indukPanelAlat.childCount; i++)
            {
                Transform anak = indukPanelAlat.GetChild(i);
                if (anak == null || !anak.gameObject.activeInHierarchy)
                {
                    continue;
                }

                if (ApakahObjekPapanLatarAlat(anak.gameObject))
                {
                    Image imgPapan = anak.GetComponent<Image>();
                    if (imgPapan != null)
                    {
                        imgPapan.raycastTarget = false;
                    }
                    continue;
                }

                GameObject targetVisual = CariObjekVisualAlat(anak);
                if (targetVisual != null && !kandidatObjekAlat.Contains(targetVisual))
                {
                    kandidatObjekAlat.Add(targetVisual);
                }
            }
        }

        // Jika alat diletakkan sejajar (sibling) di luar Panelalat, pindai seluruh scene di luar Areatanam
        if (kandidatObjekAlat.Count < 4)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                Transform[] semuaTransform = roots[i].GetComponentsInChildren<Transform>(false);
                for (int j = 0; j < semuaTransform.Length; j++)
                {
                    Transform t = semuaTransform[j];
                    if (t == null || !t.gameObject.activeInHierarchy)
                    {
                        continue;
                    }

                    if (indukAreaTanam != null && (t == indukAreaTanam || t.IsChildOf(indukAreaTanam)))
                    {
                        continue;
                    }

                    if (ApakahObjekPapanLatarAlat(t.gameObject))
                    {
                        continue;
                    }

                    JenisAlatTanam deteksi = DeteksiJenisAlatDariObjek(t.gameObject);
                    if (deteksi != JenisAlatTanam.TidakDiketahui && PunyaKomponenVisual(t.gameObject))
                    {
                        if (!kandidatObjekAlat.Contains(t.gameObject))
                        {
                            kandidatObjekAlat.Add(t.gameObject);
                        }
                    }
                }
            }
        }

        // Urutkan kandidat dari kiri ke kanan berdasarkan posisi X di layar (urutan papan alat: BIBIT, GEMBOR, PUPUK, GUNTING)
        kandidatObjekAlat.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));

        HashSet<JenisAlatTanam> jenisTerpakai = new HashSet<JenisAlatTanam>();
        List<AlatTanamDraggable> belumTerdeteksi = new List<AlatTanamDraggable>();

        for (int i = 0; i < kandidatObjekAlat.Count; i++)
        {
            GameObject objAlat = kandidatObjekAlat[i];
            if (objAlat == null)
            {
                continue;
            }

            AlatTanamDraggable comp = objAlat.GetComponent<AlatTanamDraggable>();
            if (comp == null)
            {
                comp = objAlat.AddComponent<AlatTanamDraggable>();
            }

            comp.HubungkanController(this);

            JenisAlatTanam jenis = comp.jenisAlat != JenisAlatTanam.TidakDiketahui
                ? comp.jenisAlat
                : DeteksiJenisAlatDariObjek(objAlat);

            if (jenis != JenisAlatTanam.TidakDiketahui)
            {
                comp.jenisAlat = jenis;
                jenisTerpakai.Add(jenis);
            }
            else
            {
                belumTerdeteksi.Add(comp);
            }

            daftarAlat.Add(comp);
        }

        // Fallback urutan kiri-ke-kanan sesuai desain papan alat.png: 1. Benih (BIBIT), 2. Air (GEMBOR), 3. Pupuk (PUPUK), 4. Gunting (GUNTING)
        JenisAlatTanam[] urutanDefaultPapan = new JenisAlatTanam[]
        {
            JenisAlatTanam.Benih,
            JenisAlatTanam.Air,
            JenisAlatTanam.Pupuk,
            JenisAlatTanam.Gunting
        };

        int idxFallback = 0;
        for (int i = 0; i < belumTerdeteksi.Count; i++)
        {
            while (idxFallback < urutanDefaultPapan.Length && jenisTerpakai.Contains(urutanDefaultPapan[idxFallback]))
            {
                idxFallback++;
            }

            if (idxFallback < urutanDefaultPapan.Length)
            {
                belumTerdeteksi[i].jenisAlat = urutanDefaultPapan[idxFallback];
                jenisTerpakai.Add(urutanDefaultPapan[idxFallback]);
                idxFallback++;
            }
        }

        // Simpan sprite dari masing-masing alat di Panelalat untuk ditampilkan pada Bubble kebutuhan
        for (int i = 0; i < daftarAlat.Count; i++)
        {
            AlatTanamDraggable alat = daftarAlat[i];
            if (alat == null)
            {
                continue;
            }

            Sprite sp = AmbilSpriteDariObjek(alat.gameObject);
            if (sp == null)
            {
                continue;
            }

            switch (alat.jenisAlat)
            {
                case JenisAlatTanam.Benih:
                    if (spriteIkonBenih == null) spriteIkonBenih = sp;
                    break;
                case JenisAlatTanam.Pupuk:
                    if (spriteIkonPupuk == null) spriteIkonPupuk = sp;
                    break;
                case JenisAlatTanam.Air:
                    if (spriteIkonAir == null) spriteIkonAir = sp;
                    break;
                case JenisAlatTanam.Gunting:
                    if (spriteIkonGunting == null) spriteIkonGunting = sp;
                    break;
            }
        }
    }

    private void MuatSpriteIkonFallbackEditor()
    {
#if UNITY_EDITOR
        if (spriteIkonBenih == null)
        {
            spriteIkonBenih = MuatSpriteTerbesarDiPath("Assets/Sprites/Asset Level 3/benih.png");
        }
        if (spriteIkonPupuk == null)
        {
            spriteIkonPupuk = MuatSpriteTerbesarDiPath("Assets/Sprites/Asset Level 3/pupuk.png");
        }
        if (spriteIkonAir == null)
        {
            spriteIkonAir = MuatSpriteTerbesarDiPath("Assets/Sprites/Asset Level 3/gembor air.png");
        }
        if (spriteIkonGunting == null)
        {
            spriteIkonGunting = MuatSpriteTerbesarDiPath("Assets/Sprites/Asset Level 3/gunting.png");
        }
#endif
    }

#if UNITY_EDITOR
    private static Sprite MuatSpriteTerbesarDiPath(string assetPath)
    {
        Object[] semua = UnityEditor.AssetDatabase.LoadAllAssetsAtPath(assetPath);
        Sprite terbaik = null;
        float luasTerbesar = -1f;

        if (semua != null)
        {
            for (int i = 0; i < semua.Length; i++)
            {
                if (semua[i] is Sprite sp)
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

    private void SiapkanSemuaPetakTanaman()
    {
        daftarPetakAktif.Clear();
        jumlahTanamanDewasa = 0;

        if (indukAreaTanam == null)
        {
            return;
        }

        List<Transform> kandidatPetak = new List<Transform>();
        List<Transform> bubbleLepas = new List<Transform>();
        bool adaPetakDenganAnakVisual = false;

        for (int i = 0; i < indukAreaTanam.childCount; i++)
        {
            Transform anak = indukAreaTanam.GetChild(i);
            if (anak == null || !anak.gameObject.activeInHierarchy)
            {
                continue;
            }

            string namaLower = anak.name.ToLowerInvariant();
            if (namaLower.Contains("bubble") || namaLower.Contains("balon") || namaLower.Contains("gelembung"))
            {
                bubbleLepas.Add(anak);
                continue;
            }

            if (namaLower.Contains("panelalat") || namaLower.Contains("papanalat"))
            {
                continue;
            }

            if (anak.childCount > 0)
            {
                adaPetakDenganAnakVisual = true;
            }

            kandidatPetak.Add(anak);
        }

        for (int i = 0; i < kandidatPetak.Count; i++)
        {
            Transform petakTransform = kandidatPetak[i];
            if (adaPetakDenganAnakVisual && petakTransform.childCount == 0)
            {
                continue;
            }

            PetakTanamanLevel3 petak = petakTransform.GetComponent<PetakTanamanLevel3>();
            if (petak == null)
            {
                petak = petakTransform.gameObject.AddComponent<PetakTanamanLevel3>();
            }

            // Jika bubble diletakkan sejajar di luar petak, pasangkan bubble terdekat secara horizontal
            if (petak.objekBubble == null && bubbleLepas.Count > 0)
            {
                Transform terdekat = CariBubbleTerdekat(petakTransform, bubbleLepas);
                if (terdekat != null)
                {
                    petak.objekBubble = terdekat.gameObject;
                    bubbleLepas.Remove(terdekat);
                }
            }

            petak.InisialisasiPetak(this);
            daftarPetakAktif.Add(petak);
        }
    }

    private Transform CariBubbleTerdekat(Transform petak, List<Transform> daftarBubble)
    {
        Transform terbaik = null;
        float jarakTerdekat = float.MaxValue;

        for (int i = 0; i < daftarBubble.Count; i++)
        {
            Transform b = daftarBubble[i];
            if (b == null) continue;

            float jarakX = Mathf.Abs(b.position.x - petak.position.x);
            if (jarakX < jarakTerdekat)
            {
                jarakTerdekat = jarakX;
                terbaik = b;
            }
        }

        return terbaik;
    }

    public Sprite AmbilSpriteIkonKebutuhan(JenisAlatTanam jenis)
    {
        switch (jenis)
        {
            case JenisAlatTanam.Benih:
                return spriteIkonBenih;
            case JenisAlatTanam.Pupuk:
                return spriteIkonPupuk;
            case JenisAlatTanam.Air:
                return spriteIkonAir;
            case JenisAlatTanam.Gunting:
                return spriteIkonGunting;
            default:
                return null;
        }
    }

    public void ProsesDropAlatPadaPosisiLayar(JenisAlatTanam jenisAlat, Vector2 posisiLayar, Camera eventCamera)
    {
        if (jenisAlat == JenisAlatTanam.TidakDiketahui)
        {
            return;
        }

        if (Time.timeScale <= 0f)
        {
            return;
        }

        if (GameManager.instance != null && GameManager.instance.gameSelesai)
        {
            return;
        }

        PetakTanamanLevel3 petakTarget = CariPetakPadaPosisiLayar(posisiLayar, eventCamera);
        if (petakTarget == null)
        {
            // Dilepas di ruang kosong di luar petak: alat kembali ke Panelalat tanpa penalti
            return;
        }

        petakTarget.TerimaAlat(jenisAlat);
    }

    public PetakTanamanLevel3 CariPetakPadaPosisiLayar(Vector2 posisiLayar, Camera eventCamera)
    {
        PetakTanamanLevel3 kandidatTerbaik = null;
        float jarakTerkecil = float.MaxValue;

        for (int i = 0; i < daftarPetakAktif.Count; i++)
        {
            PetakTanamanLevel3 petak = daftarPetakAktif[i];
            if (petak == null || !petak.gameObject.activeInHierarchy)
            {
                continue;
            }

            if (petak.ApakahPosisiLayarMengenaiPetak(posisiLayar, eventCamera, out float jarakKePusat))
            {
                // Utamakan petak yang belum dewasa jika dua area petak sedikit bersinggungan
                if (kandidatTerbaik != null)
                {
                    bool baruBelumSelesai = petak.tahapSaatIni != TahapSiklusTanaman.DewasaSiapPanen;
                    bool lamaBelumSelesai = kandidatTerbaik.tahapSaatIni != TahapSiklusTanaman.DewasaSiapPanen;
                    if (baruBelumSelesai && !lamaBelumSelesai)
                    {
                        kandidatTerbaik = petak;
                        jarakTerkecil = jarakKePusat;
                        continue;
                    }
                    if (!baruBelumSelesai && lamaBelumSelesai)
                    {
                        continue;
                    }
                }

                if (jarakKePusat < jarakTerkecil)
                {
                    jarakTerkecil = jarakKePusat;
                    kandidatTerbaik = petak;
                }
            }
        }

        return kandidatTerbaik;
    }

    public void LaporTanamanDewasa()
    {
        int selesai = 0;
        int totalAktif = 0;

        for (int i = 0; i < daftarPetakAktif.Count; i++)
        {
            PetakTanamanLevel3 petak = daftarPetakAktif[i];
            if (petak == null || !petak.gameObject.activeInHierarchy)
            {
                continue;
            }

            totalAktif++;
            if (petak.tahapSaatIni == TahapSiklusTanaman.DewasaSiapPanen)
            {
                selesai++;
            }
        }

        jumlahTanamanDewasa = selesai;

        if (totalAktif > 0 && selesai >= totalAktif)
        {
            if (GameManager.instance != null && !GameManager.instance.gameSelesai)
            {
                GameManager.instance.MenangGame();
            }
        }
    }

    private static bool PunyaKomponenVisual(GameObject obj)
    {
        if (obj == null) return false;
        Image img = obj.GetComponent<Image>();
        if (img != null && img.sprite != null) return true;
        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null) return true;
        return false;
    }

    private static GameObject CariObjekVisualAlat(Transform slotAtauAlat)
    {
        if (slotAtauAlat == null) return null;

        if (PunyaKomponenVisual(slotAtauAlat.gameObject) && !ApakahObjekPapanLatarAlat(slotAtauAlat.gameObject))
        {
            return slotAtauAlat.gameObject;
        }

        for (int i = 0; i < slotAtauAlat.childCount; i++)
        {
            Transform sub = slotAtauAlat.GetChild(i);
            if (sub != null && sub.gameObject.activeInHierarchy && PunyaKomponenVisual(sub.gameObject) && !ApakahObjekPapanLatarAlat(sub.gameObject))
            {
                return sub.gameObject;
            }
        }

        return PunyaKomponenVisual(slotAtauAlat.gameObject) ? slotAtauAlat.gameObject : null;
    }

    private static bool ApakahObjekPapanLatarAlat(GameObject obj)
    {
        if (obj == null) return false;

        string nama = obj.name.ToLowerInvariant().Replace(" ", "").Replace("_", "");
        if (nama == "papanalat" || nama == "bgalat" || nama == "backgroundalat" || nama == "board")
        {
            return true;
        }

        Sprite sp = AmbilSpriteDariObjek(obj);
        if (sp != null)
        {
            string namaTex = sp.texture != null ? sp.texture.name.ToLowerInvariant() : "";
            if (namaTex.Contains("papan alat") || namaTex.Contains("papanalat"))
            {
                return true;
            }

            if (sp.rect.height > 1f && (sp.rect.width / sp.rect.height) > 2.4f)
            {
                return true;
            }
        }

        return false;
    }

    public static Sprite AmbilSpriteDariObjek(GameObject obj)
    {
        if (obj == null) return null;

        Image img = obj.GetComponent<Image>();
        if (img != null && img.sprite != null)
        {
            return img.sprite;
        }

        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            return sr.sprite;
        }

        return null;
    }

    public static JenisAlatTanam DeteksiJenisAlatDariObjek(GameObject obj)
    {
        if (obj == null) return JenisAlatTanam.TidakDiketahui;

        JenisAlatTanam dariNama = DeteksiJenisAlatDariTeks(obj.name);
        if (dariNama != JenisAlatTanam.TidakDiketahui)
        {
            return dariNama;
        }

        if (obj.transform.parent != null)
        {
            JenisAlatTanam dariInduk = DeteksiJenisAlatDariTeks(obj.transform.parent.name);
            if (dariInduk != JenisAlatTanam.TidakDiketahui)
            {
                return dariInduk;
            }
        }

        Sprite sp = AmbilSpriteDariObjek(obj);
        if (sp != null)
        {
            JenisAlatTanam dariSprite = DeteksiJenisAlatDariTeks(sp.name);
            if (dariSprite != JenisAlatTanam.TidakDiketahui)
            {
                return dariSprite;
            }

            if (sp.texture != null)
            {
                JenisAlatTanam dariTexture = DeteksiJenisAlatDariTeks(sp.texture.name);
                if (dariTexture != JenisAlatTanam.TidakDiketahui)
                {
                    return dariTexture;
                }
            }
        }

        return JenisAlatTanam.TidakDiketahui;
    }

    private static JenisAlatTanam DeteksiJenisAlatDariTeks(string teks)
    {
        if (string.IsNullOrEmpty(teks))
        {
            return JenisAlatTanam.TidakDiketahui;
        }

        string s = teks.ToLowerInvariant();
        if (s.Contains("bibit") || s.Contains("benih") || s.Contains("seed"))
        {
            return JenisAlatTanam.Benih;
        }
        if (s.Contains("pupuk") || s.Contains("kompos") || s.Contains("fertilizer"))
        {
            return JenisAlatTanam.Pupuk;
        }
        if (s.Contains("gembor") || s.Contains("siram") || s.Contains("air") || s.Contains("water"))
        {
            return JenisAlatTanam.Air;
        }
        if (s.Contains("gunting") || s.Contains("pangkas") || s.Contains("potong") || s.Contains("prune") || s.Contains("shear"))
        {
            return JenisAlatTanam.Gunting;
        }

        return JenisAlatTanam.TidakDiketahui;
    }

    private static Transform CariTransformDiScene(Scene scene, params string[] kandidatNama)
    {
        if (!scene.IsValid() || !scene.isLoaded || kandidatNama == null)
        {
            return null;
        }

        GameObject[] roots = scene.GetRootGameObjects();
        for (int k = 0; k < kandidatNama.Length; k++)
        {
            string targetNorm = NormalisasiNama(kandidatNama[k]);
            for (int i = 0; i < roots.Length; i++)
            {
                Transform ditemukan = CariTransformRekursif(roots[i].transform, targetNorm);
                if (ditemukan != null)
                {
                    return ditemukan;
                }
            }
        }

        return null;
    }

    private static Transform CariTransformRekursif(Transform induk, string targetNorm)
    {
        if (induk == null) return null;

        if (NormalisasiNama(induk.name) == targetNorm)
        {
            return induk;
        }

        for (int i = 0; i < induk.childCount; i++)
        {
            Transform hasil = CariTransformRekursif(induk.GetChild(i), targetNorm);
            if (hasil != null)
            {
                return hasil;
            }
        }

        return null;
    }

    private static string NormalisasiNama(string nama)
    {
        if (string.IsNullOrEmpty(nama)) return "";
        return nama.Trim().ToLowerInvariant().Replace(" ", "").Replace("_", "");
    }
}

public class PetakTanamanLevel3 : MonoBehaviour
{
    [Header("Visual Tahap Tanaman")]
    public GameObject visualTunas;
    public GameObject visualMuda;
    public GameObject visualGulmaKering;
    public GameObject visualDewasa;

    [Header("Bubble Kebutuhan")]
    public GameObject objekBubble;
    public Image ikonKebutuhanUI;
    public SpriteRenderer ikonKebutuhanSprite;
    [Tooltip("Jarak tambahan di atas pucuk tanaman saat tanaman sudah tumbuh tinggi (Muda & Gulma/Kering)")]
    public float jarakBubbleDiAtasTanaman = 8f;

    [Header("Status Siklus Saat Ini")]
    public TahapSiklusTanaman tahapSaatIni = TahapSiklusTanaman.Kosong;

    private MenanamLevel3Controller controller;
    private RectTransform rectPetak;
    private Collider2D colliderPetak;
    private Vector3 posisiLokalBubbleAwal;
    private Vector3 posisiLokalBubbleTargetSaatIni;
    private bool posisiBubbleTersimpan = false;
    private Coroutine animasiShakeCoroutine;
    private Coroutine animasiPindahBubbleCoroutine;

    public void InisialisasiPetak(MenanamLevel3Controller indukController)
    {
        controller = indukController;
        rectPetak = GetComponent<RectTransform>();
        colliderPetak = GetComponent<Collider2D>();

        DeteksiAnakVisualDanBubbleOtomatis();
        SiapkanIkonDiDalamBubble();

        // Mulai dari Tahap 1: KOSONG (semua visual tanaman nonaktif, bubble menampilkan ikon Benih)
        TerapkanTahap(TahapSiklusTanaman.Kosong, false);
    }

    private void DeteksiAnakVisualDanBubbleOtomatis()
    {
        List<GameObject> anakSisa = new List<GameObject>();

        for (int i = 0; i < transform.childCount; i++)
        {
            Transform anak = transform.GetChild(i);
            if (anak == null) continue;

            string nama = anak.name.ToLowerInvariant();

            if (objekBubble == null && (nama.Contains("bubble") || nama.Contains("balon") || nama.Contains("gelembung") || nama.Contains("kebutuhan")))
            {
                objekBubble = anak.gameObject;
                continue;
            }

            if (visualTunas == null && (nama.Contains("tunas") || nama.Contains("kecambah") || nama.Contains("bibit") || nama.Contains("benih")))
            {
                visualTunas = anak.gameObject;
                continue;
            }

            if (visualMuda == null && (nama.Contains("muda") || nama.Contains("remaja")))
            {
                visualMuda = anak.gameObject;
                continue;
            }

            if (visualGulmaKering == null && (nama.Contains("gulma") || nama.Contains("kering") || nama.Contains("layu") || nama.Contains("hama")))
            {
                visualGulmaKering = anak.gameObject;
                continue;
            }

            if (visualDewasa == null && (nama.Contains("mekar") || nama.Contains("matang") || nama.Contains("dewasa") || nama.Contains("rimbun") || nama.Contains("panen")))
            {
                visualDewasa = anak.gameObject;
                continue;
            }

            anakSisa.Add(anak.gameObject);
        }

        // Fallback berdasarkan urutan Hierarchy jika ada objek tahap dengan nama khusus
        int idx = 0;
        if (visualTunas == null && idx < anakSisa.Count) visualTunas = anakSisa[idx++];
        if (visualMuda == null && idx < anakSisa.Count) visualMuda = anakSisa[idx++];
        if (visualGulmaKering == null && idx < anakSisa.Count) visualGulmaKering = anakSisa[idx++];
        if (visualDewasa == null && idx < anakSisa.Count) visualDewasa = anakSisa[idx++];

        // Pastikan bubble selalu dirender paling depan di atas daun tanaman yang tumbuh tinggi
        if (objekBubble != null && objekBubble.transform.parent == transform)
        {
            objekBubble.transform.SetAsLastSibling();
        }

        if (objekBubble != null && !posisiBubbleTersimpan)
        {
            posisiLokalBubbleAwal = objekBubble.transform.localPosition;
            posisiLokalBubbleTargetSaatIni = posisiLokalBubbleAwal;
            posisiBubbleTersimpan = true;
        }
    }

    private void SiapkanIkonDiDalamBubble()
    {
        if (objekBubble == null)
        {
            return;
        }

        // Cari apakah sudah ada child ikon di dalam bubble
        for (int i = 0; i < objekBubble.transform.childCount; i++)
        {
            Transform sub = objekBubble.transform.GetChild(i);
            if (sub == null) continue;

            if (ikonKebutuhanUI == null)
            {
                ikonKebutuhanUI = sub.GetComponent<Image>();
            }
            if (ikonKebutuhanSprite == null)
            {
                ikonKebutuhanSprite = sub.GetComponent<SpriteRenderer>();
            }
        }

        if (ikonKebutuhanUI != null || ikonKebutuhanSprite != null)
        {
            if (ikonKebutuhanUI != null)
            {
                ikonKebutuhanUI.preserveAspect = true;
                ikonKebutuhanUI.raycastTarget = false;
            }
            return;
        }

        RectTransform bubbleRect = objekBubble.GetComponent<RectTransform>();
        if (bubbleRect != null)
        {
            GameObject ikonObj = new GameObject("IkonKebutuhan", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            ikonObj.layer = objekBubble.layer;

            RectTransform rt = ikonObj.GetComponent<RectTransform>();
            rt.SetParent(bubbleRect, false);
            // Posisikan tepat di tengah lingkaran putih bubble (sedikit di atas ekor lancip bawah bubble)
            rt.anchorMin = new Vector2(0.18f, 0.24f);
            rt.anchorMax = new Vector2(0.82f, 0.86f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            rt.localScale = Vector3.one;

            ikonKebutuhanUI = ikonObj.GetComponent<Image>();
            ikonKebutuhanUI.preserveAspect = true;
            ikonKebutuhanUI.raycastTarget = false;
            ikonKebutuhanUI.color = Color.white;
        }
        else
        {
            SpriteRenderer srBubble = objekBubble.GetComponent<SpriteRenderer>();
            GameObject ikonObj = new GameObject("IkonKebutuhan", typeof(SpriteRenderer));
            ikonObj.transform.SetParent(objekBubble.transform, false);
            ikonObj.transform.localPosition = new Vector3(0f, 0.06f, 0f);
            ikonObj.transform.localScale = new Vector3(0.55f, 0.55f, 1f);

            ikonKebutuhanSprite = ikonObj.GetComponent<SpriteRenderer>();
            if (srBubble != null)
            {
                ikonKebutuhanSprite.sortingLayerID = srBubble.sortingLayerID;
                ikonKebutuhanSprite.sortingOrder = srBubble.sortingOrder + 1;
            }
        }
    }

    public JenisAlatTanam AmbilKebutuhanSaatIni()
    {
        switch (tahapSaatIni)
        {
            case TahapSiklusTanaman.Kosong:
                return JenisAlatTanam.Benih;
            case TahapSiklusTanaman.Tunas:
                return JenisAlatTanam.Pupuk;
            case TahapSiklusTanaman.TanamanMuda:
                return JenisAlatTanam.Air;
            case TahapSiklusTanaman.GulmaKering:
                return JenisAlatTanam.Gunting;
            default:
                return JenisAlatTanam.TidakDiketahui;
        }
    }

    public void TerimaAlat(JenisAlatTanam jenisAlat)
    {
        if (tahapSaatIni == TahapSiklusTanaman.DewasaSiapPanen)
        {
            return;
        }

        JenisAlatTanam kebutuhan = AmbilKebutuhanSaatIni();
        if (jenisAlat == kebutuhan)
        {
            ProsesAlatBenar();
        }
        else
        {
            ProsesAlatSalah();
        }
    }

    private void ProsesAlatBenar()
    {
        int tambahanSkor = 0;
        TahapSiklusTanaman tahapBerikutnya = tahapSaatIni;

        switch (tahapSaatIni)
        {
            case TahapSiklusTanaman.Kosong:
                tahapBerikutnya = TahapSiklusTanaman.Tunas;
                tambahanSkor = controller != null ? controller.skorTahapTunas : 10;
                break;

            case TahapSiklusTanaman.Tunas:
                tahapBerikutnya = TahapSiklusTanaman.TanamanMuda;
                tambahanSkor = controller != null ? controller.skorTahapMuda : 15;
                break;

            case TahapSiklusTanaman.TanamanMuda:
                tahapBerikutnya = TahapSiklusTanaman.GulmaKering;
                tambahanSkor = controller != null ? controller.skorTahapGulmaKering : 20;
                break;

            case TahapSiklusTanaman.GulmaKering:
                tahapBerikutnya = TahapSiklusTanaman.DewasaSiapPanen;
                tambahanSkor = controller != null ? controller.skorTahapDewasa : 25;
                break;
        }

        TerapkanTahap(tahapBerikutnya, true);

        if (GameManager.instance != null)
        {
            GameManager.instance.TambahSkor(tambahanSkor);
            GameManager.instance.TampilkanEkspresiHore();
        }

        if (tahapBerikutnya == TahapSiklusTanaman.DewasaSiapPanen && controller != null)
        {
            controller.LaporTanamanDewasa();
        }
    }

    private void ProsesAlatSalah()
    {
        int penalti = controller != null ? controller.penaltiSalahAlat : 10;

        if (objekBubble != null && objekBubble.activeInHierarchy)
        {
            if (animasiShakeCoroutine != null)
            {
                StopCoroutine(animasiShakeCoroutine);
                if (posisiBubbleTersimpan)
                {
                    objekBubble.transform.localPosition = posisiLokalBubbleTargetSaatIni;
                }
            }
            animasiShakeCoroutine = StartCoroutine(AnimasiGoyangBubble());
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.KurangiSkor(penalti);
            GameManager.instance.TampilkanEkspresiNangis();
            GameManager.instance.KurangNyawa();
        }
    }

    private void TerapkanTahap(TahapSiklusTanaman tahapBaru, bool mainkanAnimasiTumbuh)
    {
        tahapSaatIni = tahapBaru;

        AturAktifVisual(visualTunas, tahapBaru == TahapSiklusTanaman.Tunas);
        AturAktifVisual(visualMuda, tahapBaru == TahapSiklusTanaman.TanamanMuda);
        AturAktifVisual(visualGulmaKering, tahapBaru == TahapSiklusTanaman.GulmaKering);
        AturAktifVisual(visualDewasa, tahapBaru == TahapSiklusTanaman.DewasaSiapPanen);

        // Hitung posisi bubble di atas pucuk tanaman pada skala penuh (1.0) sebelum animasi pop mengubah skala sementara
        PerbaruiTampilanBubble(mainkanAnimasiTumbuh);

        GameObject visualAktif = AmbilVisualTahapSaatIni();
        if (mainkanAnimasiTumbuh && visualAktif != null && gameObject.activeInHierarchy)
        {
            StartCoroutine(AnimasiPopVisual(visualAktif.transform));
        }
    }

    private GameObject AmbilVisualTahapSaatIni()
    {
        switch (tahapSaatIni)
        {
            case TahapSiklusTanaman.Tunas:
                return visualTunas;
            case TahapSiklusTanaman.TanamanMuda:
                return visualMuda;
            case TahapSiklusTanaman.GulmaKering:
                return visualGulmaKering;
            case TahapSiklusTanaman.DewasaSiapPanen:
                return visualDewasa;
            default:
                return null;
        }
    }

    private static void AturAktifVisual(GameObject target, bool aktif)
    {
        if (target == null) return;

        if (aktif)
        {
            Image img = target.GetComponent<Image>();
            if (img != null)
            {
                img.enabled = true;
                if (img.color.a < 0.05f)
                {
                    Color c = img.color;
                    c.a = 1f;
                    img.color = c;
                }
            }

            SpriteRenderer sr = target.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.enabled = true;
                if (sr.color.a < 0.05f)
                {
                    Color c = sr.color;
                    c.a = 1f;
                    sr.color = c;
                }
            }
        }

        target.SetActive(aktif);
    }

    private void PerbaruiTampilanBubble(bool mainkanAnimasi)
    {
        if (objekBubble == null)
        {
            return;
        }

        if (tahapSaatIni == TahapSiklusTanaman.DewasaSiapPanen)
        {
            objekBubble.SetActive(false);
            return;
        }

        objekBubble.SetActive(true);
        if (objekBubble.transform.parent == transform)
        {
            objekBubble.transform.SetAsLastSibling();
        }

        JenisAlatTanam kebutuhan = AmbilKebutuhanSaatIni();
        Sprite ikon = controller != null ? controller.AmbilSpriteIkonKebutuhan(kebutuhan) : null;

        if (ikonKebutuhanUI != null)
        {
            ikonKebutuhanUI.sprite = ikon;
            ikonKebutuhanUI.enabled = ikon != null;
            ikonKebutuhanUI.color = Color.white;
        }

        if (ikonKebutuhanSprite != null)
        {
            ikonKebutuhanSprite.sprite = ikon;
            ikonKebutuhanSprite.enabled = ikon != null;
            ikonKebutuhanSprite.color = Color.white;
        }

        PerbaruiPosisiBubbleSesuaiTahap(mainkanAnimasi);

        if (mainkanAnimasi && objekBubble.activeInHierarchy)
        {
            StartCoroutine(AnimasiPopVisual(objekBubble.transform));
        }
    }

    private void PerbaruiPosisiBubbleSesuaiTahap(bool mainkanAnimasi)
    {
        if (objekBubble == null || !posisiBubbleTersimpan)
        {
            return;
        }

        Vector3 targetLokal = HitungTargetPosisiLokalBubble();
        posisiLokalBubbleTargetSaatIni = targetLokal;

        if (animasiShakeCoroutine != null)
        {
            StopCoroutine(animasiShakeCoroutine);
            animasiShakeCoroutine = null;
        }

        if (animasiPindahBubbleCoroutine != null)
        {
            StopCoroutine(animasiPindahBubbleCoroutine);
            animasiPindahBubbleCoroutine = null;
        }

        if (mainkanAnimasi && objekBubble.activeInHierarchy && Vector3.Distance(objekBubble.transform.localPosition, targetLokal) > 1f)
        {
            animasiPindahBubbleCoroutine = StartCoroutine(AnimasiGeserBubble(targetLokal));
        }
        else
        {
            objekBubble.transform.localPosition = targetLokal;
        }
    }

    private Vector3 HitungTargetPosisiLokalBubble()
    {
        // Mulai tahap Tanaman Muda (serta Gulma/Kering), pindahkan bubble ke atas pucuk tanaman agar tidak menutupi tanaman
        bool tanamanSudahTinggi = tahapSaatIni == TahapSiklusTanaman.TanamanMuda || tahapSaatIni == TahapSiklusTanaman.GulmaKering;
        if (!tanamanSudahTinggi)
        {
            return posisiLokalBubbleAwal;
        }

        GameObject visualAktif = AmbilVisualTahapSaatIni();
        if (visualAktif == null)
        {
            return posisiLokalBubbleAwal;
        }

        Transform indukBubble = objekBubble.transform.parent;
        RectTransform rtBubble = objekBubble.GetComponent<RectTransform>();
        RectTransform rtVisual = visualAktif.GetComponent<RectTransform>();

        if (rtBubble != null && rtVisual != null && indukBubble != null)
        {
            Vector3[] sudutVisual = new Vector3[4];
            rtVisual.GetWorldCorners(sudutVisual);

            // sudutVisual[1] = kiri atas, sudutVisual[2] = kanan atas
            Vector3 pucukDunia = (sudutVisual[1] + sudutVisual[2]) * 0.5f;
            Vector3 pucukLokal = indukBubble.InverseTransformPoint(pucukDunia);

            float setengahTinggiBubble = rtBubble.rect.height * Mathf.Abs(rtBubble.localScale.y) * 0.5f;
            if (setengahTinggiBubble <= 1f)
            {
                setengahTinggiBubble = 75f;
            }

            float targetY = Mathf.Max(posisiLokalBubbleAwal.y, pucukLokal.y + setengahTinggiBubble + jarakBubbleDiAtasTanaman);

            // Jaga agar bubble tetap berada di dalam batas atas layar Canvas
            Canvas rootCanvas = rtBubble.GetComponentInParent<Canvas>();
            if (rootCanvas != null)
            {
                RectTransform rtCanvas = rootCanvas.rootCanvas.GetComponent<RectTransform>();
                if (rtCanvas != null)
                {
                    Vector3[] sudutCanvas = new Vector3[4];
                    rtCanvas.GetWorldCorners(sudutCanvas);
                    Vector3 batasAtasLokal = indukBubble.InverseTransformPoint((sudutCanvas[1] + sudutCanvas[2]) * 0.5f);
                    float maksY = batasAtasLokal.y - setengahTinggiBubble - 16f;
                    if (maksY > posisiLokalBubbleAwal.y)
                    {
                        targetY = Mathf.Min(targetY, maksY);
                    }
                }
            }

            return new Vector3(posisiLokalBubbleAwal.x, targetY, posisiLokalBubbleAwal.z);
        }

        // Fallback apabila menggunakan World-Space SpriteRenderer
        SpriteRenderer srVisual = visualAktif.GetComponent<SpriteRenderer>();
        SpriteRenderer srBubble = objekBubble.GetComponent<SpriteRenderer>();
        if (srVisual != null && srBubble != null)
        {
            float pucukDuniaY = srVisual.bounds.max.y + srBubble.bounds.extents.y + 0.15f;
            Vector3 targetDunia = new Vector3(objekBubble.transform.position.x, pucukDuniaY, objekBubble.transform.position.z);
            if (indukBubble != null)
            {
                Vector3 lokal = indukBubble.InverseTransformPoint(targetDunia);
                return new Vector3(posisiLokalBubbleAwal.x, Mathf.Max(posisiLokalBubbleAwal.y, lokal.y), posisiLokalBubbleAwal.z);
            }
            return targetDunia;
        }

        return posisiLokalBubbleAwal;
    }

    private IEnumerator AnimasiGeserBubble(Vector3 targetLokal)
    {
        if (objekBubble == null) yield break;

        Vector3 mulai = objekBubble.transform.localPosition;
        float durasi = 0.2f;
        float t = 0f;

        while (t < durasi && objekBubble != null)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / durasi);
            float smooth = 1f - Mathf.Pow(1f - p, 3f);
            objekBubble.transform.localPosition = Vector3.Lerp(mulai, targetLokal, smooth);
            yield return null;
        }

        if (objekBubble != null)
        {
            objekBubble.transform.localPosition = targetLokal;
        }

        animasiPindahBubbleCoroutine = null;
    }

    public bool ApakahPosisiLayarMengenaiPetak(Vector2 posisiLayar, Camera eventCamera, out float jarakKePusatLayar)
    {
        jarakKePusatLayar = float.MaxValue;
        Camera camKonversi = AmbilKameraUntukRect(rectPetak, eventCamera);

        if (rectPetak != null)
        {
            Rect screenRectGabungan = HitungScreenRect(rectPetak, camKonversi);

            GameObject visualAktif = AmbilVisualTahapSaatIni();
            if (visualAktif != null)
            {
                RectTransform rtVisual = visualAktif.GetComponent<RectTransform>();
                if (rtVisual != null)
                {
                    screenRectGabungan = GabungkanRect(screenRectGabungan, HitungScreenRect(rtVisual, camKonversi));
                }
            }

            if (objekBubble != null && objekBubble.activeInHierarchy)
            {
                RectTransform rtBubble = objekBubble.GetComponent<RectTransform>();
                if (rtBubble != null)
                {
                    screenRectGabungan = GabungkanRect(screenRectGabungan, HitungScreenRect(rtBubble, camKonversi));
                }
            }

            // Beri sedikit toleransi tepi agar drag-and-drop nyaman di layar sentuh maupun mouse
            Rect rectToleransi = Rect.MinMaxRect(
                screenRectGabungan.xMin - 18f,
                screenRectGabungan.yMin - 18f,
                screenRectGabungan.xMax + 18f,
                screenRectGabungan.yMax + 18f
            );

            if (rectToleransi.Contains(posisiLayar))
            {
                jarakKePusatLayar = Vector2.Distance(posisiLayar, screenRectGabungan.center);
                return true;
            }

            return false;
        }

        // Fallback jika petak berupa World-Space SpriteRenderer / Collider2D
        Camera camWorld = Camera.main;
        if (camWorld != null)
        {
            Vector3 worldPoint = camWorld.ScreenToWorldPoint(new Vector3(posisiLayar.x, posisiLayar.y, Mathf.Abs(camWorld.transform.position.z)));
            worldPoint.z = transform.position.z;

            if (colliderPetak != null && colliderPetak.OverlapPoint(worldPoint))
            {
                Vector2 pusatLayar = camWorld.WorldToScreenPoint(transform.position);
                jarakKePusatLayar = Vector2.Distance(posisiLayar, pusatLayar);
                return true;
            }

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null && sr.bounds.Contains(worldPoint))
            {
                Vector2 pusatLayar = camWorld.WorldToScreenPoint(sr.bounds.center);
                jarakKePusatLayar = Vector2.Distance(posisiLayar, pusatLayar);
                return true;
            }
        }

        return false;
    }

    private static Camera AmbilKameraUntukRect(RectTransform rt, Camera fallbackCam)
    {
        if (rt == null) return fallbackCam;
        Canvas c = rt.GetComponentInParent<Canvas>();
        if (c != null && c.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            return null;
        }
        return c != null && c.worldCamera != null ? c.worldCamera : fallbackCam;
    }

    private static Rect HitungScreenRect(RectTransform rt, Camera cam)
    {
        Vector3[] corners = new Vector3[4];
        rt.GetWorldCorners(corners);

        Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 max = new Vector2(float.MinValue, float.MinValue);

        for (int i = 0; i < 4; i++)
        {
            Vector2 sp = RectTransformUtility.WorldToScreenPoint(cam, corners[i]);
            if (sp.x < min.x) min.x = sp.x;
            if (sp.y < min.y) min.y = sp.y;
            if (sp.x > max.x) max.x = sp.x;
            if (sp.y > max.y) max.y = sp.y;
        }

        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

    private static Rect GabungkanRect(Rect a, Rect b)
    {
        return Rect.MinMaxRect(
            Mathf.Min(a.xMin, b.xMin),
            Mathf.Min(a.yMin, b.yMin),
            Mathf.Max(a.xMax, b.xMax),
            Mathf.Max(a.yMax, b.yMax)
        );
    }

    private IEnumerator AnimasiPopVisual(Transform target)
    {
        if (target == null) yield break;

        Vector3 skalaAsli = target.localScale;
        if (skalaAsli.sqrMagnitude < 0.0001f)
        {
            skalaAsli = Vector3.one;
        }

        float durasiNaik = 0.1f;
        float durasiTurun = 0.08f;
        float t = 0f;

        while (t < durasiNaik && target != null)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / durasiNaik);
            target.localScale = Vector3.Lerp(skalaAsli * 0.82f, skalaAsli * 1.07f, p);
            yield return null;
        }

        t = 0f;
        while (t < durasiTurun && target != null)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / durasiTurun);
            target.localScale = Vector3.Lerp(skalaAsli * 1.07f, skalaAsli, p);
            yield return null;
        }

        if (target != null)
        {
            target.localScale = skalaAsli;
        }
    }

    private IEnumerator AnimasiGoyangBubble()
    {
        if (objekBubble == null) yield break;

        float durasi = 0.28f;
        float waktu = 0f;
        float amplitudo = objekBubble.GetComponent<RectTransform>() != null ? 10f : 0.12f;

        while (waktu < durasi && objekBubble != null)
        {
            waktu += Time.deltaTime;
            float redam = 1f - Mathf.Clamp01(waktu / durasi);
            float offset = Mathf.Sin(waktu * 48f) * amplitudo * redam;
            objekBubble.transform.localPosition = posisiLokalBubbleTargetSaatIni + new Vector3(offset, 0f, 0f);
            yield return null;
        }

        if (objekBubble != null && posisiBubbleTersimpan)
        {
            objekBubble.transform.localPosition = posisiLokalBubbleTargetSaatIni;
        }

        animasiShakeCoroutine = null;
    }
}

public class AlatTanamDraggable : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public JenisAlatTanam jenisAlat = JenisAlatTanam.TidakDiketahui;

    private MenanamLevel3Controller controller;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Canvas dragOverrideCanvas;
    private bool buatCanvasSendiri = false;

    private Vector2 anchoredPosAwal;
    private Vector3 localPosAwal;
    private Vector3 worldPosAwal;
    private Vector3 skalaAwal;
    private bool posisiAwalTersimpan = false;
    private bool sedangDrag = false;
    private int sortingOrderAsliSprite = 0;
    private SpriteRenderer spriteRenderer;

    public void HubungkanController(MenanamLevel3Controller indukController)
    {
        controller = indukController;
        SiapkanKomponenInteraksi();
    }

    private void Awake()
    {
        SiapkanKomponenInteraksi();
    }

    private void Start()
    {
        SimpanPosisiAwal();
    }

    private void SiapkanKomponenInteraksi()
    {
        rectTransform = GetComponent<RectTransform>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        Image img = GetComponent<Image>();
        if (img != null)
        {
            img.raycastTarget = true;
        }

        if (rectTransform != null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }
        else if (spriteRenderer != null)
        {
            sortingOrderAsliSprite = spriteRenderer.sortingOrder;
            if (GetComponent<Collider2D>() == null)
            {
                gameObject.AddComponent<BoxCollider2D>();
            }
        }
    }

    private void SimpanPosisiAwal()
    {
        if (posisiAwalTersimpan) return;

        if (rectTransform != null)
        {
            anchoredPosAwal = rectTransform.anchoredPosition;
        }

        localPosAwal = transform.localPosition;
        worldPosAwal = transform.position;
        skalaAwal = transform.localScale;
        posisiAwalTersimpan = true;
    }

    private void Update()
    {
        if (sedangDrag && ApakahInteraksiTerkunci())
        {
            BatalkanDrag();
        }
    }

    private static bool ApakahInteraksiTerkunci()
    {
        if (Time.timeScale <= 0f)
        {
            return true;
        }

        if (GameManager.instance != null && GameManager.instance.gameSelesai)
        {
            return true;
        }

        return false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (ApakahInteraksiTerkunci()) return;
        SimpanPosisiAwal();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (ApakahInteraksiTerkunci()) return;

        SimpanPosisiAwal();
        sedangDrag = true;

        if (GameManager.instance != null)
        {
            GameManager.instance.MulaiSentuhSampah();
        }

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = false;
        }

        // Angkat sorting order sementara agar ikon alat selalu tampil di depan petak, tanaman, dan bubble saat di-drag
        if (rectTransform != null)
        {
            dragOverrideCanvas = GetComponent<Canvas>();
            if (dragOverrideCanvas == null)
            {
                dragOverrideCanvas = gameObject.AddComponent<Canvas>();
                buatCanvasSendiri = true;
            }
            dragOverrideCanvas.overrideSorting = true;
            dragOverrideCanvas.sortingOrder = 18;
        }

        transform.localScale = skalaAwal * 1.12f;
        PerbaruiPosisiDragUI(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!sedangDrag) return;

        if (ApakahInteraksiTerkunci())
        {
            BatalkanDrag();
            return;
        }

        PerbaruiPosisiDragUI(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!sedangDrag) return;

        Vector2 posisiDrop = eventData.position;
        Camera eventCam = eventData.pressEventCamera != null ? eventData.pressEventCamera : eventData.enterEventCamera;

        AkhiriVisualDrag();

        if (!ApakahInteraksiTerkunci() && controller != null)
        {
            controller.ProsesDropAlatPadaPosisiLayar(jenisAlat, posisiDrop, eventCam);
        }
    }

    private void PerbaruiPosisiDragUI(PointerEventData eventData)
    {
        if (rectTransform == null) return;

        Canvas parentCanvas = rectTransform.parent != null ? rectTransform.parent.GetComponentInParent<Canvas>() : GetComponentInParent<Canvas>();
        Camera cam = null;
        if (parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            cam = parentCanvas.worldCamera != null ? parentCanvas.worldCamera : eventData.pressEventCamera;
        }

        RectTransform ruangInduk = rectTransform.parent as RectTransform;
        if (ruangInduk != null && RectTransformUtility.ScreenPointToWorldPointInRectangle(ruangInduk, eventData.position, cam, out Vector3 worldPoint))
        {
            rectTransform.position = worldPoint;
        }
        else
        {
            rectTransform.position = eventData.position;
        }
    }

    // Dukungan fallback apabila alat dibuat menggunakan World-Space SpriteRenderer + Collider2D
    private void OnMouseDown()
    {
        if (rectTransform != null || ApakahInteraksiTerkunci()) return;

        SimpanPosisiAwal();
        sedangDrag = true;

        if (GameManager.instance != null)
        {
            GameManager.instance.MulaiSentuhSampah();
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = 100;
        }

        transform.localScale = skalaAwal * 1.12f;
    }

    private void OnMouseDrag()
    {
        if (rectTransform != null || !sedangDrag) return;

        if (ApakahInteraksiTerkunci())
        {
            BatalkanDrag();
            return;
        }

        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 mp = Input.mousePosition;
        mp.z = Mathf.Abs(cam.transform.position.z);
        Vector3 wp = cam.ScreenToWorldPoint(mp);
        wp.z = worldPosAwal.z;
        transform.position = wp;
    }

    private void OnMouseUp()
    {
        if (rectTransform != null || !sedangDrag) return;

        Vector2 posisiLayar = Input.mousePosition;
        AkhiriVisualDrag();

        if (!ApakahInteraksiTerkunci() && controller != null)
        {
            controller.ProsesDropAlatPadaPosisiLayar(jenisAlat, posisiLayar, Camera.main);
        }
    }

    private void BatalkanDrag()
    {
        AkhiriVisualDrag();
    }

    private void AkhiriVisualDrag()
    {
        sedangDrag = false;

        if (GameManager.instance != null)
        {
            GameManager.instance.SelesaiSentuhSampah();
        }

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = true;
        }

        if (dragOverrideCanvas != null)
        {
            if (buatCanvasSendiri)
            {
                Destroy(dragOverrideCanvas);
                dragOverrideCanvas = null;
                buatCanvasSendiri = false;
            }
            else
            {
                dragOverrideCanvas.overrideSorting = false;
            }
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = sortingOrderAsliSprite;
        }

        transform.localScale = skalaAwal;

        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = anchoredPosAwal;
            transform.localPosition = localPosAwal;
        }
        else
        {
            transform.position = worldPosAwal;
        }
    }
}
