using UnityEngine;

public class cam : MonoBehaviour
{
    public float mouseSensitivity = 100f;
    public Transform playerBody;

    float xRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // Fareyi kilitle ve gizle
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // Aþaðý ve yukarý sýnýrlama

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f); // Kamera dikey döner
        playerBody.Rotate(Vector3.up * mouseX); // Karakter gövdesi yatay döner
    }
}
