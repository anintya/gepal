using UnityEngine;
using UnityEngine.SceneManagement;

public class PindahScene : MonoBehaviour
{
    // =========================================
    // PINDAH KE SCENE INPUT NAMA
    // =========================================

    public void KeInputNama()
    {
        SceneLoader.LoadDirect("InputNama");
    }


    // =========================================
    // PINDAH KE SCENE PILIH KARAKTER
    // =========================================

    public void KePilihKarakter()
    {
        SceneLoader.LoadWithLoading("PilihKarakter");
    }


    // =========================================
    // PINDAH KE SCENE PILIH LEVEL
    // =========================================

    public void KePilihLevel()
    {
        SceneLoader.LoadDirect("PilihLevel");
    }


    // =========================================
    // KEMBALI KE MENU UTAMA
    // =========================================

    public void KembaliKeMenuUtama()
    {
        SceneLoader.LoadWithLoading("MenuUtama");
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
        SceneLoader.LoadWithLoading("Level1_Cutscene");
    }


    // =========================================
    // MASUK KE MATERI LEVEL 1
    // =========================================

    public void KeLevel1Materi()
    {
        SceneLoader.LoadWithLoading("Level1_Materi");
    }


    // =========================================
    // MASUK KE GAMEPLAY LEVEL 1
    // =========================================

    public void KeLevel1Game()
    {
        SceneLoader.LoadWithLoading("Level1_Game");
    }


    // =========================================
    // MASUK KE KUIS LEVEL 1
    // =========================================

    public void KeLevel1Kuis()
    {
        SceneLoader.LoadWithLoading("Level1_Kuis");
    }


    // =========================================
    // MASUK KE CUTSCENE LEVEL 2
    // =========================================

    public void KeLevel2Cutscene()
    {
        AudioManager.Instance?.PutarSuaraKlik();
        SceneLoader.LoadWithLoading("Level2_Cutscene");
    }


    // =========================================
    // MASUK KE MATERI LEVEL 2
    // =========================================

    public void KeLevel2Materi()
    {
        AudioManager.Instance?.PutarSuaraKlik();
        SceneLoader.LoadWithLoading("Level2_Materi");
    }


    // =========================================
    // MASUK KE GAMEPLAY LEVEL 2
    // =========================================

    public void KeLevel2Game()
    {
        AudioManager.Instance?.PutarSuaraKlik();

        if (Application.CanStreamedLevelBeLoaded("Level2_GameHematListrik"))
        {
            SceneLoader.LoadWithLoading("Level2_GameHematListrik");
        }
        else if (Application.CanStreamedLevelBeLoaded("Level2_Game"))
        {
            SceneLoader.LoadWithLoading("Level2_Game");
        }
        else if (Application.CanStreamedLevelBeLoaded("Level2_GameAreaKelas"))
        {
            SceneLoader.LoadWithLoading("Level2_GameAreaKelas");
        }
        else
        {
            SceneLoader.LoadWithLoading("Level2_Game");
        }
    }


    // =========================================
    // MASUK KE KUIS LEVEL 2
    // =========================================

    public void KeLevel2Kuis()
    {
        AudioManager.Instance?.PutarSuaraKlik();
        SceneLoader.LoadWithLoading("Level2_Kuis");
    }


    // =========================================
    // MASUK KE CUTSCENE LEVEL 3
    // =========================================

    public void KeLevel3Cutscene()
    {
        AudioManager.Instance?.PutarSuaraKlik();
        SceneLoader.LoadWithLoading("Level3_Cutscene");
    }


    // =========================================
    // MASUK KE MATERI LEVEL 3
    // =========================================

    public void KeLevel3Materi()
    {
        AudioManager.Instance?.PutarSuaraKlik();
        SceneLoader.LoadWithLoading("Level3_Materi");
    }


    // =========================================
    // MASUK KE GAMEPLAY LEVEL 3
    // =========================================

    public void KeLevel3Game()
    {
        AudioManager.Instance?.PutarSuaraKlik();
        SceneLoader.LoadWithLoading("Level3_Game");
    }


    // =========================================
    // MASUK KE KUIS LEVEL 3
    // =========================================

    public void KeLevel3Kuis()
    {
        AudioManager.Instance?.PutarSuaraKlik();
        SceneLoader.LoadWithLoading("Level3_Kuis");
    }


    // =========================================
    // MASUK KE CUTSCENE LEVEL 4
    // =========================================

    public void KeLevel4Cutscene()
    {
        AudioManager.Instance?.PutarSuaraKlik();
        SceneLoader.LoadWithLoading("Level4_Cutscene");
    }


    // =========================================
    // MASUK KE MATERI LEVEL 4
    // =========================================

    public void KeLevel4Materi()
    {
        AudioManager.Instance?.PutarSuaraKlik();
        SceneLoader.LoadWithLoading("Level4_Materi");
    }


    // =========================================
    // MASUK KE GAMEPLAY LEVEL 4 (GAME 1: TEMPAT PENSIL)
    // =========================================

    public void KeLevel4Game()
    {
        AudioManager.Instance?.PutarSuaraKlik();
        SceneLoader.LoadWithLoading("Level4_Game1_TempatPensil");
    }


    // =========================================
    // MASUK KE GAMEPLAY LEVEL 4 (GAME 2: CELENGAN)
    // =========================================

    public void KeLevel4Game2()
    {
        AudioManager.Instance?.PutarSuaraKlik();
        SceneLoader.LoadWithLoading("Level4_Game2_Celengan");
    }


    // =========================================
    // MASUK KE KUIS LEVEL 4
    // =========================================

    public void KeLevel4Kuis()
    {
        AudioManager.Instance?.PutarSuaraKlik();
        SceneLoader.LoadWithLoading("Level4_Kuis");
    }
}