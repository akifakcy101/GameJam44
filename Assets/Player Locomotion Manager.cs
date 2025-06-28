using UnityEngine;

public class PlayerLocomotionManager : MonoBehaviour
{
    [Header("Character Controller")]
    private CharacterController characterController;

    [Header("Movement Values")]
    private Vector3 movementVectorY;
    private Vector3 movementVectorX;
    [SerializeField] private float movementSpeedMultiplier;

    [Header("Rotation Values")]
    private float mouseDeltaX;
    private float mouseDeltaY;
    private float xRotation;
    [SerializeField] private float rotationSpeedMultiplier;
    [SerializeField] private Transform pivotTransform;


    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }
    private void Update()
    {
        HandleAllLocomotion();
    }

    private void HandleAllLocomotion()
    {
        HandleMovement();
        HandleRotation();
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

}
