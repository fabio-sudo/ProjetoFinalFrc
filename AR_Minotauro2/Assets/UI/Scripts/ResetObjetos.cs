using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ResetObjetos : MonoBehaviour
{
    public GameObject[] objetosParaResetar;
    public float alturaAcimaDoPlano = 0.1f; // altura para respawnar acima do plano

    private ARPlaneManager arPlaneManager;

    private void Awake()
    {
        arPlaneManager = FindObjectOfType<ARPlaneManager>();
    }

    public void Resetar()
    {
        Transform cam = Camera.main.transform;

        foreach (var obj in objetosParaResetar)
        {
            if (obj != null)
            {
                obj.SetActive(true);

                // Pega o ponto em frente à câmera
                Vector3 pontoFrente = cam.position + cam.forward * 1f;

                // Encontrar o plano mais próximo nesse ponto
                ARPlane planoMaisProximo = null;
                float distanciaMin = float.MaxValue;

                foreach (var plano in arPlaneManager.trackables)
                {
                    float distancia = Vector3.Distance(plano.center, pontoFrente);
                    if (distancia < distanciaMin)
                    {
                        planoMaisProximo = plano;
                        distanciaMin = distancia;
                    }
                }

                if (planoMaisProximo != null)
                {
                    // Respawna acima do plano
                    Vector3 posicaoFinal = pontoFrente;
                    posicaoFinal.y = planoMaisProximo.center.y + alturaAcimaDoPlano;
                    obj.transform.position = posicaoFinal;

                    // Mantém rotação olhando para frente da câmera
                    Vector3 frenteCamera = cam.forward;
                    frenteCamera.y = 0;
                    obj.transform.rotation = Quaternion.LookRotation(frenteCamera, Vector3.up);

                    // Reinicia física
                    Rigidbody rb = obj.GetComponent<Rigidbody>();
                    if (rb != null)
                    {
                        rb.linearVelocity = Vector3.zero;
                        rb.angularVelocity = Vector3.zero;
                    }
                }
            }
        }
    }
}
