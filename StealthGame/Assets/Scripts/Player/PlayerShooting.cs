using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    private Camera cam;

    [SerializeField] private float shootDistance = 100f;
    [SerializeField] private LayerMask hitLayers;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mousePos = (Vector2)cam.ScreenToWorldPoint(Input.mousePosition);
        float angleRad = Mathf.Atan2(mousePos.y - transform.position.y, mousePos.x - transform.position.x);
        float angleDeg = (180 / Mathf.PI) * angleRad - 90; // Offset this by 90 degrees

        transform.rotation = Quaternion.Euler(0f, 0f, angleDeg);
        Debug.DrawLine(transform.position, mousePos, Color.white, Time.deltaTime);

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot(mousePos);
        }
    }

    void Shoot(Vector2 mousePos)
    {
        Vector2 origin = transform.position;
        Vector2 direction = (mousePos - origin).normalized;

        RaycastHit2D hit = Physics2D.Raycast(origin, direction, shootDistance, hitLayers);
        Debug.DrawRay(origin, direction * shootDistance, Color.red, 0.05f);
        if (hit.collider != null)
        {
            Debug.Log("Hit: " + hit.collider.name);
        }
    }
}
