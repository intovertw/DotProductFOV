using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    float moveSpeed = 125f;
    Rigidbody rb;
    Vector3 moveDirection;

    public InputAction playerActions;

    private void OnEnable()
    {
        playerActions.Enable();
    }
    private void OnDisable()
    {
        playerActions.Disable();
    }

    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
    }

    private void Update()
    {
        moveDirection = playerActions.ReadValue<Vector3>();

        //Debug.Log(moveDirection);
    }

    void FixedUpdate()
    {
        rb.AddForce(moveDirection * moveSpeed);
    }
}
