using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCraftingController : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask groundLayer;
    
    [SerializeField] private GameObject temporaryBuildObject;

    private bool startBuildMode = false;
    private InputSystem_Actions inputSystemActions;
    
    private void Awake()
    {
        inputSystemActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        inputSystemActions.Enable();
        inputSystemActions.Player.Interact.performed += OnInteractPerformed;
        inputSystemActions.Player.Interact.canceled += OnInteractCanceled;
    }

    private void OnDisable()
    {
        inputSystemActions.Player.Interact.performed -= OnInteractPerformed;
        inputSystemActions.Player.Interact.canceled -= OnInteractCanceled;
        inputSystemActions.Disable();
    }

    private void OnInteractPerformed(InputAction.CallbackContext obj)
    {
        startBuildMode = true;
    }
    
    private void OnInteractCanceled(InputAction.CallbackContext obj)
    {
        startBuildMode = false;
    }

    private void Update()
    {
        HandleBuildMode();
    }

    private void HandleBuildMode()
    {
        if (!startBuildMode)
        {
            return;
        }
        
        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hitInfo, 100f, groundLayer))
        {
            Vector3 snappedPoint =
                new Vector3(Mathf.Round(hitInfo.point.x), hitInfo.point.y, Mathf.Round(hitInfo.point.z));
            temporaryBuildObject.transform.position = snappedPoint;
        }
    }
}
