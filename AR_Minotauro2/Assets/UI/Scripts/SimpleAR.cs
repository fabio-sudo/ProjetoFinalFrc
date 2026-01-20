using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Samples.ARStarterAssets;

public class SimpleAR : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Button m_DeleteButton;
    [SerializeField] private GameObject m_ModalMenu;

    [Header("AR Components")]
    [SerializeField] private XRInteractionGroup m_InteractionGroup;
    [SerializeField] private DebugSlider m_DebugPlaneSlider;
    [SerializeField] private GameObject m_DebugPlane;
    [SerializeField] private ARPlaneManager m_PlaneManager;

    [Header("Spawn Parent (para limpar todos os objetos)")]
    [SerializeField] private Transform spawnParent;

    [Header("Inputs")]
    [SerializeField] private XRInputValueReader<Vector2> m_TapStartPositionInput = new XRInputValueReader<Vector2>("Tap Start Position");
    [SerializeField] private XRInputValueReader<Vector2> m_DragCurrentPositionInput = new XRInputValueReader<Vector2>("Drag Current Position");

    private bool m_IsPointerOverUI;
    private bool m_ShowOptionsModal;
    private float menuOpenedTime;
    private bool ignoreNextTouch;

    private IXRFocusInteractable lastFocusedObject;
    private readonly List<ARFeatheredPlaneMeshVisualizerCompanion> featheredPlaneMeshVisualizerCompanions = new List<ARFeatheredPlaneMeshVisualizerCompanion>();

    #region Unity Lifecycle
    private void OnEnable()
    {
        //m_DeleteButton.onClick.AddListener(DeleteFocusedObject);
        m_PlaneManager.planesChanged += OnPlaneChanged;
    }

    private void OnDisable()
    {
        //m_DeleteButton.onClick.RemoveListener(DeleteFocusedObject);
        m_PlaneManager.planesChanged -= OnPlaneChanged;
    }

    private void Start()
    {
        m_PlaneManager.planePrefab = m_DebugPlane;
    }

    private void Update()
    {
        HandleMenuLogic();
        UpdateLastFocusedObject();
    }
    #endregion

    #region Menu Logic
    private void HandleMenuLogic()
    {
        if (m_ShowOptionsModal)
        {
            // espera 0.3s depois de abrir antes de poder fechar
            if (Time.time - menuOpenedTime > 0.3f)
            {
                // Detecta apenas toque inicial (Tap Down)
                bool tapDown = Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began;
                bool clickDown = Input.GetMouseButtonDown(0); // para teste no editor

                if ((tapDown || clickDown) && !m_IsPointerOverUI)
                {
                    m_ModalMenu.SetActive(false);
                    m_ShowOptionsModal = false;
                }
            }

            //m_DeleteButton.gameObject.SetActive(lastFocusedObject != null);
        }
    }

    public void ShowHideModal()
    {
        if (m_ModalMenu == null)
        {
            Debug.LogWarning("ModalMenu não configurado.");
            return;
        }

        m_ShowOptionsModal = !m_ModalMenu.activeSelf;
        m_ModalMenu.SetActive(m_ShowOptionsModal);

        if (m_ShowOptionsModal)
        {
            menuOpenedTime = Time.time;
            ignoreNextTouch = true;
        }
    }
    #endregion

    #region AR Object Handling
    private void UpdateLastFocusedObject()
    {
        var currentFocus = m_InteractionGroup.focusInteractable;

        if (currentFocus != null)
        {
            var mb = currentFocus as MonoBehaviour;
            if (mb != null && mb.GetComponent<Selectable>() == null)
            {
                lastFocusedObject = currentFocus;
            }
        }
    }

    public void DeleteFocusedObject()
    {
        if (lastFocusedObject != null)
        {
            if (lastFocusedObject is MonoBehaviour mb)
            {
                Debug.Log("Apagando: " + mb.name);
                Destroy(mb.gameObject);
                lastFocusedObject = null;
            }
        }
        else
        {
            Debug.Log("Nenhum objeto em foco para apagar!");
        }
    }

    public void ClearAllObjects()
    {
        if (spawnParent == null)
        {
            Debug.LogWarning("SpawnParent não configurado.");
            return;
        }

        foreach (Transform child in spawnParent)
            Destroy(child.gameObject);
    }
    #endregion

    #region AR Plane Handling
    private void OnPlaneChanged(ARPlanesChangedEventArgs eventArgs)
    {
        foreach (var plane in eventArgs.added)
        {
            if (plane.TryGetComponent<ARFeatheredPlaneMeshVisualizerCompanion>(out var visualizer))
            {
                featheredPlaneMeshVisualizerCompanions.Add(visualizer);
                visualizer.visualizeSurfaces = m_DebugPlaneSlider.value != 0;
            }
        }

        foreach (var plane in eventArgs.removed)
        {
            if (plane.TryGetComponent<ARFeatheredPlaneMeshVisualizerCompanion>(out var visualizer))
            {
                featheredPlaneMeshVisualizerCompanions.Remove(visualizer);
            }
        }
    }

    private void ChangePlaneVisibility(bool visible)
    {
        foreach (var visualizer in featheredPlaneMeshVisualizerCompanions)
            visualizer.visualizeSurfaces = visible;
    }

    public void ShowHideDebugSurfaces()
    {
        if (m_DebugPlaneSlider == null)
        {
            Debug.LogWarning("DebugPlaneSlider não configurado.");
            return;
        }

        bool show = !Mathf.Approximately(m_DebugPlaneSlider.value, 1f);
        m_DebugPlaneSlider.value = show ? 1f : 0f;
        ChangePlaneVisibility(show);
    }
    #endregion
}
