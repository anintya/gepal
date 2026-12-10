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
        SesuaikanUkuranBackground();
        SiapkanTombolBack();
    }

    private void SesuaikanUkuranBackground()
    {
        GameObject objBg = GameObject.Find("bg input nama_0");
        if (objBg == null) objBg = GameObject.Find("bg");
        if (objBg == null) return;

        // 1. Jika background sudah berupa UI Image di dalam Canvas, rentangkan pas memenuhi layar
        Image imgBg = objBg.GetComponent<Image>();
        if (imgBg != null)
        {
            RectTransform rt = imgBg.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = Vector2.zero;
            rt.localScale = Vector3.one;
            rt.SetAsFirstSibling();
            imgBg.raycastTarget = false;
            return;
        }

        // 2. Jika background masih berupa SpriteRenderer (misal diseret ke dalam Canvas atau ganti resolusi besar),
        //    lepaskan dari Canvas dan sesuaikan skalanya pas dengan ukuran kamera agar tidak ngezoom
        SpriteRenderer srBg = objBg.GetComponent<SpriteRenderer>();
        if (srBg != null && srBg.sprite != null)
        {
            if (objBg.GetComponentInParent<Canvas>() != null)
            {
                objBg.transform.SetParent(null, false);
            }

            Camera cam = Camera.main;
            if (cam != null && cam.orthographic)
            {
                float tinggiKamera = cam.orthographicSize * 2f;
                float lebarKamera = tinggiKamera * cam.aspect;
                Vector2 ukuranSprite = srBg.sprite.bounds.size;

                if (ukuranSprite.x > 0.01f && ukuranSprite.y > 0.01f)
                {
                    objBg.transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y, 0f);
                    objBg.transform.localScale = new Vector3(
                        lebarKamera / ukuranSprite.x,
                        tinggiKamera / ukuranSprite.y,
                        1f
                    );
                }
            }
        }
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