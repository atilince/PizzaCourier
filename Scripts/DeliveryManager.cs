using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{
    public static DeliveryManager Instance;

    public Transform player;
    public float rewardPerDelivery = 50f;
    public float minDeliveryDistance = 40f;

    public TMP_Text taskText;
    public TMP_Text moneyText;

    public bool useTimer = true;
    public float deliveryTimeLimit = 60f;
    public TMP_Text timerText;

    public PizzaShop currentShop;
    public DeliveryPoint currentDelivery;
    public float money;

    bool hasPizza;
    bool timerOn;
    bool timedOut;

    float timeLeft;

    List<PizzaShop> shops = new List<PizzaShop>();

    PizzaShopHighlight highlighted;
    DeliveryPoint activePoint;

    void Awake()
    {
        Instance = this;

        shops = FindObjectsOfType<PizzaShop>().ToList();
        HidePoints();

        if (timerText != null)
            timerText.text = "";
    }

    void Update()
    {
        UpdateText();
        UpdateShopHighlight();
        UpdateTime();
    }

    public void RegisterShop(PizzaShop s)
    {
        if (!shops.Contains(s))
            shops.Add(s);
    }

    public void NotifyPlayerAtShop(PizzaShop shop)
    {
        if (hasPizza) return;

        currentShop = shop;
        currentDelivery = PickPoint(shop);

        if (currentDelivery == null) return;

        hasPizza = true;
        currentDelivery.ownerShop = shop;

        SetActivePoint(currentDelivery);

        if (useTimer)
            StartTimer();
    }

    public void CompleteDelivery(DeliveryPoint p)
    {
        if (!hasPizza) return;
        if (p != currentDelivery) return;

        if (!timedOut)
            money += rewardPerDelivery;

        hasPizza = false;
        currentDelivery = null;
        currentShop = null;

        SetActivePoint(null);
        StopTimer();
    }

    public bool HasActiveDelivery()
    {
        return hasPizza && currentDelivery != null;
    }

    public Transform GetCurrentTargetTransform()
    {
        if (HasActiveDelivery())
            return currentDelivery.transform;

        PizzaShop near = GetNearestShop();
        return near != null ? near.transform : null;
    }

    PizzaShop GetNearestShop()
    {
        if (player == null || shops.Count == 0) return null;

        float best = float.MaxValue;
        PizzaShop res = null;

        foreach (var s in shops)
        {
            if (s == null) continue;

            float d = Vector3.Distance(player.position, s.transform.position);
            if (d < best)
            {
                best = d;
                res = s;
            }
        }

        return res;
    }

    void UpdateText()
    {
        if (taskText == null || player == null) return;

        Transform t = GetCurrentTargetTransform();

        if (t == null)
        {
            taskText.text = "Pizzacı yok";
        }
        else
        {
            int m = Mathf.RoundToInt(Vector3.Distance(player.position, t.position));

            if (HasActiveDelivery())
                taskText.text = "Teslimat (" + m + " m)";
            else
                taskText.text = "Pizza al (" + m + " m)";
        }

        if (moneyText != null)
            moneyText.text = "Para: " + Mathf.RoundToInt(money);
    }

    void UpdateShopHighlight()
    {
        if (HasActiveDelivery())
        {
            SetHighlight(null);
            return;
        }

        SetHighlight(GetNearestShop());
    }

    void SetHighlight(PizzaShop shop)
    {
        PizzaShopHighlight h = shop != null ? shop.GetComponent<PizzaShopHighlight>() : null;

        if (highlighted == h) return;

        if (highlighted != null)
            highlighted.SetHighlighted(false);

        highlighted = h;

        if (highlighted != null)
            highlighted.SetHighlighted(true);
    }

    void HidePoints()
    {
        foreach (var p in FindObjectsOfType<DeliveryPoint>())
            SetPointVisible(p, false);

        activePoint = null;
    }

    void SetActivePoint(DeliveryPoint p)
    {
        if (activePoint != null)
            SetPointVisible(activePoint, false);

        activePoint = p;

        if (activePoint != null)
            SetPointVisible(activePoint, true);
    }

    void SetPointVisible(DeliveryPoint p, bool v)
    {
        if (p == null) return;

        var r = p.GetComponent<MeshRenderer>();
        if (r != null) r.enabled = v;

        var c = p.GetComponent<Collider>();
        if (c != null) c.enabled = v;
    }

    DeliveryPoint PickPoint(PizzaShop shop)
    {
        if (shop == null) return null;

        for (int i = 0; i < 30; i++)
        {
            var p = shop.GetRandomPoint();
            if (p == null) return null;

            float d = Vector3.Distance(shop.transform.position, p.transform.position);
            if (d >= minDeliveryDistance)
                return p;
        }

        return null;
    }

    void StartTimer()
    {
        timeLeft = deliveryTimeLimit;
        timerOn = true;
        timedOut = false;

        if (timerText != null)
            timerText.text = Mathf.CeilToInt(timeLeft) + " sn";
    }

    void StopTimer()
    {
        timerOn = false;
        timedOut = false;

        if (timerText != null)
            timerText.text = "";
    }

    void UpdateTime()
    {
        if (!useTimer) return;
        if (!HasActiveDelivery()) return;
        if (!timerOn) return;

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            timerOn = false;
            timedOut = true;

            if (timerText != null)
                timerText.text = "Süre bitti";

            return;
        }

        if (timerText != null)
            timerText.text = Mathf.CeilToInt(timeLeft) + " sn";
    }
}
