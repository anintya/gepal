using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class AreaTanamLevel3Helper
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void InisialisasiRuntime()
    {
        SceneManager.sceneLoaded -= SaatSceneDimuat;
        SceneManager.sceneLoaded += SaatSceneDimuat;
        PerbaikiAreaTanamJikaPerlu(SceneManager.GetActiveScene());
    }

    private static void SaatSceneDimuat(Scene scene, LoadSceneMode mode)
    {
        PerbaikiAreaTanamJikaPerlu(scene);
    }

    public static void PerbaikiAreaTanamJikaPerlu(Scene scene)
    {
        if (!scene.IsValid() || !scene.isLoaded || scene.name != "Level3_Game")
        {
            return;
        }

        GameObject areaTanam = CariAreaTanam(scene);
        if (areaTanam == null)
        {
            return;
        }

        Image[] daftarPetakImage = areaTanam.GetComponentsInChildren<Image>(true);
        if (daftarPetakImage == null || daftarPetakImage.Length == 0)
        {
            return;
        }

        // Pastikan AreaTanam berada di dalam Canvas agar komponen UI Image dapat dirender oleh Unity
        Canvas parentCanvas = areaTanam.GetComponentInParent<Canvas>();
        if (parentCanvas == null)
        {
            Canvas canvasBaru = areaTanam.AddComponent<Canvas>();
            canvasBaru.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasBaru.sortingOrder = 0;

            if (areaTanam.GetComponent<CanvasScaler>() == null)
            {
                CanvasScaler scaler = areaTanam.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                scaler.scaleFactor = 1f;
            }

            if (areaTanam.GetComponent<GraphicRaycaster>() == null)
            {
                areaTanam.AddComponent<GraphicRaycaster>();
            }
        }

#if UNITY_EDITOR
        Sprite spritePetakDefault = null;
#endif

        for (int i = 0; i < daftarPetakImage.Length; i++)
        {
            Image img = daftarPetakImage[i];
            if (img == null)
            {
                continue;
            }

            if (!img.enabled)
            {
                img.enabled = true;
            }

            if (img.color.a < 0.05f)
            {
                Color c = img.color;
                c.a = 1f;
                img.color = c;
            }

#if UNITY_EDITOR
            // Hanya perbaiki jika referensi sprite rusak ("Missing (Sprite)")
            if (!ReferenceEquals(img.sprite, null) && img.sprite == null)
            {
                if (spritePetakDefault == null)
                {
                    spritePetakDefault = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(
                        "Assets/Sprites/Asset Level 3/Gemini_Generated_Image_7sde1j7sde1j7sde.png"
                    );
                }

                if (spritePetakDefault != null)
                {
                    img.sprite = spritePetakDefault;
                }
            }
#endif

            img.SetAllDirty();
        }

        Canvas.ForceUpdateCanvases();
    }

    private static GameObject CariAreaTanam(Scene scene)
    {
        GameObject[] roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            Transform hasil = CariRekursif(roots[i].transform, "AreaTanam");
            if (hasil != null)
            {
                return hasil.gameObject;
            }
        }
        return null;
    }

    private static Transform CariRekursif(Transform induk, string namaTarget)
    {
        if (induk == null)
        {
            return null;
        }

        if (string.Equals(induk.name, namaTarget, System.StringComparison.OrdinalIgnoreCase))
        {
            return induk;
        }

        for (int i = 0; i < induk.childCount; i++)
        {
            Transform ditemukan = CariRekursif(induk.GetChild(i), namaTarget);
            if (ditemukan != null)
            {
                return ditemukan;
            }
        }

        return null;
    }

#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
    private static void InisialisasiEditor()
    {
        UnityEditor.EditorApplication.delayCall += JalankanPemeriksaanEditor;
        UnityEditor.EditorApplication.hierarchyChanged -= JalankanPemeriksaanEditor;
        UnityEditor.EditorApplication.hierarchyChanged += JalankanPemeriksaanEditor;
    }

    private static void JalankanPemeriksaanEditor()
    {
        if (UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }

        Scene activeScene = SceneManager.GetActiveScene();
        PerbaikiAreaTanamJikaPerlu(activeScene);
    }
#endif
}
