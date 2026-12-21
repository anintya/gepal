using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FloatingFeedbackText : MonoBehaviour
{
    [Header("Pengaturan Animasi Teks Melayang")]
    [Tooltip("Jarak gerak naik teks dalam piksel UI")]
    public float jarakNaik = 85f;

    [Tooltip("Durasi teks melayang dan memudar sebelum dihapus (detik)")]
    public float durasiAnimasi = 1.0f;

    [Header("Pengaturan Tampilan Teks")]
    public TextMeshProUGUI labelTeks;
    public CanvasGroup canvasGroup;
    public Color warnaBenar = new Color(0.18f, 0.95f, 0.34f, 1f);
    public Color warnaSalah = new Color(1f, 0.25f, 0.25f, 1f);

    private RectTransform rectTransform;
    private static TMP_FontAsset cacheFontFeedback;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }

        if (labelTeks == null)
        {
            labelTeks = GetComponentInChildren<TextMeshProUGUI>(true);
        }
    }

    public void Jalankan(string pesan, bool isBenar)
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }

        if (labelTeks != null)
        {
            labelTeks.text = pesan;
            labelTeks.color = isBenar ? warnaBenar : warnaSalah;
            labelTeks.raycastTarget = false;
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }

        StopAllCoroutines();
        StartCoroutine(AnimasiNaikDanFadeOut());
    }

    private IEnumerator AnimasiNaikDanFadeOut()
    {
        Vector2 posisiAwal = rectTransform != null ? rectTransform.anchoredPosition : Vector2.zero;
        Vector2 posisiAkhir = posisiAwal + new Vector2(0f, jarakNaik);

        float durasi = Mathf.Max(0.15f, durasiAnimasi);
        float waktu = 0f;

        // Efek pop kecil di awal kemunculan
        transform.localScale = Vector3.one * 0.85f;

        while (waktu < durasi)
        {
            waktu += Time.deltaTime;
            float t = Mathf.Clamp01(waktu / durasi);

            // Ease-out gerak naik
            float easeOut = 1f - Mathf.Pow(1f - t, 2.5f);
            if (rectTransform != null)
            {
                rectTransform.anchoredPosition = Vector2.LerpUnclamped(posisiAwal, posisiAkhir, easeOut);
            }

            // Skala normal setelah 20% durasi awal
            float skala = t < 0.2f ? Mathf.Lerp(0.85f, 1.05f, t / 0.2f) : Mathf.Lerp(1.05f, 1f, (t - 0.2f) / 0.8f);
            transform.localScale = new Vector3(skala, skala, 1f);

            // Mulai fade out halus sejak 35% durasi hingga habis
            if (canvasGroup != null)
            {
                float alpha = t < 0.35f ? 1f : Mathf.Lerp(1f, 0f, (t - 0.35f) / 0.65f);
                canvasGroup.alpha = alpha;
            }

            yield return null;
        }

        Destroy(gameObject);
    }

    /// <summary>
    /// Memunculkan teks melayang secara dinamis tepat di posisi hotspot tanpa memerlukan prefab terpisah.
    /// </summary>
    public static FloatingFeedbackText SpawnDariHotspot(
        RectTransform targetHotspot,
        string pesan,
        bool isBenar,
        FloatingFeedbackText prefabOpsional = null
    )
    {
        if (targetHotspot == null)
        {
            return null;
        }

        Canvas indukCanvas = targetHotspot.GetComponentInParent<Canvas>();
        RectTransform parentContainer = indukCanvas != null
            ? indukCanvas.GetComponent<RectTransform>()
            : targetHotspot.parent as RectTransform;

        if (parentContainer == null)
        {
            return null;
        }

        // Konversi posisi tengah hotspot ke koordinat lokal container Canvas
        Camera cam = (indukCanvas != null && indukCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            ? indukCanvas.worldCamera
            : null;

        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(cam, targetHotspot.position);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(parentContainer, screenPoint, cam, out Vector2 posisiLokal);

        // Jaga agar teks melayang tidak terpotong di tepi kiri/kanan/atas layar 1920x1080
        Rect batas = parentContainer.rect;
        if (batas.width > 300f && batas.height > 200f)
        {
            float marginX = 210f;
            float marginAtas = 130f;
            posisiLokal.x = Mathf.Clamp(posisiLokal.x, batas.xMin + marginX, batas.xMax - marginX);
            posisiLokal.y = Mathf.Min(posisiLokal.y, batas.yMax - marginAtas);
        }

        if (prefabOpsional != null)
        {
            FloatingFeedbackText instancePrefab = Instantiate(prefabOpsional, parentContainer);
            RectTransform rtPrefab = instancePrefab.GetComponent<RectTransform>();
            if (rtPrefab != null)
            {
                rtPrefab.anchoredPosition = posisiLokal;
                rtPrefab.SetAsLastSibling();
            }
            instancePrefab.Jalankan(pesan, isBenar);
            return instancePrefab;
        }

        GameObject go = new GameObject(
            isBenar ? "FloatingText_Benar" : "FloatingText_Salah",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(CanvasGroup)
        );
        go.layer = parentContainer.gameObject.layer;

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parentContainer, false);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posisiLokal;
        rt.sizeDelta = new Vector2(540f, 130f);
        rt.SetAsLastSibling();

        // Latar pill gelap tipis agar teks hijau/merah selalu terbaca jelas di atas lampu terang
        GameObject textGo = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI), typeof(Shadow));
        textGo.layer = go.layer;
        RectTransform rtLabel = textGo.GetComponent<RectTransform>();
        rtLabel.SetParent(rt, false);
        rtLabel.anchorMin = Vector2.zero;
        rtLabel.anchorMax = Vector2.one;
        rtLabel.offsetMin = Vector2.zero;
        rtLabel.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = textGo.GetComponent<TextMeshProUGUI>();
        TMP_FontAsset fontTajam = AmbilFontTajam();
        if (fontTajam != null)
        {
            tmp.font = fontTajam;
        }

        tmp.fontSize = 30f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.lineSpacing = 4f;
        tmp.raycastTarget = false;

        Shadow bayangan = textGo.GetComponent<Shadow>();
        bayangan.effectColor = new Color(0f, 0f, 0f, 0.88f);
        bayangan.effectDistance = new Vector2(2.2f, -2.2f);

        FloatingFeedbackText feedback = go.AddComponent<FloatingFeedbackText>();
        feedback.labelTeks = tmp;
        feedback.canvasGroup = go.GetComponent<CanvasGroup>();
        feedback.Jalankan(pesan, isBenar);
        return feedback;
    }

    private static TMP_FontAsset AmbilFontTajam()
    {
        if (cacheFontFeedback != null)
        {
            return cacheFontFeedback;
        }

        Font sumber = Resources.Load<Font>("Fonts/Inter-SemiBold");
        if (sumber != null)
        {
            cacheFontFeedback = TMP_FontAsset.CreateFontAsset(
                sumber,
                56,
                6,
                UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,
                512,
                512,
                AtlasPopulationMode.Dynamic,
                true
            );
        }

        if (cacheFontFeedback == null)
        {
            cacheFontFeedback = TMP_Settings.defaultFontAsset;
        }

        return cacheFontFeedback;
    }
}
