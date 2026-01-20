using UnityEngine;

public class ResetPlayer : MonoBehaviour
{
    public Transform initialPoint;
    public string[] resetTags = { "Barreira", "ForaPista" };

    private CharacterController controller;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        foreach (string tag in resetTags)
        {
            if (other.CompareTag(tag))
            {
                Respawn();
                break;
            }
        }
    }

    private void Respawn()
    {
        controller.enabled = false;             // Desliga para permitir teleport
        transform.position = initialPoint.position;
        transform.rotation = initialPoint.rotation;
        controller.enabled = true;              // Liga de novo
    }
}
