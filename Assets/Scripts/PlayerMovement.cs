using Fusion;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class PlayerMovement : NetworkBehaviour
{
    [SerializeField] private float speed = 2f;

    private Vector3 velocity;
    private bool jumpPressed;
    private CharacterController characterController;
    [SerializeField] private float JumpForce = 5f;
    [SerializeField] private float GravityValue = -9.81f;
    public Camera Camera;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            jumpPressed = true;
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (characterController.isGrounded)
        {
            velocity = new Vector3(0, -1, 0);
        }


        Quaternion cameraRotationY = Quaternion.Euler(0, Camera.transform.rotation.eulerAngles.y, 0);
        Vector3 move = cameraRotationY * new Vector3(Keyboard.current.dKey.ReadValue() - Keyboard.current.aKey.ReadValue(), 0, Keyboard.current.wKey.ReadValue() - Keyboard.current.sKey.ReadValue()) * Runner.DeltaTime * speed;


        velocity.y += GravityValue * Runner.DeltaTime;
        if (jumpPressed && characterController.isGrounded)
        {
            velocity.y += JumpForce;
        }


        characterController.Move(move + velocity * Runner.DeltaTime);

        if (move != Vector3.zero)
        {
            gameObject.transform.forward = move;
        }

        jumpPressed = false;
    }


    public override void Spawned()
    {
        if (HasStateAuthority == false)
            return;

        Camera = Camera.main;
        Camera.GetComponent<FirstPersonCamera>().Target = transform;
    }

}
