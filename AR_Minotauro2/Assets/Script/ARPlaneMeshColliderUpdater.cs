using UnityEngine;
using UnityEngine.XR.ARFoundation;

[RequireComponent(typeof(ARPlane))]
[RequireComponent(typeof(MeshCollider))]
[RequireComponent(typeof(ARPlaneMeshVisualizer))]
public class ARPlaneMeshColliderUpdater : MonoBehaviour
{
    private ARPlane plane;
    private MeshCollider meshCollider;
    private ARPlaneMeshVisualizer visualizer;

    void Awake()
    {
        // Obtém referências
        plane = GetComponent<ARPlane>();
        meshCollider = GetComponent<MeshCollider>();
        visualizer = GetComponent<ARPlaneMeshVisualizer>();

        // Atualiza o MeshCollider inicialmente
        UpdateCollider();

        // Inscreve no evento de alteração da borda do plano
        plane.boundaryChanged += OnBoundaryChanged;
    }

    void OnDestroy()
    {
        // Remove inscrição para evitar leaks
        plane.boundaryChanged -= OnBoundaryChanged;
    }

    // Chamado sempre que o contorno do plano muda
    private void OnBoundaryChanged(ARPlaneBoundaryChangedEventArgs args)
    {
        UpdateCollider();
    }

    // Atualiza o MeshCollider com a malha do visualizador
    private void UpdateCollider()
    {
        if (visualizer == null || meshCollider == null) return;

        Mesh mesh = visualizer.mesh;

        if (mesh != null)
        {
            // Evita referência duplicada e vazamento de memória
            meshCollider.sharedMesh = null;
            meshCollider.sharedMesh = mesh;
        }
    }
}
