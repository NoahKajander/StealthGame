using UnityEngine;

public class LightDetection : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D lightCollision)
    {
        Debug.Log("Enter light" + lightCollision);
        if (lightCollision.CompareTag("Player"))
        {
            lightCollision.GetComponent<PlayerVisibility>().inLight = true;
            Debug.Log("Player in light");
        }
        
    }

    private void OnTriggerExit2D(Collider2D lightCollision)
    {
        if (lightCollision.CompareTag("Player"))
        {
            lightCollision.GetComponent<PlayerVisibility>().inLight = false;
            Debug.Log("Player not in light");
        }
    }
}
