using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PizzaShop : MonoBehaviour
{
    public string shopName = "Pizza Shop";
    public List<DeliveryPoint> deliveryPoints = new List<DeliveryPoint>();

    DeliveryManager dm;

    void Awake()
    {
        dm = FindObjectOfType<DeliveryManager>();
        if (dm != null)
            dm.RegisterShop(this);

        foreach (var p in deliveryPoints)
            if (p != null)
                p.ownerShop = this;

        var c = GetComponent<Collider>();
        c.isTrigger = true;
    }

    public DeliveryPoint GetRandomPoint()
    {
        if (deliveryPoints == null || deliveryPoints.Count == 0) return null;
        return deliveryPoints[Random.Range(0, deliveryPoints.Count)];
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (dm != null)
            dm.NotifyPlayerAtShop(this);
    }
}
