using UnityEngine;
using UnityEngine.InputSystem;

// Va en el objeto "Jugador" (la cápsula), NO en la cámara.
// RequireComponent agrega el Character Controller automáticamente si falta.
[RequireComponent(typeof(CharacterController))]
public class Script_Moves : MonoBehaviour
{
    [Header("InputSystem")]
    [SerializeField] InputActionReference moveValues;   // Player/Move
    [SerializeField] InputActionReference mLook;        // Player/Look

    [Header("Camera")]
    [SerializeField] Transform camara;                  // la Main Camera, hija del jugador

    [Header("Speeds")]
    [SerializeField] float speed = 3f;                  // 0.5 era casi imperceptible
    [SerializeField] float rotSpeed = 0.1f;
    [SerializeField] float gravity = -9.8f;

    CharacterController characterController;
    Vector2 moveTo;
    Vector2 mLookV;
    float verticalVelocity;
    float cameraRot = 0f;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (moveValues == null) Debug.LogError("Falta asignar 'Move Values' en el Inspector");
        if (mLook == null) Debug.LogError("Falta asignar 'M Look' en el Inspector");
        if (camara == null) Debug.LogError("Falta asignar la cámara en el Inspector");
    }

    private void OnEnable()
    {
        if (moveValues != null)
        {
            moveValues.action.Enable();
            moveValues.action.performed += MoveAction;
            moveValues.action.canceled += StopPlayer;
        }
        if (mLook != null)
        {
            mLook.action.Enable();
            mLook.action.performed += MouseMotion;
            mLook.action.canceled += MouseStop;
        }
    }

    private void OnDisable()
    {
        if (moveValues != null)
        {
            moveValues.action.performed -= MoveAction;
            moveValues.action.canceled -= StopPlayer;
            moveValues.action.Disable();
        }
        if (mLook != null)
        {
            mLook.action.performed -= MouseMotion;
            mLook.action.canceled -= MouseStop;
            mLook.action.Disable();
        }
    }

    private void MoveAction(InputAction.CallbackContext ctx)  { moveTo = ctx.ReadValue<Vector2>(); }
    private void StopPlayer(InputAction.CallbackContext ctx)  { moveTo = Vector2.zero; }
    private void MouseMotion(InputAction.CallbackContext ctx) { mLookV = ctx.ReadValue<Vector2>(); }
    private void MouseStop(InputAction.CallbackContext ctx)   { mLookV = Vector2.zero; }

    void RotatePlayer()
    {
        float mouseX = mLookV.x * rotSpeed;
        float mouseY = mLookV.y * rotSpeed;

        transform.Rotate(Vector3.up * mouseX);

        cameraRot -= mouseY;
        cameraRot = Mathf.Clamp(cameraRot, -75f, 75f);
        if (camara != null) camara.localRotation = Quaternion.Euler(cameraRot, 0f, 0f);
    }

    void Update()
    {
        RotatePlayer();

        // Dirección según hacia dónde mira el jugador
        Vector3 direction = transform.right * moveTo.x + transform.forward * moveTo.y;

        // La gravedad se aplica SIEMPRE (antes solo al moverse, y el jugador flotaba)
        if (characterController.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 finalMove = direction * speed + Vector3.up * verticalVelocity;
        characterController.Move(finalMove * Time.deltaTime);
    }
}
