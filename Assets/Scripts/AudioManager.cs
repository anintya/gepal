using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    public static AudioManager instance;

    [Header("Komponen Audio SFX (Suara Klik)")]
    [SerializeField] public AudioSource audioSource;
    [SerializeField] public AudioClip suaraKlik;

    [Header("Komponen Audio BGM (Musik Latar)")]
    [SerializeField] public AudioSource bgmSource;

    [Tooltip("Audio 1: MenuUtama, PilihKarakter, InputNama, PilihLevel")]
    [SerializeField] public AudioClip audio1_Menu;

    [Tooltip("Audio 2: Semua scene Cutscene dan Materi")]
    [SerializeField] public AudioClip audio2_CutsceneMateri;

    [Header("Audio 3: Gameplay (Berbeda Tiap Level)")]
    [SerializeField] public AudioClip audio3_Level1;
    [SerializeField] public AudioClip audio3_Level2;
    [SerializeField] public AudioClip audio3_Level3;
    [SerializeField] public AudioClip audio3_Level4;

    [Header("Audio 4: Semua scene Kuis")]
    [SerializeField] public AudioClip audio4_Kuis;

    private float waktuKlikTerakhir = -1f;
    private const string BGM_MUTE_KEY = "BGM_Muted";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void PastikanAudioManagerAda()
    {
        if (Instance != null)
            return;

        AudioManager existing = FindFirstObjectByType<AudioManager>(FindObjectsInactive.Include);
        if (existing != null)
            return;

        GameObject prefab = Resources.Load<GameObject>("AudioManager");
        if (prefab != null)
        {
            Instantiate(prefab);
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        // Siapkan AudioSource untuk SFX
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
        audioSource.playOnAwake = false;

        // Siapkan AudioSource terpisah khusus untuk BGM
        if (bgmSource == null)
        {
            AudioSource[] sources = GetComponents<AudioSource>();
            if (sources.Length > 1)
            {
                bgmSource = sources[1];
            }
            else
            {
                bgmSource = gameObject.AddComponent<AudioSource>();
            }
        }
        bgmSource.playOnAwake = false;
        bgmSource.loop = true;
        bgmSource.mute = PlayerPrefs.GetInt(BGM_MUTE_KEY, 0) == 1;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        PasangSuaraKeSemuaTombol();
        AturBGMUntukScene(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PasangSuaraKeSemuaTombol();
        AturBGMUntukScene(scene.name);
    }

    // --- LOGIKA BGM OTOMATIS (SESUAI NAMA SCENE KAMU) ---
    private void AturBGMUntukScene(string sceneName)
    {
        // 1. Jika di LoadingScene, biarkan musik sebelumnya tetap berjalan
        if (sceneName == "LoadingScene")
            return;

        // 2. Kelompok Menu (Audio 1)
        if (sceneName == "MenuUtama" || sceneName == "PilihKarakter" || 
            sceneName == "InputNama" || sceneName == "PilihLevel")
        {
            PutarBGM(audio1_Menu);
        }
        // 3. Kelompok Cutscene & Materi (Audio 2)
        else if (sceneName.Contains("Cutscene") || sceneName.Contains("Materi"))
        {
            PutarBGM(audio2_CutsceneMateri);
        }
        // 4. Kelompok Kuis (Audio 4)
        else if (sceneName.Contains("Kuis"))
        {
            PutarBGM(audio4_Kuis);
        }
        // 5. Kelompok Gameplay Level 1 - 4 (Audio 3)
        else if (sceneName == "Level1_Game")
        {
            PutarBGM(audio3_Level1);
        }
        else if (sceneName == "Level2_GameHematListrik" || sceneName == "Level2_GameHematAir")
        {
            PutarBGM(audio3_Level2);
        }
        else if (sceneName == "Level3_Game")
        {
            PutarBGM(audio3_Level3);
        }
        else if (sceneName == "Level4_Game1_TempatPensil" || sceneName == "Level4_Game2_Celengan")
        {
            PutarBGM(audio3_Level4);
        }
    }

    public void PutarBGM(AudioClip clip)
    {
        if (clip == null || bgmSource == null) return;

        // Jangan restart musik jika lagu yang sama sedang diputar
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void ToggleMuteBGM()
    {
        if (bgmSource == null) return;
        bgmSource.mute = !bgmSource.mute;
        PlayerPrefs.SetInt(BGM_MUTE_KEY, bgmSource.mute ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetVolumeBGM(float volume)
    {
        if (bgmSource == null) return;
        bgmSource.volume = Mathf.Clamp01(volume);
    }

    // --- LOGIKA SFX KLIK TOMBOL ---
    public void PasangSuaraKeSemuaTombol()
    {
        Button[] semuaTombol = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (Button tombol in semuaTombol)
        {
            if (tombol == null) continue;

            if (tombol.GetComponent<AutoButtonClickSound>() == null)
            {
                tombol.gameObject.AddComponent<AutoButtonClickSound>();
            }
        }
    }

    public void PutarSuaraKlik()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (audioSource != null && suaraKlik != null)
        {
            if (Time.unscaledTime - waktuKlikTerakhir < 0.05f)
                return;

            waktuKlikTerakhir = Time.unscaledTime;
            audioSource.PlayOneShot(suaraKlik);
        }
    }

    public void PlayKlik() => PutarSuaraKlik();
    public void PlayClick() => PutarSuaraKlik();
}

public class AutoButtonClickSound : MonoBehaviour, IPointerClickHandler
{
    private Button tombol;

    private void Awake()
    {
        tombol = GetComponent<Button>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (tombol == null)
        {
            tombol = GetComponent<Button>();
        }

        if (tombol != null && tombol.interactable)
        {
            AudioManager.Instance?.PutarSuaraKlik();
        }
    }
}