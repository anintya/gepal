#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Level2HotspotSetupEditor
{
    private const string MenuPath = "Tools/GEPAL/Generate Level 2 Listrik Hotspots";
    private const string MenuCenterBgPath = "Tools/GEPAL/Rapikan & Tengahkan BG Level 2 Listrik";
    private const string TargetBgKeyword = "bg game level 2 listrik";
    private const string FallbackSpriteKeyword = "32c3db3aadfffa4f";
    private const string FallbackSpriteGuid = "3100215e45b76e2468cebd5869322059";

    private const float RefWidth = 1920f;
    private const float RefHeight = 1080f;

    private struct HotspotTemplate
    {
        public string objectName;
        public string namaPerangkat;
        public bool isPemborosan;
        public string pesanFeedback;
        public Vector2 pos1920x1080;
        public Vector2 size1920x1080;

        public HotspotTemplate(
            string objectName,
            string namaPerangkat,
            bool isPemborosan,
            string pesanFeedback,
            Vector2 pos1920x1080,
            Vector2 size1920x1080
        )
        {
            this.objectName = objectName;
            this.namaPerangkat = namaPerangkat;
            this.isPemborosan = isPemborosan;
            this.pesanFeedback = pesanFeedback;
            this.pos1920x1080 = pos1920x1080;
            this.size1920x1080 = size1920x1080;
        }
    }

    // Koordinat awal disesuaikan dengan tata letak 3 ruangan (Kelas 5A, Kelas 5B, Lab Komputer) pada resolusi 1920x1080
    private static readonly HotspotTemplate[] DaftarTemplateHotspot = new HotspotTemplate[]
    {
        // 1. KELAS 5A (Sedang dipakai guru & siswa belajar -> Jebakan / Decoy)
        new HotspotTemplate(
            "Hotspot_Lampu_5A",
            "Lampu Kelas 5A",
            false,
            "Kelas 5A masih dipakai belajar!",
            new Vector2(-655f, 355f),
            new Vector2(430f, 125f)
        ),
        new HotspotTemplate(
            "Hotspot_Kipas_5A",
            "Kipas Angin Kelas 5A",
            false,
            "Kelas 5A masih dipakai belajar!",
            new Vector2(-590f, 220f),
            new Vector2(220f, 115f)
        ),

        // 2. KELAS 5B (Ruangan kosong -> Target Pemborosan)
        new HotspotTemplate(
            "Hotspot_Lampu_5B",
            "Lampu Kelas 5B",
            true,
            "Lampu Kelas 5B dimatikan!",
            new Vector2(-10f, 350f),
            new Vector2(430f, 125f)
        ),
        new HotspotTemplate(
            "Hotspot_Kipas_5B",
            "Kipas Angin Kelas 5B",
            true,
            "Kipas Kelas 5B dimatikan!",
            new Vector2(-5f, 220f),
            new Vector2(220f, 115f)
        ),
        new HotspotTemplate(
            "Hotspot_Proyektor_5B",
            "Proyektor Kelas 5B",
            true,
            "Proyektor Kelas 5B dimatikan!",
            new Vector2(-5f, -15f),
            new Vector2(215f, 185f)
        ),

        // 3. LAB KOMPUTER (Ruangan kosong -> Target Pemborosan)
        new HotspotTemplate(
            "Hotspot_Lampu_Lab",
            "Lampu Lab Komputer",
            true,
            "Lampu Lab Komputer dimatikan!",
            new Vector2(630f, 350f),
            new Vector2(430f, 125f)
        ),
        new HotspotTemplate(
            "Hotspot_Kipas_Lab",
            "Kipas Angin Lab Komputer",
            true,
            "Kipas Lab Komputer dimatikan!",
            new Vector2(590f, 220f),
            new Vector2(220f, 115f)
        ),
        new HotspotTemplate(
            "Hotspot_Proyektor_Lab",
            "Proyektor Lab Komputer",
            true,
            "Proyektor Lab Komputer dimatikan!",
            new Vector2(450f, -25f),
            new Vector2(185f, 175f)
        ),
        new HotspotTemplate(
            "Hotspot_AC_Lab",
            "AC Lab Komputer",
            true,
            "AC Lab Komputer dimatikan!",
            new Vector2(765f, 25f),
            new Vector2(250f, 130f)
        ),
        new HotspotTemplate(
            "Hotspot_Komputer_Lab",
            "Komputer Lab",
            true,
            "Komputer menyala sia-sia dimatikan!",
            new Vector2(640f, -195f),
            new Vector2(510f, 155f)
        )
    };

    [MenuItem(MenuPath, false, 120)]
    public static void GenerateLevel2ListrikHotspots()
    {
        if (Application.isPlaying)
        {
            EditorUtility.DisplayDialog(
                "Keluar dari Play Mode",
                "Silakan hentikan Play Mode terlebih dahulu sebelum men-generate hotspot.",
                "OK"
            );
            return;
        }

        Scene activeScene = SceneManager.GetActiveScene();
        if (!activeScene.IsValid())
        {
            EditorUtility.DisplayDialog("Scene Tidak Valid", "Buka scene Level2_GameHematListrik terlebih dahulu.", "OK");
            return;
        }

        if (!string.Equals(activeScene.name, "Level2_GameHematListrik", StringComparison.OrdinalIgnoreCase))
        {
            bool lanjut = EditorUtility.DisplayDialog(
                "Konfirmasi Scene",
                "Scene yang sedang aktif adalah '" + activeScene.name + "' (bukan 'Level2_GameHematListrik').\n\nTetap generate 10 hotspot Hemat Listrik di scene ini?",
                "Ya, Generate",
                "Batal"
            );
            if (!lanjut)
            {
                return;
            }
        }

        Undo.IncrementCurrentGroup();
        Undo.SetCurrentGroupName("Generate Level 2 Listrik Hotspots");
        int undoGroup = Undo.GetCurrentGroup();

        PastikanEventSystemAda();

        Image bgImage = CariAtauSiapkanBackgroundUIImage();
        if (bgImage == null)
        {
            EditorUtility.DisplayDialog(
                "Background Tidak Ditemukan",
                "Tidak dapat menemukan atau membuat UI Image untuk 'bg game level 2 listrik'. Pastikan gambar background sudah ada di proyek atau pilih objek UI Image background di Hierarchy.",
                "OK"
            );
            return;
        }

        PastikanCanvasParentSiapInteraksi(bgImage);
        SiapkanLevel2GameManagerOtomatis();

        int dibuatBaru = 0;
        int diperbarui = 0;

        for (int i = 0; i < DaftarTemplateHotspot.Length; i++)
        {
            HotspotTemplate tpl = DaftarTemplateHotspot[i];
            bool baru = BuatAtauPerbaruiHotspotChild(bgImage.rectTransform, tpl);
            if (baru)
            {
                dibuatBaru++;
            }
            else
            {
                diperbarui++;
            }
        }

        EditorSceneManager.MarkSceneDirty(activeScene);
        Selection.activeGameObject = bgImage.gameObject;
        EditorGUIUtility.PingObject(bgImage.gameObject);

        Undo.CollapseUndoOperations(undoGroup);

        Debug.Log(
            "[GEPAL Level 2] Selesai menyiapkan 10 EnergyHotspot sebagai child dari '" + bgImage.gameObject.name +
            "' (" + dibuatBaru + " dibuat baru, " + diperbarui + " diperbarui). " +
            "Kotak hijau = Target Pemborosan (8), Kotak merah = Jebakan Kelas 5A (2)."
        );
    }

    [MenuItem(MenuCenterBgPath, false, 121)]
    public static void RapikanDanTengahkanBgLevel2Listrik()
    {
        if (Application.isPlaying)
        {
            EditorUtility.DisplayDialog(
                "Keluar dari Play Mode",
                "Hentikan Play Mode terlebih dahulu sebelum merapikan posisi background.",
                "OK"
            );
            return;
        }

        Scene activeScene = SceneManager.GetActiveScene();
        if (!activeScene.IsValid())
        {
            return;
        }

        Undo.IncrementCurrentGroup();
        Undo.SetCurrentGroupName("Rapikan & Tengahkan BG Level 2 Listrik");
        int undoGroup = Undo.GetCurrentGroup();

        // 0. Ambil sprite terbaru dari SpriteRenderer "bg game level 2 listrik" di scene jika user baru saja mengganti gambar BG
        Sprite spriteDariSceneSr = null;
        SpriteRenderer[] semuaSrAwal = UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < semuaSrAwal.Length; i++)
        {
            SpriteRenderer sr = semuaSrAwal[i];
            if (sr != null && sr.gameObject.scene.IsValid() && sr.sprite != null &&
                sr.gameObject.name.IndexOf(TargetBgKeyword, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                spriteDariSceneSr = sr.sprite;
                break;
            }
        }

        Sprite spriteBg = spriteDariSceneSr != null ? spriteDariSceneSr : CariSpriteBackgroundListrikDiProyek();

        // 1. Cari UI Image bg game level 2 listrik di dalam Canvas (jangan sentuh hotspot yang sudah diatur user)
        Image bgImage = null;
        Image[] semuaImg = UnityEngine.Object.FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < semuaImg.Length; i++)
        {
            Image img = semuaImg[i];
            if (img == null || !img.gameObject.scene.IsValid()) continue;
            if (img.GetComponentInParent<Canvas>() != null && CocokDenganBackgroundListrik(img.gameObject.name, img.sprite))
            {
                bgImage = img;
                break;
            }
        }

        if (bgImage == null && spriteBg != null)
        {
            bgImage = BuatCanvasBackgroundUIImage(spriteBg);
        }

        if (bgImage != null)
        {
            Undo.RecordObject(bgImage.gameObject, "Aktifkan UI Image Background");
            bgImage.gameObject.SetActive(true);

            RectTransform rt = bgImage.rectTransform;
            Undo.RecordObject(rt, "Tengahkan RectTransform Background");
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            rt.anchoredPosition = Vector2.zero;
            rt.localRotation = Quaternion.identity;
            rt.localScale = Vector3.one;

            Undo.RecordObject(bgImage, "Pastikan Sprite Background Terpasang");
            if (spriteDariSceneSr != null)
            {
                bgImage.sprite = spriteDariSceneSr;
            }
            else if (bgImage.sprite == null && spriteBg != null)
            {
                bgImage.sprite = spriteBg;
            }
            bgImage.color = Color.white;
            bgImage.preserveAspect = false;
            bgImage.raycastTarget = false;

            Canvas parentCanvas = bgImage.GetComponentInParent<Canvas>();
            if (parentCanvas != null)
            {
                Undo.RecordObject(parentCanvas, "Atur Sorting Order Canvas Background");
                parentCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                parentCanvas.sortingOrder = -1;
                EditorUtility.SetDirty(parentCanvas);
            }

            PastikanCanvasParentSiapInteraksi(bgImage);
            EditorUtility.SetDirty(bgImage.gameObject);
            EditorUtility.SetDirty(bgImage);
            EditorUtility.SetDirty(rt);
        }

        // 2. Nonaktifkan SpriteRenderer lama di luar Canvas agar tidak terlihat kecil di pojok kiri bawah Canvas
        SpriteRenderer[] semuaSr = UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < semuaSr.Length; i++)
        {
            SpriteRenderer sr = semuaSr[i];
            if (sr == null || !sr.gameObject.scene.IsValid()) continue;
            if (CocokDenganBackgroundListrik(sr.gameObject.name, sr.sprite))
            {
                Undo.RecordObject(sr.transform, "Tengahkan Transform SpriteRenderer Lama");
                sr.transform.position = Vector3.zero;
                if (sr.gameObject.activeSelf)
                {
                    Undo.RecordObject(sr.gameObject, "Nonaktifkan SpriteRenderer Lama Duplikat");
                    sr.gameObject.SetActive(false);
                }
                EditorUtility.SetDirty(sr.gameObject);
            }
        }

        EditorSceneManager.MarkSceneDirty(activeScene);
        if (bgImage != null)
        {
            Selection.activeGameObject = bgImage.gameObject;
            EditorGUIUtility.PingObject(bgImage.gameObject);
            if (SceneView.lastActiveSceneView != null)
            {
                SceneView.lastActiveSceneView.FrameSelected();
            }
        }

        Undo.CollapseUndoOperations(undoGroup);
        Debug.Log("[GEPAL Level 2] BG 'bg game level 2 listrik' di dalam Canvas_HematListrik sudah dirapikan tepat di tengah & penuh layar.");
    }

    private static Image CariAtauSiapkanBackgroundUIImage()
    {
        Sprite spriteBgProyek = CariSpriteBackgroundListrikDiProyek();

        // 1. Cek objek yang sedang dipilih di Hierarchy terlebih dahulu
        GameObject selected = Selection.activeGameObject;
        if (selected != null && selected.scene.IsValid())
        {
            Image selectedImg = selected.GetComponent<Image>();
            if (selectedImg != null && selectedImg.GetComponentInParent<Canvas>() != null)
            {
                if (selectedImg.sprite == null && spriteBgProyek != null)
                {
                    Undo.RecordObject(selectedImg, "Set Sprite Background Level 2");
                    selectedImg.sprite = spriteBgProyek;
                    EditorUtility.SetDirty(selectedImg);
                }
                return selectedImg;
            }

            // Jika user memilih objek SpriteRenderer "bg game level 2 listrik", konversi/buatkan UI Image di Canvas
            SpriteRenderer selectedSr = selected.GetComponent<SpriteRenderer>();
            if (selectedSr != null && CocokDenganBackgroundListrik(selected.name, selectedSr.sprite))
            {
                Sprite spr = selectedSr.sprite != null ? selectedSr.sprite : spriteBgProyek;
                Image hasilKonversi = BuatCanvasBackgroundUIImage(spr);
                Undo.RecordObject(selected, "Nonaktifkan SpriteRenderer Background Lama");
                selected.SetActive(false);
                return hasilKonversi;
            }
        }

        // 2. Cari otomatis UI Image di scene yang memakai nama atau sprite "bg game level 2 listrik"
        Image[] semuaImage = UnityEngine.Object.FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < semuaImage.Length; i++)
        {
            Image img = semuaImage[i];
            if (img == null || !img.gameObject.scene.IsValid())
            {
                continue;
            }

            if (CocokDenganBackgroundListrik(img.gameObject.name, img.sprite))
            {
                if (!img.gameObject.activeSelf)
                {
                    Undo.RecordObject(img.gameObject, "Aktifkan UI Image Background");
                    img.gameObject.SetActive(true);
                }
                if (img.sprite == null && spriteBgProyek != null)
                {
                    Undo.RecordObject(img, "Pasang Sprite Background");
                    img.sprite = spriteBgProyek;
                    EditorUtility.SetDirty(img);
                }
                return img;
            }
        }

        // 3. Jika di scene adanya masih berupa SpriteRenderer (2D World Object), bungkus ke dalam UI Canvas 1920x1080
        SpriteRenderer[] semuaSr = UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < semuaSr.Length; i++)
        {
            SpriteRenderer sr = semuaSr[i];
            if (sr == null || !sr.gameObject.scene.IsValid())
            {
                continue;
            }

            if (CocokDenganBackgroundListrik(sr.gameObject.name, sr.sprite))
            {
                Sprite spr = sr.sprite != null ? sr.sprite : spriteBgProyek;
                Image hasilKonversi = BuatCanvasBackgroundUIImage(spr);
                if (sr.gameObject.activeSelf)
                {
                    Undo.RecordObject(sr.gameObject, "Nonaktifkan SpriteRenderer Background Lama");
                    sr.gameObject.SetActive(false);
                }
                return hasilKonversi;
            }
        }

        // 4. Jika belum dipasang sama sekali di scene, buat otomatis memakai asset sprite dari proyek
        if (spriteBgProyek != null)
        {
            return BuatCanvasBackgroundUIImage(spriteBgProyek);
        }

        return null;
    }

    private static bool CocokDenganBackgroundListrik(string namaObjek, Sprite sprite)
    {
        if (!string.IsNullOrEmpty(namaObjek) &&
            namaObjek.IndexOf(TargetBgKeyword, StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return true;
        }

        if (sprite != null)
        {
            if (sprite.name.IndexOf(TargetBgKeyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                sprite.name.IndexOf(FallbackSpriteKeyword, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            string path = AssetDatabase.GetAssetPath(sprite);
            if (!string.IsNullOrEmpty(path) &&
                (path.IndexOf(TargetBgKeyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 path.IndexOf(FallbackSpriteKeyword, StringComparison.OrdinalIgnoreCase) >= 0))
            {
                return true;
            }
        }

        return false;
    }

    private static Sprite CariSpriteBackgroundListrikDiProyek()
    {
        // Cari asset sprite dengan nama "bg game level 2 listrik" terlebih dahulu
        string[] guids = AssetDatabase.FindAssets("bg game level 2 listrik t:Sprite");
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            Sprite spr = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (spr != null)
            {
                return spr;
            }
        }

        // Fallback ke GUID / nama file ilustrasi 3 ruangan Level 2 Listrik di folder Background
        string pathByGuid = AssetDatabase.GUIDToAssetPath(FallbackSpriteGuid);
        if (!string.IsNullOrEmpty(pathByGuid))
        {
            Sprite spr = AssetDatabase.LoadAssetAtPath<Sprite>(pathByGuid);
            if (spr != null)
            {
                return spr;
            }
        }

        string[] fallbackKeywords = new string[] { "94a6525e1162f72f", FallbackSpriteKeyword };
        for (int k = 0; k < fallbackKeywords.Length; k++)
        {
            string[] fallbackGuids = AssetDatabase.FindAssets(fallbackKeywords[k] + " t:Sprite");
            for (int i = 0; i < fallbackGuids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(fallbackGuids[i]);
                Sprite spr = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (spr != null)
                {
                    return spr;
                }
            }
        }

        return null;
    }

    private static Image BuatCanvasBackgroundUIImage(Sprite spriteBg)
    {
        // Buat Canvas khusus background dengan sortingOrder = -1 agar HUD, karakter, dan PanelMenang/Kalah tetap di atasnya
        GameObject canvasGo = GameObject.Find("Canvas_HematListrik");
        if (canvasGo == null)
        {
            canvasGo = new GameObject(
                "Canvas_HematListrik",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster)
            );
            canvasGo.layer = LayerMask.NameToLayer("UI") >= 0 ? LayerMask.NameToLayer("UI") : 5;
            Undo.RegisterCreatedObjectUndo(canvasGo, "Buat Canvas_HematListrik");
        }

        Canvas canvas = canvasGo.GetComponent<Canvas>();
        if (canvas == null) canvas = Undo.AddComponent<Canvas>(canvasGo);
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -1;

        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = Undo.AddComponent<CanvasScaler>(canvasGo);
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(RefWidth, RefHeight);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        if (canvasGo.GetComponent<GraphicRaycaster>() == null)
        {
            Undo.AddComponent<GraphicRaycaster>(canvasGo);
        }

        GameObject bgGo = new GameObject(
            "bg game level 2 listrik",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image)
        );
        bgGo.layer = canvasGo.layer;
        Undo.RegisterCreatedObjectUndo(bgGo, "Buat UI Image bg game level 2 listrik");

        RectTransform rt = bgGo.GetComponent<RectTransform>();
        rt.SetParent(canvasGo.transform, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;

        Image img = bgGo.GetComponent<Image>();
        img.sprite = spriteBg;
        img.color = Color.white;
        img.preserveAspect = false;
        img.raycastTarget = false;

        EditorUtility.SetDirty(canvasGo);
        EditorUtility.SetDirty(bgGo);
        return img;
    }

    private static void PastikanCanvasParentSiapInteraksi(Image bgImage)
    {
        if (bgImage == null)
        {
            return;
        }

        Canvas parentCanvas = bgImage.GetComponentInParent<Canvas>();
        if (parentCanvas == null)
        {
            return;
        }

        if (parentCanvas.GetComponent<GraphicRaycaster>() == null)
        {
            Undo.AddComponent<GraphicRaycaster>(parentCanvas.gameObject);
        }

        CanvasScaler scaler = parentCanvas.GetComponent<CanvasScaler>();
        if (scaler != null && scaler.uiScaleMode == CanvasScaler.ScaleMode.ConstantPixelSize)
        {
            Undo.RecordObject(scaler, "Atur CanvasScaler 1920x1080");
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(RefWidth, RefHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            EditorUtility.SetDirty(scaler);
        }
    }

    private static void PastikanEventSystemAda()
    {
        EventSystem es = UnityEngine.Object.FindFirstObjectByType<EventSystem>();
        if (es != null)
        {
            return;
        }

        GameObject esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        Undo.RegisterCreatedObjectUndo(esGo, "Buat EventSystem");
    }

    private static void SiapkanLevel2GameManagerOtomatis()
    {
        Level2GameManager l2gm = UnityEngine.Object.FindFirstObjectByType<Level2GameManager>(FindObjectsInactive.Include);
        GameManager gmLama = UnityEngine.Object.FindFirstObjectByType<GameManager>(FindObjectsInactive.Include);

        if (l2gm == null)
        {
            if (gmLama != null)
            {
                l2gm = Undo.AddComponent<Level2GameManager>(gmLama.gameObject);
            }
            else
            {
                GameObject gmGo = GameObject.Find("GameManager");
                if (gmGo == null)
                {
                    gmGo = new GameObject("Level2GameManager");
                    Undo.RegisterCreatedObjectUndo(gmGo, "Buat Level2GameManager");
                }
                l2gm = Undo.AddComponent<Level2GameManager>(gmGo);
            }
        }

        if (l2gm != null)
        {
            Undo.RecordObject(l2gm, "Salin Referensi UI dari GameManager");
            l2gm.SalinReferensiDariGameManagerSebelumnya();
            l2gm.CariReferensiUIOtomatisJikaKosong();
            EditorUtility.SetDirty(l2gm);
        }
    }

    private static bool BuatAtauPerbaruiHotspotChild(RectTransform parentBg, HotspotTemplate tpl)
    {
        Transform existing = parentBg.Find(tpl.objectName);
        bool dibuatBaru = false;
        GameObject hotspotGo;

        if (existing != null)
        {
            hotspotGo = existing.gameObject;
        }
        else
        {
            hotspotGo = new GameObject(
                tpl.objectName,
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image),
                typeof(Button),
                typeof(EnergyHotspot)
            );
            hotspotGo.layer = parentBg.gameObject.layer;
            Undo.RegisterCreatedObjectUndo(hotspotGo, "Buat " + tpl.objectName);
            hotspotGo.transform.SetParent(parentBg, false);
            dibuatBaru = true;
        }

        RectTransform rt = hotspotGo.GetComponent<RectTransform>();
        if (rt == null) rt = Undo.AddComponent<RectTransform>(hotspotGo);

        Image img = hotspotGo.GetComponent<Image>();
        if (img == null) img = Undo.AddComponent<Image>(hotspotGo);

        Button btn = hotspotGo.GetComponent<Button>();
        if (btn == null) btn = Undo.AddComponent<Button>(hotspotGo);

        EnergyHotspot hs = hotspotGo.GetComponent<EnergyHotspot>();
        if (hs == null) hs = Undo.AddComponent<EnergyHotspot>(hotspotGo);

        if (dibuatBaru)
        {
            // Gunakan titik anchor proporsional terhadap parent background agar posisi tidak bergeser
            // di berbagai rasio layar Android (16:9, 18:9, 20:9), namun tetap memiliki Width & Height di Inspector
            float normX = Mathf.Clamp01(0.5f + (tpl.pos1920x1080.x / RefWidth));
            float normY = Mathf.Clamp01(0.5f + (tpl.pos1920x1080.y / RefHeight));

            rt.anchorMin = new Vector2(normX, normY);
            rt.anchorMax = new Vector2(normX, normY);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = tpl.size1920x1080;
            rt.localRotation = Quaternion.identity;
            rt.localScale = Vector3.one;
        }

        Undo.RecordObject(btn, "Konfigurasi Tombol " + tpl.objectName);
        btn.transition = Selectable.Transition.None;
        btn.targetGraphic = img;
        Navigation nav = btn.navigation;
        nav.mode = Navigation.Mode.None;
        btn.navigation = nav;

        Undo.RecordObject(hs, "Konfigurasi Hotspot " + tpl.objectName);
        hs.namaObjek = tpl.namaPerangkat;
        hs.isPemborosan = tpl.isPemborosan;
        hs.pesanFeedback = tpl.pesanFeedback;
        hs.tampilkanWarnaDebugDiEditor = true;
        hs.TerapkanWarnaDebugEditor();

        EditorUtility.SetDirty(hotspotGo);
        EditorUtility.SetDirty(hs);
        EditorUtility.SetDirty(btn);
        EditorUtility.SetDirty(img);

        return dibuatBaru;
    }
}
#endif
