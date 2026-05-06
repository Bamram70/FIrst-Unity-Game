using UnityEngine;
using UnityEngine.InputSystem; // <- important

public class PlayerLookAtMouse : MonoBehaviour
{
    public Camera cam;
    public float rotationSpeed = 15f;

    void Update()
    {
        if (cam == null) return;
        if (Mouse.current == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePos);

        // Raycast against the world instead of a Plane
        if (Physics.Raycast(ray, out RaycastHit hitInfo, 1000f))
        {
            Vector3 targetPoint = hitInfo.point;

            Vector3 direction = targetPoint - transform.position;
            direction.y = 0f; // keep rotation flat

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );
            }
        }
    }
}
