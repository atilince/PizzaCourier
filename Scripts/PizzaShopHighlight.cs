using UnityEngine;

public class PizzaShopHighlight : MonoBehaviour
{
    MeshRenderer mr;
    Color baseCol;

    public Color highlightColor = Color.yellow;

    void Awake()
    {
        mr = GetComponent<MeshRenderer>();
        if (mr != null)
            baseCol = mr.material.color;
    }

    public void SetHighlighted(bool on)
    {
        if (mr == null) return;
        mr.material.color = on ? highlightColor : baseCol;
    }
}
