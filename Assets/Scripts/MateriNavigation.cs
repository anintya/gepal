
using UnityEngine;
using UnityEngine.SceneManagement;

public class MateriNavigation : MonoBehaviour
{
    [Header("Panel Materi (Slide 1 & Slide 2)")]
    public GameObject panelOrganik;
    public GameObject panelAnorganik;

    [Header("Navigasi Gameplay (Opsional)")]
    public string namaSceneGame = "";

    private void Start()
    {
        Time.timeScale = 1f;
        TampilkanSlide1();
    }

    // Menampilkan Slide 1 (kompatibel dengan referensi OnClick Level 1 - 3)
    public void TampilkanOrganik()
    {
        TampilkanSlide1();
    }

    public void TampilkanSlide1()
    {
        if (panelOrganik != null)
        {
            panelOrganik.SetActive(true);
        }

        if (panelAnorganik != null)
        {
            panelAnorganik.SetActive(false);
        }
    }

    // Menampilkan Slide 2 (kompatibel dengan referensi OnClick Level 1 - 3)
    public void TampilkanAnorganik()
    {
        TampilkanSlide2();
    }

    public void TampilkanSlide2()
    {
        if (panelOrganik != null)
        {
            panelOrganik.SetActive(false);
        }

        if (panelAnorganik != null)
        {
            panelAnorganik.SetActive(true);
        }
    }

    // Pindah ke scene gameplay sesuai pengaturan namaSceneGame
    public void MulaiBermain()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PutarSuaraKlik();

        if (!string.IsNullOrWhiteSpace(namaSceneGame))
        {
            string tujuan = namaSceneGame.Trim();
            if (Application.CanStreamedLevelBeLoaded(tujuan))
            {
                SceneManager.LoadScene(tujuan);
            }
            else if (tujuan == "Level2_Game" && Application.CanStreamedLevelBeLoaded("Level2_GameAreaKelas"))
            {
                SceneManager.LoadScene("Level2_GameAreaKelas");
            }
            else
            {
                SceneManager.LoadScene(tujuan);
            }
        }
    }
}
