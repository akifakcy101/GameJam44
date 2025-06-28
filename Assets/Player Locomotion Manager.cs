using System.Collections;
using UnityEngine;

public class PlayerLocomotionManager : MonoBehaviour
{
    [HideInInspector] public static PlayerLocomotionManager instance;

    [Header("Character Controller")]
    private CharacterController characterController;

    [Header("Movement Values")]
    [SerializeField] private float movementSpeedMultiplier;
    private Vector3 movementVectorY;
    private Vector3 movementVectorX;

    [Header("Rotation Values")]
    [SerializeField] private float rotationSpeedMultiplier;
    [SerializeField] private Transform pivotTransform;
    private float mouseDeltaX;
    private float mouseDeltaY;
    private float xRotation;

    [Header("Gravity")]
    [SerializeField] private float defaultGravityAmount;
    [SerializeField] private float peakJumpGravity;
    private float currentGravityAmount;
    private float timeExitFromGround = 1f;

    [Header("Jump Values")]
    [SerializeField] private float jumpDurationTillPeak;
    [SerializeField] private float jumpForce;
    private bool isInAir = false;

    
    

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        currentGravityAmount = defaultGravityAmount;

        if(instance == null )
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Update()
    {
        HandleAllLocomotion();
    }

    public Vector2 GetTheMovementInputs()
    {
        return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    }

    private void HandleAllLocomotion()
    {
        HandleMovement();
        HandleRotation();
        if(Input.GetKeyDown(KeyCode.Space) && !isInAir)
        {
            StartCoroutine(JumpCourotine());
        }
        IncreaseTimeExitFromTheGround();
        ApplyGravity(currentGravityAmount);

    }


    //HANDLE THE MOVEMENT 
    private void HandleMovement()
    {
        movementVectorY = transform.forward.normalized * movementSpeedMultiplier * Input.GetAxisRaw("Vertical") * Time.deltaTime;
        movementVectorX = transform.right.normalized * movementSpeedMultiplier * Input.GetAxisRaw("Horizontal") * Time.deltaTime;
        characterController.Move(movementVectorX);
        characterController.Move(movementVectorY);
    }


    //ROTATION AROUND X AND Y AXIS DUE TO MOUSE INPUT
    private void HandleRotation()
    {
        mouseDeltaY = Input.GetAxis("Mouse Y");
        mouseDeltaX = Input.GetAxis("Mouse X");

        xRotation -= mouseDeltaY * rotationSpeedMultiplier * Time.deltaTime;
        xRotation = Mathf.Clamp(xRotation, -90, 90);


        pivotTransform.localRotation = Quaternion.Euler(xRotation, 0, 0);
        transform.Rotate(Vector2.up, mouseDeltaX * rotationSpeedMultiplier * Time.deltaTime);
        
       
    }

    private void IncreaseTimeExitFromTheGround()
    {
        if(isInAir)
        {
            timeExitFromGround += Time.deltaTime;
        }
    }

    //ADD GRAVITY TO THE OBJECT
    private void ApplyGravity(float gravityAmount)
    {
        
        Vector3 gravity = new Vector3(0,-0.5f * gravityAmount * Mathf.Pow(timeExitFromGround,2), 0);
        characterController.Move(gravity * Time.deltaTime);
    }

    private IEnumerator JumpCourotine()
    {
        isInAir = true;
        currentGravityAmount = 0;

        float timer = 0;

        Vector3 jumpVector = new Vector3(0, jumpForce, 0);

        while(timer < jumpDurationTillPeak && Input.GetKey(KeyCode.Space))
        {
            characterController.Move(jumpVector);
            timer += Time.deltaTime;
            yield return null;
        }

        currentGravityAmount = peakJumpGravity;
        
        StopCoroutine(JumpCourotine());
    }

    private void EndJump()
    {
        isInAir = false;
        currentGravityAmount = defaultGravityAmount;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Jumpable"))
        {
            EndJump();
            timeExitFromGround = 1;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Jumpable"))
        {
            isInAir = true;
        }
    }

}
