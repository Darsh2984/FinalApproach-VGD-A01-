using UnityEngine;

// ==================================================
// SIMPLE PLAYER WALKER
// A self-contained first-person walker for the story
// scenes (home, hospital, dream). WASD + mouse look,
// gravity, no external prefab or input-asset wiring needed.
// StoryUI freezes it while dialogue, journal or pause is
// open so the player never wanders off mid-conversation.
// ==================================================
[RequireComponent(typeof(CharacterController))]
public class SimplePlayerWalker : MonoBehaviour
{
    public static SimplePlayerWalker Instance { get; private set; }

    [Header("Movement")]
    public float walkSpeed = 4f;
    public float gravity = -18f;

    [Header("Look")]
    public Transform cameraTransform;
    public float lookSensitivity = 2f;
    public float pitchLimit = 80f;

    private CharacterController controller;
    private float verticalVelocity;
    private float pitch;
    private bool frozen;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Freeze(bool value)
    {
        frozen = value;
        Cursor.lockState =
            value ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = value;
    }

    private void Update()
    {
        if (frozen) return;

        // Mouse look
        float mouseX = Input.GetAxis("Mouse X") * lookSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * lookSensitivity;
        transform.Rotate(Vector3.up * mouseX);
        pitch = Mathf.Clamp(pitch - mouseY, -pitchLimit, pitchLimit);

        if (cameraTransform != null)
            cameraTransform.localEulerAngles =
                new Vector3(pitch, 0f, 0f);

        // Movement
        Vector3 move =
            transform.right * Input.GetAxis("Horizontal") +
            transform.forward * Input.GetAxis("Vertical");
        move = Vector3.ClampMagnitude(move, 1f) * walkSpeed;

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;

        controller.Move(move * Time.deltaTime);
    }
}
