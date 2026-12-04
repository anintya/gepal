using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class NameInputManager : MonoBehaviour
{
    public TMP_InputField inputFieldNama;
    public Button buttonBack;
    public string namaSceneSelanjutnya = "PilihLevel"; // Sesuaikan nama scene tujuan
    public string namaSceneKembali = "PilihKarakter";

    private void Awake()
    {
        SiapkanTombolBack();
    }

    private void Start()
    {
        Time.timeScale = 1f;
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PasangSuaraKeSemuaTombol();
        }
    }

    private void SiapkanTombolBack()
    {
        if (buttonBack == null)
        {
            GameObject objBack = GameObject.Find("bottonback");
            if (objBack == null)
            {
                objBack = GameObject.Find("buttonback");
            }

            if (objBack != null)
            {
                buttonBack = objBack.GetComponent<Button>();
            }
        }

        if (buttonBack != null)
        {
            buttonBack.onClick = new Button.ButtonClickedEvent();
            buttonBack.onClick.AddListener(KembaliKePilihKarakter);
        }
    }

    public void SimpanDanMulai()
    {
        string namaPemain = inputFieldNama != null ? inputFieldNama.text.Trim() : "";

        // Jika pemain lupa mengetik nama, otomatis pakai nama default "Raka"
        if (string.IsNullOrEmpty(namaPemain))
        {
            namaPemain = "Raka";
        }

        // Simpan nama ke memori (PlayerPrefs)
        PlayerPrefs.SetString("NamaPemain", namaPemain);
        PlayerPrefs.Save();

        // Pindah ke scene selanjutnya
        Time.timeScale = 1f;
        SceneManager.LoadScene(namaSceneSelanjutnya);
    }

    public void KembaliKePilihKarakter()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(namaSceneKembali);
    }
}