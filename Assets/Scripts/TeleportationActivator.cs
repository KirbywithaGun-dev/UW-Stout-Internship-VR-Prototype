using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.UI;

public class TeleportationActivator : MonoBehaviour
{
    [SerializeField] private XRRayInteractor teleportInteractor;
    [SerializeField] private XRRayInteractor rayInteractor;
    [SerializeField] private InputActionProperty teleportActivatorAction;

    private UnityAction<UIHoverEventArgs> uiHoverListener;

    private void Awake()
    {
        // Keep a stable delegate so it can be removed later.
        uiHoverListener = _ => DisableTeleportRay();
    }

    private void OnEnable()
    {
        if (teleportActivatorAction.action != null)
            teleportActivatorAction.action.performed += OnTeleportPerformed;

        if (rayInteractor != null)
            rayInteractor.uiHoverEntered.AddListener(uiHoverListener);
    }

    private void Start()
    {
        DisableTeleportRay();
    }

    private void OnDisable()
    {
        if (teleportActivatorAction.action != null)
            teleportActivatorAction.action.performed -= OnTeleportPerformed;

        if (rayInteractor != null)
            rayInteractor.uiHoverEntered.RemoveListener(uiHoverListener);

        DisableTeleportRay();
    }

    private void OnTeleportPerformed(InputAction.CallbackContext context)
    {
        if (teleportInteractor == null)
            return;

        if (rayInteractor != null && rayInteractor.IsOverUIGameObject())
            return;

        teleportInteractor.gameObject.SetActive(true);
    }

    public void DisableTeleportRay()
    {
        if (teleportInteractor != null)
            teleportInteractor.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (teleportActivatorAction.action != null &&
            teleportActivatorAction.action.WasReleasedThisFrame())
        {
            DisableTeleportRay();
        }
    }
}