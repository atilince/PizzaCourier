using UnityEngine;

public class DeliveryPointHighlight : MonoBehaviour
{
    MeshRenderer mr;
    Collider col;
    Color baseEm;

    public Color deliveryEmissionColor = Color.green;
    public float emissionIntensity = 2f;

    void Awake()
    {
        mr = GetComponent<MeshRenderer>();
        col = GetComponent<Collider>();

        if (mr != null)
            baseEm = mr.material.GetColor("_EmissionColor");
    }

    public void SetActive(bool on)
    {
        if (mr != null) mr.enabled = on;
        if (col != null) col.enabled = on;
        if (mr == null) return;

        if (on)
        {
            mr.material.EnableKeyword("_EMISSION");
            mr.material.SetColor("_EmissionColor", deliveryEmissionColor * emissionIntensity);
        }
        else
        {
            mr.material.SetColor("_EmissionColor", baseEm);
            if (baseEm == Color.black)
                mr.material.DisableKeyword("_EMISSION");
        }
    }
}
