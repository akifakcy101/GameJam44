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
    private bool isJumping = false;

    [Header("Coyote Jump")]
    [SerializeField] private float coyoteJumpDuration;
    private bool canCoyoteJump;
    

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

    //THIS FUNCTION SEND THE INPUT VALUES TO THE CAMERA SCRIPTS 
    public Vector2 GetTheMovementInputs()
    {
        return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    }


    //WE ARE GATHERING ALL LOCOMOTION FUNCTIONS HERE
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

    private void OnDrawGizmos()
    {
        Debug.DrawRay(transform.position,new Vector3(transform.forward.x,0,0), Color.black);
        Debug.DrawRay(transform.position, new Vector3(0, 0, transform.forward.z), Color.yellow);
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

    //WHEN OUT FEETS NOT TOUCHING THE GROUND TIMER WILL INCREASE AND APPLY THE SELECTED FORCE TO OUR PLAYER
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


    //CONTROL THE JUMP PHYSIC FROM THE BELOW COUROTINE
    private IEnumerator JumpCourotine(Vector3? additionalForce = null)
    {
        Vector3 force = additionalForce ?? Vector3.zero;

        canCoyoteJump = false;
        isInAir = true;
        currentGravityAmount = 0;

        float timer = 0;

        isJumping = true;
        Vector3 jumpVector = new Vector3(0, jumpForce, 0);

        while(timer < jumpDurationTillPeak && Input.GetKey(KeyCode.Space))
        {
            characterController.Move(jumpVector + force);
            timer += Time.deltaTime;
            yield return null;
        }

        isJumping = false;
        currentGravityAmount = peakJumpGravity;
        canCoyoteJump = true;
        StopCoroutine(JumpCourotine());
    }

    private IEnumerator CoyoteJump(Vector3? additionalForce = null)
    {
        Vector3 force = additionalForce ?? Vector3.zero;
        float timer = 0;
        while(timer < coyoteJumpDuration)
        {
            if(Input.GetKey(KeyCode.Space) && canCoyoteJump)
            {
                StartCoroutine(JumpCourotine(force));
                canCoyoteJump = false;
                StopCoroutine(CoyoteJump());
                yield break;
            }
            timer += Time.deltaTime;
            yield return null;
        }
    }

    //WHEN THE JUMP ENDS THIS FUNCTION WILL WORK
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
            
          if(!isJumping) StartCoroutine(CoyoteJump());
            isInAir = true;
        }
    }

}
