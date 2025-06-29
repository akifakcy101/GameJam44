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

    [Header("Slide Values")]
    [SerializeField] private float flatPlaneFriction;
    private float AccelerattionFriction = 0f;
    [SerializeField] private float DeaccelerationFriction;
    private float currentFriction;
    //1.Normal vektörüne dahil olmayan vektörü bul
    //2.Normal vektörüne dahil olmayaný karþýlaþtýrma vektörü olarak baz al
    //3.forward vektörünün karþýlaþtýrma vektörü olan tarafýný al
    //4.aralarýndaki dot 0 dan büyükse karakter eðimden aþaðý bakýyordur küçükse eðimden yukarý bakýyordur
    
    //Yatay Eðimde Sürtünme mgCosa * Sürtünme Sabiti
    //Kazanýlacak Ývme ise mgSina 
    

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

        isInAir = true;
        currentGravityAmount = 0;

        float timer = 0;

        Vector3 jumpVector = new Vector3(0, jumpForce, 0);

        while(timer < jumpDurationTillPeak && Input.GetKey(KeyCode.Space))
        {
            characterController.Move(jumpVector + force);
            timer += Time.deltaTime;
            yield return null;
        }

        currentGravityAmount = peakJumpGravity;
        
        StopCoroutine(JumpCourotine());
    }

    //WHEN THE JUMP ENDS THIS FUNCTION WILL WORK
    private void EndJump()
    {
        isInAir = false;
        currentGravityAmount = defaultGravityAmount;
    }


    private void CalculateTheFriction()
    {
        RaycastHit hit;
        if(Physics.Raycast(transform.position,-transform.up,out hit,10))
        {
            Vector3 unusedVectorDir = Vector3.Cross(new Vector3(hit.normal.x, 0, hit.normal.z), new Vector3(0, hit.normal.y, 0));
            Vector3 compareDir = Vector3.Dot(Vector3.forward, unusedVectorDir) == 1 || Vector3.Dot(Vector3.forward, unusedVectorDir) == -1 ? new Vector3(0,0,transform.forward.z) : new Vector3(transform.forward.x,0,0);
            float slopeCos = Vector3.Dot(new Vector3(hit.normal.x, 0, hit.normal.z), compareDir);
        }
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
