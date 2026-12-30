using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Mengatur proses loading asynchronous di dalam LoadingScene.
/// Pasangkan pada GameObject manager (misal LoadingManager) di scene LoadingScene.
/// </summary>
public class LoadingSceneController : MonoBehaviour
{
    [Header("1. Referensi UI Loading")]
    [Tooltip("Slider progress bar (tanpa Handle). Pastikan Fill Area hijau berada di belakang Image bingkai kayu transparan.")]
    public Slider loadingBar;

    [Tooltip("Teks persentase loading (format: MEMUAT... X%)")]
    public TextMeshProUGUI loadingText;

    [Header("2. Pengaturan Durasi & Format Teks")]
    [Tooltip("Durasi minimal loading dalam detik agar progress bar berjalan mulus dan tidak terlalu cepat")]
    [Min(0.1f)]
    public float minLoadTime = 4.0f;

    [Tooltip("Format teks loading ({0} akan diisi angka persen 0-100)")]
    public string textFormat = "MEMUAT... {0}%";

    [Tooltip("Kecepatan halus perpindahan progress bar menuju target")]
    [Min(0.1f)]
    public float barSmoothSpeed = 0.8f;

    [Tooltip("Jeda singkat saat progress sudah 100% sebelum pindah scene agar pemain sempat melihat 100%")]
    [Min(0f)]
    public float delayAtComplete = 0.25f;

    [Header("3. Fallback Testing (Opsional)")]
    [Tooltip("Scene yang dimuat jika LoadingScene dijalankan langsung dari Editor tanpa melalui SceneLoader")]
    public string fallbackSceneName = "MenuUtama";

    private Coroutine loadingCoroutine;

    private void Start()
    {
        Time.timeScale = 1f;

        if (loadingBar != null)
        {
            loadingBar.minValue = 0f;
            loadingBar.maxValue = 1f;
            loadingBar.wholeNumbers = false;
            loadingBar.interactable = false;
            loadingBar.value = 0f;
        }

        UpdateLoadingUI(0f);

        string targetScene = SceneLoader.TargetSceneName;
        if (string.IsNullOrWhiteSpace(targetScene))
        {
            targetScene = fallbackSceneName;
            Debug.LogWarning("[LoadingSceneController] Tidak ada target scene dari SceneLoader. Menggunakan fallback: '" + targetScene + "'.");
        }

        if (string.IsNullOrWhiteSpace(targetScene))
        {
            Debug.LogError("[LoadingSceneController] Nama scene tujuan kosong dan fallbackSceneName belum diisi.");
            return;
        }

        loadingCoroutine = StartCoroutine(LoadSceneAsyncRoutine(targetScene));
    }

    private void OnDestroy()
    {
        if (loadingCoroutine != null)
        {
            StopCoroutine(loadingCoroutine);
            loadingCoroutine = null;
        }
    }

    private IEnumerator LoadSceneAsyncRoutine(string targetScene)
    {
        if (!Application.CanStreamedLevelBeLoaded(targetScene))
        {
            Debug.LogError("[LoadingSceneController] Scene '" + targetScene + "' tidak ditemukan atau belum aktif di Build Settings!");
            yield break;
        }

        AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(targetScene);
        if (asyncOperation == null)
        {
            Debug.LogError("[LoadingSceneController] Gagal memulai LoadSceneAsync untuk '" + targetScene + "'.");
            yield break;
        }

        asyncOperation.allowSceneActivation = false;

        float elapsedTime = 0f;
        float displayedProgress = 0f;
        float targetDuration = Mathf.Max(0.1f, minLoadTime);

        while (!asyncOperation.isDone)
        {
            elapsedTime += Time.unscaledDeltaTime;

            // Unity menahan asyncOperation.progress di 0.9f sampai allowSceneActivation = true
            float realProgress = Mathf.Clamp01(asyncOperation.progress / 0.9f);
            float timeProgress = Mathf.Clamp01(elapsedTime / targetDuration);
            float targetProgress = Mathf.Min(realProgress, timeProgress);

            displayedProgress = Mathf.MoveTowards(
                displayedProgress,
                targetProgress,
                Time.unscaledDeltaTime * Mathf.Max(0.1f, barSmoothSpeed)
            );

            UpdateLoadingUI(displayedProgress);

            bool loadingReady = asyncOperation.progress >= 0.9f;
            bool minTimeReached = elapsedTime >= targetDuration;
            bool barComplete = displayedProgress >= 0.999f;

            if (loadingReady && minTimeReached && barComplete)
            {
                UpdateLoadingUI(1f);
                if (delayAtComplete > 0f)
                {
                    yield return new WaitForSecondsRealtime(delayAtComplete);
                }
                else
                {
                    yield return null;
                }

                SceneLoader.ClearTargetScene();
                asyncOperation.allowSceneActivation = true;
                yield break;
            }

            yield return null;
        }
    }

    private void UpdateLoadingUI(float normalizedProgress)
    {
        float clamped = Mathf.Clamp01(normalizedProgress);

        if (loadingBar != null)
        {
            loadingBar.value = clamped;
        }

        if (loadingText != null)
        {
            int percent = Mathf.Clamp(Mathf.RoundToInt(clamped * 100f), 0, 100);
            string format = string.IsNullOrEmpty(textFormat) ? "MEMUAT... {0}%" : textFormat;
            loadingText.text = string.Format(format, percent);
        }
    }
}
