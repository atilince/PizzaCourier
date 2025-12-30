using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MinimapIcons : MonoBehaviour
{
    public Camera minimapCamera;
    public GameObject iconPrefab;
    public Color pizzaColor = Color.yellow;
    public Color deliveryColor = Color.green;

    RectTransform mapRect;

    class Item
    {
        public MinimapMarker marker;
        public RectTransform rect;
        public Image img;
    }

    List<Item> items = new List<Item>();
    DeliveryManager dm;

    void Awake()
    {
        mapRect = GetComponent<RectTransform>();
    }

    void Start()
    {
        if (minimapCamera == null || iconPrefab == null)
        {
            enabled = false;
            return;
        }

        dm = FindObjectOfType<DeliveryManager>();

        var markers = FindObjectsOfType<MinimapMarker>();

        foreach (var m in markers)
        {
            var go = Instantiate(iconPrefab, mapRect);
            var r = go.GetComponent<RectTransform>();
            var i = go.GetComponent<Image>();

            if (i != null)
            {
                i.color = (m.type == MinimapMarker.MarkerType.PizzaShop)
                    ? pizzaColor
                    : deliveryColor;
            }

            items.Add(new Item
            {
                marker = m,
                rect = r,
                img = i
            });
        }
    }

    void LateUpdate()
    {
        if (minimapCamera == null) return;

        bool hasDelivery = dm != null && dm.HasActiveDelivery();

        foreach (var it in items)
        {
            if (it.marker == null)
            {
                it.rect.gameObject.SetActive(false);
                continue;
            }

            if (it.marker.type == MinimapMarker.MarkerType.PizzaShop && hasDelivery)
            {
                it.rect.gameObject.SetActive(false);
                continue;
            }

            if (it.marker.type == MinimapMarker.MarkerType.DeliveryPoint)
            {
                var dp = it.marker.GetComponent<DeliveryPoint>();

                if (dm == null || !hasDelivery || dm.currentDelivery != dp)
                {
                    it.rect.gameObject.SetActive(false);
                    continue;
                }
            }

            Vector3 vp = minimapCamera.WorldToViewportPoint(it.marker.transform.position);

            if (vp.z < 0)
            {
                vp.x = 1f - vp.x;
                vp.y = 1f - vp.y;
            }

            float b = 0.08f;
            vp.x = Mathf.Clamp(vp.x, b, 1f - b);
            vp.y = Mathf.Clamp(vp.y, b, 1f - b);

            Rect rct = mapRect.rect;
            it.rect.anchoredPosition = new Vector2(
                (vp.x - 0.5f) * rct.width,
                (vp.y - 0.5f) * rct.height
            );

            it.rect.gameObject.SetActive(true);
        }
    }
}
