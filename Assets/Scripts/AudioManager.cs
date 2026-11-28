using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    public static AudioManager instance;

    [Header("Komponen Audio")]
    [SerializeField] public AudioSource audioSource;
    [SerializeField] public AudioClip suaraKlik;

    private float waktuKlikTerakhir = -1f;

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

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        audioSource.playOnAwake = false;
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
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PasangSuaraKeSemuaTombol();
    }

    public void PasangSuaraKeSemuaTombol()
    {
        // Cari SEMUA Button di scene termasuk yang sedang nonaktif (PanelMenang, PanelKalah, PanelPause, NextButton, dll.)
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
            // Cegah suara dobel pada klik yang sama (misal tombol di MenuUtama yang juga punya event OnClick di Inspector)
            if (Time.unscaledTime - waktuKlikTerakhir < 0.05f)
                return;

            waktuKlikTerakhir = Time.unscaledTime;
            audioSource.PlayOneShot(suaraKlik);
        }
    }

    // Pertahankan alias fungsi lama agar tombol di Inspector MenuUtama & script lain tetap kompatibel
    public void PlayKlik()
    {
        PutarSuaraKlik();
    }

    public void PlayClick()
    {
        PutarSuaraKlik();
    }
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