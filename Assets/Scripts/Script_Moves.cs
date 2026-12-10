using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(AudioSource))]
public class Script_Moves : MonoBehaviour
{
    [Header("InputSystem")]
    [SerializeField] InputActionReference moveValues;
    [SerializeField] InputActionReference mLook;

    [Header("Audio")]
    [SerializeField] AudioSource audioS;   // <- faltaba esto
    [SerializeField] AudioClip steap;
    [SerializeField] AudioClip screaw;

    [Header("Camera")]
    [SerializeField] Transform cam;

    [Header("Speeds")]
    [SerializeField] float speed = 0.5f;
    [SerializeField] float rotSpeed = 0.5f;
    [SerializeField] float gravity = -9.8f;

    CharacterController characterController;
    Vector2 moveTo;
    Vector2 mLookV;
    float verticalVelocity;
    float cameraRot = 0f;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        if (audioS == null) audioS = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        moveValues.action.Enable();
        mLook.action.Enable();
        moveValues.action.performed += MoveAction;
        moveValues.action.canceled += StopPlayer;
        mLook.action.performed += MouseMotion;
        mLook.action.canceled += MouseStop;
    }

    private void OnDisable()
    {
        moveValues.action.performed -= MoveAction;
        moveValues.action.canceled -= StopPlayer;
        mLook.action.performed -= MouseMotion;
        mLook.action.canceled -= MouseStop;
        moveValues.action.Disable();
        mLook.action.Disable();
    }

    private void MouseMotion(InputAction.CallbackContext ctx) => mLookV = ctx.ReadValue<Vector2>();
    private void MouseStop(InputAction.CallbackContext ctx) => mLookV = Vector2.zero;
    private void MoveAction(InputAction.CallbackContext ctx) => moveTo = ctx.ReadValue<Vector2>();

    private void StopPlayer(InputAction.CallbackContext ctx)
    {
        moveTo = Vector2.zero;
        if (audioS.isPlaying && audioS.clip == steap)
            audioS.Stop();
    }

    void RotatePlayer()
    {
        float mouseX = mLookV.x * rotSpeed;
        float mouseY = mLookV.y * rotSpeed;

        transform.Rotate(Vector3.up * mouseX);

        cameraRot -= mouseY;
        cameraRot = Mathf.Clamp(cameraRot, -75f, 75f);
        cam.localRotation = Quaternion.Euler(cameraRot, 0, 0);
    }

    void Update()
    {
        RotatePlayer();

        // Gravedad SIEMPRE, te muevas o no
        if (characterController.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 direction = transform.right * moveTo.x + transform.forward * moveTo.y;
        Vector3 finalMove = direction * speed + Vector3.up * verticalVelocity;
        characterController.Move(finalMove * Time.deltaTime);

        // Pasos: solo si te mueves y estás en el suelo
        if (moveTo != Vector2.zero && characterController.isGrounded)
        {
            if (!audioS.isPlaying)
            {
                audioS.clip = steap;
                audioS.loop = true;
                audioS.Play();
            }
        }
        else if (audioS.clip == steap && audioS.isPlaying)
        {
            audioS.Stop();
        }
    }

    // Para el grito, llámalo desde donde lo necesites:
    public void PlayScream()
    {
        audioS.PlayOneShot(screaw);
    }
}