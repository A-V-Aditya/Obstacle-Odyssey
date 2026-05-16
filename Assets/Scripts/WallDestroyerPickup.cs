using UnityEngine;

public class WallDestroyerPickup : MonoBehaviour
{
    private PlayerController playerControllerScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerControllerScript.wallDestroyerCount += 5;
            Destroy(gameObject);
        }
    }
}
