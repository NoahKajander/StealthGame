using UnityEditor;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    
    [Header("Detection")]
    public float detectionRange = 8f;
    
    [Header("Movement")]
    public float moveSpeed = 3f;
    public float rotationSpeed = 10f;

    [Header("Flashlight")]
    public Transform flashlight;
    public float coneAngle = 60f;
    public float rayCount = 15f;

    private bool playerDetected = false;

    private void Update()
    {
        DetectPlayer();

        if (playerDetected)
        {
            ChasePlayer();
            Debug.Log("Player detected");
        }
    }

    void DetectPlayer()
    {
        PlayerVisibility visibility = player.GetComponent<PlayerVisibility>();
        
        float distance = Vector2.Distance(transform.position, player.position);

        bool inLight = visibility.inLight && distance <= detectionRange;
        bool inCone = IsPlayerInFlashlightCone();
        
        if (inLight || inCone)
        {
            playerDetected = true;
            return;
        }
        Debug.Log("Player not detected");
        playerDetected = false;
    }

    void ChasePlayer()
    {
        Vector2 oldPosition = transform.position;

        Vector2 newPosition = Vector2.MoveTowards(
            transform.position,
            player.position,
            moveSpeed * Time.deltaTime
        );

        // Movement direction = what we use for rotation
        Vector2 moveDir = (newPosition - oldPosition).normalized;

        transform.position = newPosition;

        RotateTowardsMovement(moveDir);
    }

    void RotateTowardsMovement(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.001f)
            return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Quaternion targetRot = Quaternion.Euler(0, 0, angle - 90f);

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            targetRot,
            rotationSpeed * Time.deltaTime
        );
    }

    bool IsPlayerInFlashlightCone()
    {
        Vector2 origin = flashlight.position;
        Vector2 forward = flashlight.up;

        float step = coneAngle / rayCount;

        for (int i = 0; i <= rayCount; i++)
        {
            float angle = -coneAngle / 2 + step * i;

            Vector2 dir = Quaternion.Euler(0, 0, angle) * forward;

            RaycastHit2D hit = Physics2D.Raycast(origin, dir, detectionRange);

            if (hit.collider != null && hit.collider.CompareTag("Player"))
            {
                Debug.DrawRay(origin, dir * detectionRange, Color.red);
                return true;
            }
            Debug.DrawRay(origin, dir * detectionRange, Color.yellow);
        }
        Debug.Log("Player not hit by raycast");
        return false;
    }
}
