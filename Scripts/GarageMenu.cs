using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GarageMenu : MonoBehaviour
{
    public GameObject garagePanel;
    public TMP_Text moneyText;
    public TMP_Text statusText;

    public TMP_Text upgradeSpeedBtnText;
    public TMP_Text hireCourierBtnText;

    public GameObject winPanel;
    public TMP_Text winText;
    public TMP_Text winButtonText;

    public DeliveryManager deliveryManager;
    public BikeStats bikeStats;

    public int speedUpgradeCost = 100;
    public float speedUpgradeStep = 0.2f;
    public float maxSpeedMultiplier = 2.5f;

    public int pizzaShopCount = 3;
    public int couriersPerShop = 3;
    public int courierCost = 500;
    public int courierIncomePerInterval = 30;
    public float courierInterval = 10f;

    public TMP_InputField codeInput;
    public int cheatMoneyAmount = 100000;

    int totalCouriers;
    int hiredCouriers;
    int maxSpeedUpgrades;
    float courierTimer;

    void Awake()
    {
        if (deliveryManager == null)
            deliveryManager = FindFirstObjectByType<DeliveryManager>();

        if (bikeStats == null)
            bikeStats = FindFirstObjectByType<BikeStats>();
    }

    void Start()
    {
        totalCouriers = Mathf.Max(1, pizzaShopCount * couriersPerShop);
        maxSpeedUpgrades = Mathf.FloorToInt((maxSpeedMultiplier - 1f) / speedUpgradeStep);

        if (garagePanel != null) garagePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);

        RefreshUI();
        ClearStatus();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (deliveryManager == null) return;
        if (hiredCouriers <= 0) return;

        courierTimer += Time.deltaTime;

        if (courierTimer >= courierInterval)
        {
            courierTimer = 0f;
            deliveryManager.money += hiredCouriers * courierIncomePerInterval;
            RefreshUI();
        }
    }

    public void ToggleGarage()
    {
        if (garagePanel == null) return;

        bool open = !garagePanel.activeSelf;
        garagePanel.SetActive(open);
        Time.timeScale = open ? 0f : 1f;

        ClearStatus();
        RefreshUI();
    }

    public void CloseGarage()
    {
        if (garagePanel != null)
            garagePanel.SetActive(false);

        Time.timeScale = 1f;
        ClearStatus();
    }

    public void OnUpgradeSpeed()
    {
        if (deliveryManager == null || bikeStats == null)
        {
            SetStatus("Hata");
            return;
        }

        int level = GetSpeedLevel();

        if (level >= maxSpeedUpgrades)
        {
            SetStatus("Hız max");
            RefreshUI();
            return;
        }

        if (deliveryManager.money < speedUpgradeCost)
        {
            SetStatus("Para yok");
            RefreshUI();
            return;
        }

        deliveryManager.money -= speedUpgradeCost;
        bikeStats.speedMultiplier += speedUpgradeStep;

        SetStatus("Hız arttı");
        RefreshUI();
        Save();
    }

    public void OnHireCourier()
    {
        if (deliveryManager == null) return;

        if (hiredCouriers >= totalCouriers)
        {
            SetStatus("Hepsi alındı");
            ShowWinPanel();
            return;
        }

        if (deliveryManager.money < courierCost)
        {
            SetStatus("Para yetmedi");
            return;
        }

        deliveryManager.money -= courierCost;
        hiredCouriers++;

        RefreshUI();
        Save();

        if (hiredCouriers >= totalCouriers)
            ShowWinPanel();
    }

    void ShowWinPanel()
    {
        if (winPanel == null) return;

        if (garagePanel != null)
            garagePanel.SetActive(false);

        Time.timeScale = 0f;
        winPanel.SetActive(true);

        int idx = SceneManager.GetActiveScene().buildIndex;
        bool city2 = (idx == 1);

        if (winText != null)
        {
            winText.text = city2
                ? "City 3 yapım aşamasında\nİlk şehre dön"
                : "TEBRİKLER\nYeni şehir açıldı";
        }

        if (winButtonText != null)
            winButtonText.text = city2 ? "Geri Dön" : "Devam Et";
    }

    public void OnWinContinue()
    {
        Time.timeScale = 1f;

        if (winPanel != null)
            winPanel.SetActive(false);

        int current = SceneManager.GetActiveScene().buildIndex;
        int target = (current == 0) ? 1 : 0;

        PlayerPrefs.SetInt("CityIndex", target);
        PlayerPrefs.SetFloat("Money", 0f);
        PlayerPrefs.SetInt("CourierCount", 0);
        PlayerPrefs.SetFloat("SpeedMultiplier", 1f);
        PlayerPrefs.Save();

        SceneManager.LoadScene(target);
    }

    public void OnApplyCode()
    {
        if (codeInput == null || deliveryManager == null) return;

        string code = codeInput.text.Trim().ToUpper();

        if (code == "HESOYAM")
        {
            deliveryManager.money += cheatMoneyAmount;
            SetStatus("Para eklendi");
            Save();
        }
        else if (code == "RESET")
        {
            if (SaveManager.Instance != null)
                SaveManager.Instance.ClearSave();
            else
                PlayerPrefs.DeleteAll();

            SceneManager.LoadScene(0);
            return;
        }
        else
        {
            SetStatus("Yanlış kod");
        }

        codeInput.text = "";
        codeInput.DeactivateInputField();
        RefreshUI();
    }

    void RefreshUI()
    {
        if (moneyText != null && deliveryManager != null)
            moneyText.text = "Para: " + Mathf.RoundToInt(deliveryManager.money);

        if (hireCourierBtnText != null)
            hireCourierBtnText.text = "Kurye Çalıştır (" + hiredCouriers + "/" + totalCouriers + ")";

        if (upgradeSpeedBtnText != null)
            upgradeSpeedBtnText.text = "Hız Yükselt (" + GetSpeedLevel() + "/" + maxSpeedUpgrades + ")";
    }

    int GetSpeedLevel()
    {
        if (bikeStats == null) return 0;
        return Mathf.RoundToInt((bikeStats.speedMultiplier - 1f) / speedUpgradeStep);
    }

    void SetStatus(string msg)
    {
        if (statusText != null)
            statusText.text = msg;
    }

    void ClearStatus()
    {
        if (statusText != null)
            statusText.text = "";
    }

    void Save()
    {
        if (SaveManager.Instance != null)
            SaveManager.Instance.SaveGame();
    }

    public int GetHiredCourierCount()
    {
        return hiredCouriers;
    }

    public void SetHiredCourierCount(int value)
    {
        hiredCouriers = Mathf.Clamp(value, 0, totalCouriers);
        RefreshUI();

        if (hiredCouriers >= totalCouriers)
            ShowWinPanel();
    }
}
