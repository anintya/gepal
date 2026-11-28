using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class SuaraTombol : MonoBehaviour
{
    void Start()
    {
        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(PutarSuaraKlik);
        }
    }

    public void PutarSuaraKlik()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayKlik();
        }
    }
}