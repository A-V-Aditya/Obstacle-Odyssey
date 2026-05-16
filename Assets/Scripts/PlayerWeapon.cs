using UnityEngine;
using System.Collections;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] private float speed = 20.0f;
    private PlayerController playerControllerScript;
    private bool hasLaunched = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
        StartCoroutine(OnScreenTime());
        
        if (playerControllerScript.transform.rotation.y <= transform.rotation.y && !hasLaunched)
        {
            transform.rotation = playerControllerScript.transform.rotation;
            hasLaunched = true;
        }
        else if(playerControllerScript.transform.rotation.y >= transform.rotation.y && !hasLaunched)
        {
            transform.rotation = playerControllerScript.transform.rotation;
            hasLaunched = true;
        }
    }
    
    IEnumerator OnScreenTime()
    {
        yield return new WaitForSeconds(5);
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Boss") || collision.gameObject.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }
}
