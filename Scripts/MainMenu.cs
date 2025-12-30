using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text info;

    void Start()
    {
        bool city1 = SceneManager.GetActiveScene().buildIndex == 0;

        if (panel != null)
            panel.SetActive(city1);

        Time.timeScale = city1 ? 0f : 1f;

        if (city1 && info != null && string.IsNullOrEmpty(info.text))
        {
            info.text =
                "Şehirde pizzacılar var.\n" +
                "Teslimat yap, para kazan.\n" +
                "Garajdan hızını yükselt ve kurye çalıştır.";
        }
    }

    public void OnClickStartGame()
    {
        if (panel != null)
            panel.SetActive(false);

        Time.timeScale = 1f;

        if (SaveManager.Instance != null && SaveManager.Instance.HasSave())
        {
            SaveManager.Instance.LoadGame();
        }
    }
}
