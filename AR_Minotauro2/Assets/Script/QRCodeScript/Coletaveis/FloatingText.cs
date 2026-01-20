using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour
{
    [SerializeField] private TextMeshPro textMesh;

    public float moveUpSpeed = 1f;
    public float lifeTime = 1.2f;
    public float fadeSpeed = 2f;
    public Vector3 offset = new Vector3(0f, 2f, 0f);

    private Transform target;
    private float elapsed;

    public void Init(Transform targetTransform, string text)
    {
        target = targetTransform;
        if (textMesh != null)
            textMesh.text = text;
    }

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        elapsed += Time.deltaTime;

        // posição em cima do target
        Vector3 basePos = (target != null ? target.position : transform.position);
        basePos += offset;
        basePos += Vector3.up * (moveUpSpeed * elapsed);
        transform.position = basePos;

        // olha para a câmera
        if (Camera.main != null)
            transform.forward = Camera.main.transform.forward;

        // fade
        if (textMesh != null)
        {
            Color c = textMesh.color;
            c.a -= fadeSpeed * Time.deltaTime;
            textMesh.color = c;
        }
    }
}
