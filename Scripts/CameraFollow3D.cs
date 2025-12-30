using UnityEngine;

public class CameraFollow3D : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 5f, -8f);
    public float smoothSpeed = 0.125f;
    public bool followRotation = true;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 wantPos;

        if (followRotation)
            wantPos = target.TransformPoint(offset);
        else
            wantPos = target.position + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            wantPos,
            smoothSpeed
        );

        transform.LookAt(target);
    }
}
