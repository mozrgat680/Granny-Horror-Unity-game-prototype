using UnityEngine;
//using System;
using SimpleInputNamespace;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 4f;
    public float crouchSpeed = 2f;
    public float runSpeed = 6f;
    public float jumpForce = 8f;
    public float gravity = -9.81f;
    //public bool canMove = true;
    [Header("Crouch Settings")]
    public float standingHeight = 2f;
    public float crouchingHeight = 1f;
    public float crouchCamY = 0.75f;
    public float standCamY = 1.6f;
    public KeyCode crouchKey = KeyCode.LeftControl;

    [Header("Mouse Look")]
    public float mouseSensitivity = 2f;
    public Transform cameraHolder;

    [Header("Audio")]
    public AudioSource footstepSource;
    public AudioClip[] footstepClips;
    public float stepInterval = 0.5f;

    [Header("Head Bobbing")]
    public float bobSpeed = 6f;
    public float bobAmount = 0.05f;
    public Transform cameraPivot; // For rotation
    public Transform cameraBob;   // For bobbing

    private CharacterController controller;
    private Vector3 velocity;
    private float xRotation = 0f;
    private float stepTimer = 0f;
    private float bobTimer = 0f;

    private bool isCrouching = false;

    private Vector3 originalCamLocalPos;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        //Cursor.lockState = CursorLockMode.Locked;
        //originalCamLocalPos = cameraHolder.localPosition;
        originalCamLocalPos = cameraBob.localPosition;
        Time.timeScale = 1;

    }

    void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        HandleMouseLook(); // only on PC
#endif

        ApplyGravity();
        HandleCrouch();
        HandleMovement();

    }


    private void HandleMovement()
    {
        //Debug.Log($"Grounded: {controller.isGrounded}, isMoving: {isMoving}");  

        float moveX = SimpleInput.GetAxis("Horizontal");
        float moveZ = SimpleInput.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;

        bool isRunning = SimpleInput.GetButton("Sprint") && !isCrouching;
        float currentSpeed = isCrouching ? crouchSpeed : (isRunning ? runSpeed : walkSpeed);

        controller.Move(move * currentSpeed * Time.deltaTime);

        bool isMoving = move.sqrMagnitude > 0.01f && controller.velocity.magnitude > 0.01f;
     //   Debug.Log($"isMoving: {isMoving}, Velocity: {controller.velocity.magnitude}, isGrounded: {controller.isGrounded}");


        HandleFootsteps(isMoving);
        HandleHeadBobbing(isMoving);
    }

    private void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -75f, 75f);

        cameraHolder.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    private void HandleCrouch()
    {
        if (Input.GetKeyDown(crouchKey))
            isCrouching = !isCrouching;

        float targetHeight = isCrouching ? crouchingHeight : standingHeight;
        controller.height = Mathf.Lerp(controller.height, targetHeight, Time.deltaTime * 8f);

        float camTargetY = isCrouching ? crouchCamY : standCamY;
        Vector3 camPos = cameraHolder.localPosition;
        camPos.y = Mathf.Lerp(camPos.y, camTargetY, Time.deltaTime * 8f);
        cameraHolder.localPosition = camPos;
    }

    private void ApplyGravity()
    {
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        if (Input.GetButtonDown("Jump") && controller.isGrounded && !isCrouching)
        {
            velocity.y = jumpForce;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void HandleFootsteps(bool isMoving)
    {
        if (!isMoving)
        {
            stepTimer = 0f;
            return;
        }

        stepTimer += Time.deltaTime;
        if (stepTimer >= stepInterval)
        {
            Debug.Log("Calling PlayFootstep()");
            PlayFootstep();
            stepTimer = 0f;
        }
    }


    void PlayFootstep()
    {
        Debug.Log("Trying to play footstep");

        if (footstepClips.Length == 0 || footstepSource == null)
        {
            Debug.LogWarning("Footstep source or clips missing!");
            return;
        }

        int index = Random.Range(0, footstepClips.Length);
        footstepSource.PlayOneShot(footstepClips[index]);
    }


    private void HandleHeadBobbing(bool isMoving)
    {
        if (!isMoving || !controller.isGrounded)
        {
            bobTimer = 0;
            cameraBob.localPosition = Vector3.Lerp(cameraBob.localPosition, originalCamLocalPos, Time.deltaTime * bobSpeed);
            return;
        }

        bobTimer += Time.deltaTime * bobSpeed;
        float bobX = Mathf.Cos(bobTimer) * bobAmount;
        float bobY = Mathf.Abs(Mathf.Sin(bobTimer)) * bobAmount;

        cameraBob.localPosition = originalCamLocalPos + new Vector3(bobX, bobY, 0f);
    }

}
