using UnityEngine;

public class camerafollow : MonoBehaviour
{
    public Transform playerTransform;
    public Vector3 offset = new Vector3(0, 3, -4);

    private void Update()
    {
        gameObject.transform.position = playerTransform.position + offset;
    }
}
