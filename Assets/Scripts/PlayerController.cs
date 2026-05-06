using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Tooltip("Movement speed of character")]
    public float speed = 5.0f;
    public Camera cam;
    private Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) Debug.LogWarning("PlayerController needs a Rigidbody.");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float vertical = 0f;
        float horizontal = 0f;

        //Move forwards and backward
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) vertical = 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) vertical = -1f;

        //Strafe left and right
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontal = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontal = 1f;

        // Camera-yaw-relative movement
        float yaw = cam.transform.eulerAngles.y;

        Vector3 camForward = new Vector3(
            Mathf.Sin(yaw * Mathf.Deg2Rad),
            0f,
            Mathf.Cos(yaw * Mathf.Deg2Rad)
        );

        Vector3 camRight = new Vector3(
            Mathf.Sin((yaw + 90f) * Mathf.Deg2Rad),
            0f,
            Mathf.Cos((yaw + 90f) * Mathf.Deg2Rad)
        );

        Vector3 move = (camForward * vertical + camRight * horizontal);
        move = move.normalized * speed * Time.fixedDeltaTime;

        rb.MovePosition(rb.position + move);
    }
}
