using UnityEngine;

public class MinimapFollow : MonoBehaviour
{
    public Transform target;
    public float height = 80f;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 p = target.position;
        p.y = height;
        transform.position = p;

        transform.rotation = Quaternion.Euler(
            90f,
            target.eulerAngles.y,
            0f
        );
    }
}
