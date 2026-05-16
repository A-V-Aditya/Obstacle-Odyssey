using UnityEngine;
using System.Collections;

public class Health : MonoBehaviour
{
    private PlayerController playerControllerScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControllerScript=GameObject.Find("Player").GetComponent<PlayerController>(); ;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (playerControllerScript.playerHealth != 0)
            {
                playerControllerScript.playerHealth = 100;
            }

            Destroy(gameObject);
        }
    }
}
