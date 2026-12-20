
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Camera Movement")]
    [SerializeField] private float smoothTime = 0.25f;
    [SerializeField] private float yOffset = 1f;
    [SerializeField] private float lookDownDistance = 3f;

    [Header("Look Ahead")]
    [SerializeField] private float horizontalLookAhead = 1.5f;
    [SerializeField] private float verticalLookAhead = 1.5f;
    [SerializeField] private float lookAheadSmoothTime = 0.3f;
    [SerializeField] private float velocityThreshold = 0.5f;

    [Header("Camera Bounds")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private Vector2 minBounds;
    [SerializeField] private Vector2 maxBounds;

    private Vector3 velocity;
    private Vector2 currentLookAhead;
    private Vector2 lookAheadVelocity;

    private Rigidbody2D targetRb;
    private PlayerMovements targetMovement;
    private InputAction lookDownAction;

    private void Awake()
    {
        lookDownAction = new InputAction("Look Down", InputActionType.Button);
        lookDownAction.AddBinding("<Keyboard>/s");
        lookDownAction.AddBinding("<Gamepad>/dpad/down");
    }

    private void OnEnable()
    {
        if (lookDownAction != null)
            lookDownAction.Enable();
    }

    private void OnDisable()
    {
        if (lookDownAction != null)
            lookDownAction.Disable();
    }

    private void OnDestroy()
    {
        if (lookDownAction != null)
        {
            lookDownAction.Dispose();
            lookDownAction = null;
        }
    }

    private void Start()
    {
        if (target != null)
        {
            targetRb = target.GetComponent<Rigidbody2D>();
            targetMovement = target.GetComponent<PlayerMovements>();
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector2 targetVelocity = Vector2.zero;

        if (targetRb != null)
            targetVelocity = targetRb.linearVelocity;

        // Calcul du Look Ahead
        Vector2 targetLookAhead = Vector2.zero;

        if (targetMovement != null)
        {
            targetLookAhead.x =
                (targetMovement.IsFacingLeft ? -1f : 1f) * horizontalLookAhead;
        }
        else if (Mathf.Abs(targetVelocity.x) > velocityThreshold)
        {
            targetLookAhead.x =
                Mathf.Sign(targetVelocity.x) * horizontalLookAhead;
        }

        if (Mathf.Abs(targetVelocity.y) > velocityThreshold)
        {
            targetLookAhead.y =
                Mathf.Sign(targetVelocity.y) * verticalLookAhead;
        }

        // Lissage indépendant des deux axes
        currentLookAhead.x = Mathf.SmoothDamp(
            currentLookAhead.x,
            targetLookAhead.x,
            ref lookAheadVelocity.x,
            lookAheadSmoothTime
        );

        currentLookAhead.y = Mathf.SmoothDamp(
            currentLookAhead.y,
            targetLookAhead.y,
            ref lookAheadVelocity.y,
            lookAheadSmoothTime
        );

        float lookDown = 0f;

        if (lookDownAction.IsPressed())
        {
            lookDown = lookDownDistance;
        }

        // Position souhaitée
        Vector3 targetPosition = new Vector3(
            target.position.x + currentLookAhead.x,
            target.position.y + yOffset + currentLookAhead.y - lookDown,
            transform.position.z
        );

        // Limites de caméra
        if (useBounds)
        {
            targetPosition.x = Mathf.Clamp(
                targetPosition.x,
                minBounds.x,
                maxBounds.x
            );

            targetPosition.y = Mathf.Clamp(
                targetPosition.y,
                minBounds.y,
                maxBounds.y
            );
        }

        // Déplacement fluide
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            smoothTime
        );
    }
}
