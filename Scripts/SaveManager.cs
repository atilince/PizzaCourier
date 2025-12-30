using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    public DeliveryManager deliveryManager;
    public GarageMenu garageMenu;
    public BikeStats bikeStats;

    public bool autoSaveOnPause = true;
    public bool autoSaveOnQuit = true;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += SceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= SceneLoaded;
    }

    void Start()
    {
        FindRefs();
    }

    void OnApplicationPause(bool p)
    {
        if (p && autoSaveOnPause)
            SaveGame();
    }

    void OnApplicationQuit()
    {
        if (autoSaveOnQuit)
            SaveGame();
    }

    void SceneLoaded(Scene s, LoadSceneMode m)
    {
        FindRefs();

        if (HasSave())
            StartCoroutine(Apply());
    }

    void FindRefs()
    {
        if (deliveryManager == null)
            deliveryManager = FindFirstObjectByType<DeliveryManager>();

        if (garageMenu == null)
            garageMenu = FindFirstObjectByType<GarageMenu>();

        if (bikeStats == null)
            bikeStats = FindFirstObjectByType<BikeStats>();
    }

    public bool HasSave()
    {
        return PlayerPrefs.HasKey("CityIndex");
    }

    public void SaveGame()
    {
        FindRefs();

        if (deliveryManager == null || garageMenu == null || bikeStats == null)
            return;

        PlayerPrefs.SetFloat("Money", deliveryManager.money);
        PlayerPrefs.SetInt("CityIndex", SceneManager.GetActiveScene().buildIndex);
        PlayerPrefs.SetFloat("SpeedMultiplier", bikeStats.speedMultiplier);
        PlayerPrefs.SetInt("CourierCount", garageMenu.GetHiredCourierCount());

        PlayerPrefs.Save();
    }

    public void LoadGame()
    {
        if (!HasSave()) return;

        int city = PlayerPrefs.GetInt("CityIndex", 0);

        if (city < 0 || city >= SceneManager.sceneCountInBuildSettings)
            city = 0;

        if (SceneManager.GetActiveScene().buildIndex == city)
        {
            FindRefs();
            StartCoroutine(Apply());
        }
        else
        {
            SceneManager.LoadScene(city);
        }
    }

    IEnumerator Apply()
    {
        yield return null;
        yield return null;

        FindRefs();

        if (deliveryManager == null || garageMenu == null || bikeStats == null)
            yield break;

        deliveryManager.money = PlayerPrefs.GetFloat("Money", 0f);
        bikeStats.speedMultiplier = PlayerPrefs.GetFloat("SpeedMultiplier", 1f);
        garageMenu.SetHiredCourierCount(
            PlayerPrefs.GetInt("CourierCount", 0)
        );
    }

    public void ClearSave()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }

    public void StartNewGame()
    {
        ClearSave();
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}
