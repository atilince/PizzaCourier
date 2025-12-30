using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DeliveryPoint : MonoBehaviour
{
    [HideInInspector] public PizzaShop ownerShop;

    Collider col;
    Renderer rend;
    Color baseCol;

    void Awake()
    {
        col = GetComponent<Collider>();
        col.isTrigger = true;

        rend = GetComponent<Renderer>();
        if (rend != null)
            baseCol = rend.material.color;
    }

    public void SetHighlight(bool on)
    {
        if (rend == null) return;

        Color c = baseCol;
        c.a = on ? 1f : 0.5f;
        rend.material.color = c;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        var dm = FindObjectOfType<DeliveryManager>();
        if (dm == null) return;

        dm.CompleteDelivery(this);
        SetHighlight(false);
    }
}
