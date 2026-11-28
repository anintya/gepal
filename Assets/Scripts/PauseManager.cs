using UnityEngine;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    public Image gambarTombolPause; // Masukkan objek BtnPause
    public Sprite ikonJalan;        // Masukkan gambar "play (2)" (ikon ||)
    public Sprite ikonBerhenti;     // Masukkan gambar "Stop_0" (ikon ■)

    private bool sedangPause = false;

    public void TogglePause()
    {
        sedangPause = !sedangPause;

        if (sedangPause)
        {
            Time.timeScale = 0f; // Timer & sampah berhenti
            gambarTombolPause.sprite = ikonBerhenti; // Berubah jadi ikon ■
        }
        else
        {
            Time.timeScale = 1f; // Game jalan lagi
            gambarTombolPause.sprite = ikonJalan; // Balik jadi ikon ||
        }
    }
}