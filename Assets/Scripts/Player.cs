using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("组件")]
    private CharacterController characterController;

    [Header("移动设置")]
    public float moveSpeed = 5f;
    public float rotateSpeed = 10f;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        if (characterController == null)
            characterController = gameObject.AddComponent<CharacterController>();
    }

    private void Update()
    {

    }

    void FixedUpdate()
    {
        Vector3 moveDirection = InputManager.Instance.GetMovementInput();

        /*
        if (moveDirection.magnitude > .1f)
        {
            Vector3 cameraForward = Camera.main.transform.forward;
            cameraForward.y = 0;
            cameraForward.Normalize();
            Quaternion targetRotation = Quaternion.LookRotation(cameraForward, Vector3.up) * Quaternion.Euler(0, -90, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotateSpeed);

            Vector3 worldMoveDirection = transform.TransformDirection(moveDirection);
            characterController.Move(worldMoveDirection * moveSpeed * Time.deltaTime);
        }
        */

        if (moveDirection.magnitude > .1f)
        {
            Vector3 cameraForward = Camera.main.transform.forward;
            Vector3 cameraRight = Camera.main.transform.right;
            cameraForward.y = 0;
            cameraRight.y = 0;
            cameraForward.Normalize();
            cameraRight.Normalize();

            Vector3 worldMoveDirection = cameraForward * moveDirection.x + cameraRight * (-moveDirection.z);
            worldMoveDirection.Normalize();

            characterController.Move(worldMoveDirection * moveSpeed * Time.deltaTime);

            Quaternion targetRotation = Quaternion.LookRotation(worldMoveDirection, Vector3.up) * Quaternion.Euler(0, -90, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
        }
    }



}
