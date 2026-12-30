using UnityEngine;

/// <summary>
/// Komponen navigasi tombol yang reusable untuk dihubungkan langsung lewat OnClick() di Inspector Unity.
/// </summary>
public class ButtonNavigation : MonoBehaviour
{
    [Header("Pengaturan Audio Tombol (Opsional)")]
    [Tooltip("Centang untuk memutar suara klik dari AudioManager (jika tersedia di scene)")]
    public bool playClickSound = true;

    /// <summary>
    /// Berpindah ke scene tujuan melalui LoadingScene (cocok untuk tombol Mulai, pilih Level, Lanjut ke Game, dan Menu Utama).
    /// Hubungkan di Button OnClick() lalu isi nama scene di kolom parameter string.
    /// </summary>
    public void GoWithLoading(string sceneName)
    {
        PlayClickSoundIfEnabled();
        SceneLoader.LoadWithLoading(sceneName);
    }

    /// <summary>
    /// Berpindah langsung ke scene tujuan tanpa melewati LoadingScene (cocok untuk PilihKarakter <-> InputNama <-> PilihLevel).
    /// Hubungkan di Button OnClick() lalu isi nama scene di kolom parameter string.
    /// </summary>
    public void GoDirect(string sceneName)
    {
        PlayClickSoundIfEnabled();
        SceneLoader.LoadDirect(sceneName);
    }

    private void PlayClickSoundIfEnabled()
    {
        if (playClickSound && AudioManager.Instance != null)
        {
            AudioManager.Instance.PutarSuaraKlik();
        }
    }
}
