using UnityEngine;

public class ForcePlayerStart : MonoBehaviour
{
    public Transform startPoint;

    private void Start()
    {
        if (startPoint != null)
        {
            transform.position = startPoint.position;
            transform.rotation = startPoint.rotation;
        }
    }
}
