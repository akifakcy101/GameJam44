using UnityEngine;

public class CameraLean : MonoBehaviour
{

    [SerializeField] private float leanStrenght;
    private void LateUpdate()
    {
        Vector3 leanAxis = Vector3.Cross(PlayerLocomotionManager.instance.GetTheMovementInputs(), transform.up);

        transform.localRotation = Quaternion.identity;

        transform.rotation = Quaternion.AngleAxis(-PlayerLocomotionManager.instance.GetTheMovementInputs().magnitude * leanStrenght,leanAxis) * transform.rotation;
    }
}
