using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Helper statis reusable untuk perpindahan scene pada game GEPAL.
/// - LoadWithLoading(sceneName): menyimpan scene tujuan lalu membuka LoadingScene.
/// - LoadDirect(sceneName): berpindah langsung ke scene tujuan tanpa loading screen.
/// </summary>
public static class SceneLoader
{
    public const string DefaultLoadingSceneName = "LoadingScene";

    private static string targetSceneName = string.Empty;

    /// <summary>
    /// Nama scene tujuan yang akan dimuat oleh LoadingSceneController.
    /// </summary>
    public static string TargetSceneName => targetSceneName;

    /// <summary>
    /// Menyimpan nama scene tujuan lalu membuka LoadingScene untuk asynchronous loading.
    /// </summary>
    public static void LoadWithLoading(string sceneName)
    {
        LoadWithLoading(sceneName, DefaultLoadingSceneName);
    }

    /// <summary>
    /// Overload jika suatu saat nama scene loading ingin ditentukan secara dinamis.
    /// </summary>
    public static void LoadWithLoading(string sceneName, string loadingSceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogWarning("[SceneLoader] Nama scene tujuan kosong. Perpindahan dibatalkan.");
            return;
        }

        Time.timeScale = 1f;
        targetSceneName = sceneName.Trim();

        if (!Application.CanStreamedLevelBeLoaded(targetSceneName))
        {
            Debug.LogWarning("[SceneLoader] Scene tujuan '" + targetSceneName + "' belum terdaftar/aktif di Build Settings.");
        }

        string loaderScene = string.IsNullOrWhiteSpace(loadingSceneName)
            ? DefaultLoadingSceneName
            : loadingSceneName.Trim();

        if (Application.CanStreamedLevelBeLoaded(loaderScene))
        {
            SceneManager.LoadScene(loaderScene);
        }
        else
        {
            Debug.LogWarning("[SceneLoader] '" + loaderScene + "' belum ada di Build Settings. Memuat '" + targetSceneName + "' secara langsung.");
            string fallbackTarget = targetSceneName;
            ClearTargetScene();
            SceneManager.LoadScene(fallbackTarget);
        }
    }

    /// <summary>
    /// Berpindah langsung ke scene tujuan tanpa melewati LoadingScene.
    /// </summary>
    public static void LoadDirect(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogWarning("[SceneLoader] Nama scene tujuan kosong. Perpindahan dibatalkan.");
            return;
        }

        Time.timeScale = 1f;
        ClearTargetScene();

        string trimmedScene = sceneName.Trim();
        if (!Application.CanStreamedLevelBeLoaded(trimmedScene))
        {
            Debug.LogWarning("[SceneLoader] Scene '" + trimmedScene + "' belum terdaftar/aktif di Build Settings.");
        }

        SceneManager.LoadScene(trimmedScene);
    }

    /// <summary>
    /// Menghapus target scene tersimpan setelah proses loading selesai.
    /// </summary>
    public static void ClearTargetScene()
    {
        targetSceneName = string.Empty;
    }
}
