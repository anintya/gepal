using UnityEngine;
using UnityEngine.SceneManagement;

public class PindahScene : MonoBehaviour
{
    // =========================================
    // PINDAH KE SCENE INPUT NAMA
    // =========================================

    public void KeInputNama()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("InputNama");
    }


    // =========================================
    // PINDAH KE SCENE PILIH KARAKTER
    // =========================================

    public void KePilihKarakter()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("PilihKarakter");
    }


    // =========================================
    // PINDAH KE SCENE PILIH LEVEL
    // =========================================

    public void KePilihLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("PilihLevel");
    }


    // =========================================
    // KEMBALI KE MENU UTAMA
    // =========================================

    public void KembaliKeMenuUtama()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuUtama");
    }


    // =========================================
    // KELUAR DARI GAME
    // =========================================

    public void KeluarGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }


    // =========================================
    // MASUK KE CUTSCENE LEVEL 1
    // =========================================

    public void KeLevel1Cutscene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level1_Cutscene");
    }


    // =========================================
    // MASUK KE MATERI LEVEL 1
    // =========================================

    public void KeLevel1Materi()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level1_Materi");
    }


    // =========================================
    // MASUK KE GAMEPLAY LEVEL 1
    // =========================================

    public void KeLevel1Game()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level1_Game");
    }


    // =========================================
    // MASUK KE KUIS LEVEL 1
    // =========================================

    public void KeLevel1Kuis()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level1_Kuis");
    }


    // =========================================
    // MASUK KE CUTSCENE LEVEL 2
    // =========================================

    public void KeLevel2Cutscene()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PutarSuaraKlik();
        SceneManager.LoadScene("Level2_Cutscene");
    }


    // =========================================
    // MASUK KE MATERI LEVEL 2
    // =========================================

    public void KeLevel2Materi()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PutarSuaraKlik();
        SceneManager.LoadScene("Level2_Materi");
    }


    // =========================================
    // MASUK KE GAMEPLAY LEVEL 2
    // =========================================

    public void KeLevel2Game()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PutarSuaraKlik();

        if (Application.CanStreamedLevelBeLoaded("Level2_Game"))
        {
            SceneManager.LoadScene("Level2_Game");
        }
        else if (Application.CanStreamedLevelBeLoaded("Level2_GameAreaKelas"))
        {
            SceneManager.LoadScene("Level2_GameAreaKelas");
        }
        else
        {
            SceneManager.LoadScene("Level2_Game");
        }
    }


    // =========================================
    // MASUK KE KUIS LEVEL 2
    // =========================================

    public void KeLevel2Kuis()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PutarSuaraKlik();
        SceneManager.LoadScene("Level2_Kuis");
    }


    // =========================================
    // MASUK KE CUTSCENE LEVEL 3
    // =========================================

    public void KeLevel3Cutscene()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PutarSuaraKlik();
        SceneManager.LoadScene("Level3_Cutscene");
    }


    // =========================================
    // MASUK KE MATERI LEVEL 3
    // =========================================

    public void KeLevel3Materi()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PutarSuaraKlik();
        SceneManager.LoadScene("Level3_Materi");
    }


    // =========================================
    // MASUK KE GAMEPLAY LEVEL 3
    // =========================================

    public void KeLevel3Game()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PutarSuaraKlik();
        SceneManager.LoadScene("Level3_Game");
    }


    // =========================================
    // MASUK KE KUIS LEVEL 3
    // =========================================

    public void KeLevel3Kuis()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PutarSuaraKlik();
        SceneManager.LoadScene("Level3_Kuis");
    }
}