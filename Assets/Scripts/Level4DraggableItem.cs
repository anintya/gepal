using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Level4DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Identitas Item & Manager")]
    [Tooltip("Game 1: Spons, Gunting, Lem, AlatTulis, Kuas_*, Hiasan_* | Game 2: Spons_Sabun, Item_Tutup, Gunting, Lem, Item_Koin, Cat_*, Kuas_*, Kelinci_*/Kucing_*/Monster_*/Robot_*")]
    [SerializeField] private string itemID;
    [SerializeField] private Level4Game1Manager manager;
    [SerializeField] private Level4Game2Manager managerGame2;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Canvas rootCanvas;
    private RectTransform rootCanvasRect;

    // Cache posisi & layout awal di dalam Pop-up Storage
    private Transform originalParent;
    private int originalSiblingIndex;
    private Vector2 originalAnchoredPosition;
    private Vector2 originalAnchorMin;
    private Vector2 originalAnchorMax;
    private Vector2 originalPivot;
    private Vector2 originalSizeDelta;
    private Vector3 originalLocalScale;

    private bool sedangDrag = false;
    private bool sedangMengembalikan = false;
    private bool mulaiDragSponsSaatCuci = false;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        PastikanReferensiManager();

        Canvas parentCanvas = GetComponentInParent<Canvas>();
        if (parentCanvas != null)
        {
            rootCanvas = parentCanvas.rootCanvas;
            rootCanvasRect = rootCanvas.GetComponent<RectTransform>();
        }

        SimpanTransformAwal();
    }

    private void PastikanReferensiManager()
    {
        if (manager == null && managerGame2 == null)
        {
            manager = FindFirstObjectByType<Level4Game1Manager>();
            if (manager == null)
            {
                managerGame2 = FindFirstObjectByType<Level4Game2Manager>();
            }
        }
    }

    private bool AdaManager()
    {
        return manager != null || managerGame2 != null;
    }

    private bool BisaMulaiDragAktif()
    {
        if (manager != null) return manager.BisaMulaiDrag();
        if (managerGame2 != null) return managerGame2.BisaMulaiDrag();
        return false;
    }

    private bool SedangLangkahCuciAktif()
    {
        if (manager != null) return manager.LangkahSaatIni == Level4Game1Manager.LangkahKerajinan.CuciBotol;
        if (managerGame2 != null) return managerGame2.TahapSaatIni == Level4Game2Manager.TahapCelengan.Cuci;
        return false;
    }

    private void TutupSemuaPopupAktif()
    {
        if (manager != null) manager.CloseAllPopups();
        else if (managerGame2 != null) managerGame2.CloseAllPopups();
    }

    private void MulaiDragAktif()
    {
        if (manager != null) manager.MulaiDragItem();
        else if (managerGame2 != null) managerGame2.MulaiDragItem();
    }

    private void SelesaiDragAktif()
    {
        if (manager != null) manager.SelesaiDragItem();
        else if (managerGame2 != null) managerGame2.SelesaiDragItem();
    }

    private void GosokSponsAktif(Vector2 pos, Camera cam)
    {
        if (manager != null) manager.HandleSpongeScrub(pos, cam);
        else if (managerGame2 != null) managerGame2.HandleSpongeScrub(pos, cam);
    }

    private void HentikanGosokSponsAktif()
    {
        if (manager != null) manager.StopSpongeScrub();
        else if (managerGame2 != null) managerGame2.StopSpongeScrub();
    }

    private bool CekDiAtasWorkspaceAktif(Vector2 pos, Camera cam)
    {
        if (manager != null) return manager.IsOverWorkspace(pos, cam);
        if (managerGame2 != null) return managerGame2.IsOverWorkspace(pos, cam);
        return false;
    }

    private void ProsesDropAktif()
    {
        if (manager != null) manager.HandleItemDropped(itemID);
        else if (managerGame2 != null) managerGame2.HandleItemDropped(itemID, gameObject);
    }

    private void SimpanTransformAwal()
    {
        if (rectTransform == null) return;

        originalParent = transform.parent;
        originalSiblingIndex = transform.GetSiblingIndex();
        originalAnchoredPosition = rectTransform.anchoredPosition;
        originalAnchorMin = rectTransform.anchorMin;
        originalAnchorMax = rectTransform.anchorMax;
        originalPivot = rectTransform.pivot;
        originalSizeDelta = rectTransform.sizeDelta;
        originalLocalScale = rectTransform.localScale;
    }

    private bool IsItemSpons()
    {
        if (string.IsNullOrWhiteSpace(itemID)) return false;

        string id = itemID.Trim();
        return id.Equals("Spons", System.StringComparison.OrdinalIgnoreCase) ||
               id.Equals("Spons_Sabun", System.StringComparison.OrdinalIgnoreCase);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        PastikanReferensiManager();

        if (!AdaManager())
        {
            Debug.LogWarning("[Level4DraggableItem] Level4Game1Manager / Level4Game2Manager tidak ditemukan di scene!");
            return;
        }

        if (!BisaMulaiDragAktif())
            return;

        if (rootCanvas == null)
        {
            Canvas parentCanvas = GetComponentInParent<Canvas>();
            if (parentCanvas != null)
            {
                rootCanvas = parentCanvas.rootCanvas;
                rootCanvasRect = rootCanvas.GetComponent<RectTransform>();
            }
        }

        if (rootCanvas == null || rootCanvasRect == null || rectTransform == null)
            return;

        // Pastikan originalParent dan posisi awal selalu tersimpan sebelum pindah ke root Canvas
        if (originalParent == null && transform.parent != null && transform.parent != rootCanvas.transform)
        {
            SimpanTransformAwal();
        }
        else if (transform.parent == originalParent)
        {
            originalSiblingIndex = transform.GetSiblingIndex();
            originalAnchoredPosition = rectTransform.anchoredPosition;
            originalAnchorMin = rectTransform.anchorMin;
            originalAnchorMax = rectTransform.anchorMax;
            originalPivot = rectTransform.pivot;
            originalSizeDelta = rectTransform.sizeDelta;
            originalLocalScale = rectTransform.localScale;
        }

        Vector2 ukuranAktual = rectTransform.rect.size;
        sedangDrag = true;
        mulaiDragSponsSaatCuci = IsItemSpons() && SedangLangkahCuciAktif();

        // 1. Pindahkan parent sementara ke root Canvas agar tidak ikut nonaktif saat pop-up ditutup
        transform.SetParent(rootCanvas.transform, true);
        transform.SetAsLastSibling();

        // Kunci anchor tengah & ukuran aktual agar item tidak berubah ukuran di root Canvas
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        if (ukuranAktual.x > 0f && ukuranAktual.y > 0f)
        {
            rectTransform.sizeDelta = ukuranAktual;
        }
        rectTransform.localScale = originalLocalScale;

        // 2. Nonaktifkan blocksRaycasts agar area workspace di belakangnya tetap terdeteksi
        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = false;
        }

        // 3. Tutup semua pop-up storage dan informasikan ke manager
        TutupSemuaPopupAktif();
        MulaiDragAktif();

        PosisikanMengikutiPointer(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!sedangDrag)
            return;

        if (!AdaManager() || !BisaMulaiDragAktif())
        {
            if (IsItemSpons())
            {
                HentikanGosokSponsAktif();
            }

            KembalikanKePosisiAwal();
            return;
        }

        PosisikanMengikutiPointer(eventData);

        // Khusus Spons: aktifkan mekanik gosok noda (scrubbing) secara interaktif saat digeser
        if (IsItemSpons())
        {
            GosokSponsAktif(eventData.position, eventData.pressEventCamera);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!sedangDrag)
            return;

        bool adalahSpons = IsItemSpons();
        bool dilepasDiWorkspace = false;

        try
        {
            PastikanReferensiManager();

            Camera camDrop = (rootCanvas != null && rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
                ? null
                : eventData.pressEventCamera;

            if (adalahSpons)
            {
                // Hentikan efek busa & audio gosok begitu jari/mouse dilepas
                if (AdaManager())
                {
                    HentikanGosokSponsAktif();

                    // Jika spons di-drag di luar Step 1 (salah alat), tetap cek apakah dilepas di atas workspace
                    if (!mulaiDragSponsSaatCuci)
                    {
                        dilepasDiWorkspace = CekDiAtasWorkspaceAktif(eventData.position, camDrop);
                    }
                }
            }
            else if (AdaManager())
            {
                dilepasDiWorkspace = CekDiAtasWorkspaceAktif(eventData.position, camDrop);
                Debug.Log($"[Level4DraggableItem] Drop '{itemID}' di posisi {eventData.position} | Di atas workspace: {dilepasDiWorkspace}");
            }
            else
            {
                Debug.LogWarning($"[Level4DraggableItem] Drop '{itemID}' gagal: manager null!");
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[Level4DraggableItem] Error saat mengakhiri drag '{itemID}': {ex}");
        }
        finally
        {
            // SELALU kembalikan item ke parent & posisi awal meskipun drop gagal atau terjadi error
            KembalikanKePosisiAwal();
        }

        try
        {
            if (AdaManager())
            {
                SelesaiDragAktif();

                // Untuk item non-Spons (atau Spons yang sengaja di-drop pada langkah salah), proses drop normal
                if (dilepasDiWorkspace && (!adalahSpons || !mulaiDragSponsSaatCuci))
                {
                    ProsesDropAktif();
                }
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[Level4DraggableItem] Error saat memproses HandleItemDropped('{itemID}'): {ex}");
        }
        finally
        {
            mulaiDragSponsSaatCuci = false;
        }
    }

    private void OnDisable()
    {
        if (sedangDrag && !sedangMengembalikan)
        {
            if (IsItemSpons())
            {
                HentikanGosokSponsAktif();
            }

            KembalikanKePosisiAwal();
            SelesaiDragAktif();
            mulaiDragSponsSaatCuci = false;
        }
    }

    private void PosisikanMengikutiPointer(PointerEventData eventData)
    {
        if (rootCanvasRect == null || rectTransform == null)
            return;

        Camera uiCamera = null;
        if (rootCanvas != null && rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            uiCamera = eventData.pressEventCamera != null ? eventData.pressEventCamera : rootCanvas.worldCamera;
        }

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rootCanvasRect, eventData.position, uiCamera, out Vector2 posisiLokal))
        {
            rectTransform.localPosition = posisiLokal;
        }
        else if (rootCanvas != null && rootCanvas.scaleFactor > 0f)
        {
            rectTransform.anchoredPosition += eventData.delta / rootCanvas.scaleFactor;
        }
    }

    private void KembalikanKePosisiAwal()
    {
        sedangDrag = false;
        sedangMengembalikan = true;

        if (originalParent != null)
        {
            transform.SetParent(originalParent, false);
            transform.SetSiblingIndex(originalSiblingIndex);
        }

        if (rectTransform != null)
        {
            rectTransform.anchorMin = originalAnchorMin;
            rectTransform.anchorMax = originalAnchorMax;
            rectTransform.pivot = originalPivot;
            rectTransform.sizeDelta = originalSizeDelta;
            rectTransform.anchoredPosition = originalAnchoredPosition;
            rectTransform.localScale = originalLocalScale;
        }

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = true;
        }

        if (originalParent is RectTransform parentRect)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(parentRect);
        }

        sedangMengembalikan = false;
    }
}
