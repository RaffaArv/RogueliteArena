using UnityEngine;

public class BillboardUI : MonoBehaviour
{
    private Transform camTransform;

    private void Awake()
    {
        if (Camera.main != null)
        {
            camTransform = Camera.main.transform;
        }
    }

    private void LateUpdate()
    {
        if (camTransform == null) return;

        transform.forward = camTransform.forward;
    }
}
