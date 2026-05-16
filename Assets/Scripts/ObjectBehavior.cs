using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class ObjectBehavior : MonoBehaviour
{
    private PlayerController playerControllerScript;
    private AudioSource explosionAudio;
    public AudioClip objectAudio;
    public ParticleSystem explosionParticle;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
        explosionAudio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (playerControllerScript.transform.position.x < transform.position.x)
            {
                playerControllerScript.canMove = false;
                playerControllerScript.transform.position -= new Vector3(1, 0, 0);
                playerControllerScript.canMove = true;
            }
            else if (playerControllerScript.transform.position.x > transform.position.x)
            {
                playerControllerScript.canMove = false;
                playerControllerScript.transform.position += new Vector3(1, 0, 0);
                playerControllerScript.canMove = true;
            }
        }

        if (collision.gameObject.CompareTag("WallDestroyer"))
        {
            explosionAudio.PlayOneShot(objectAudio, 1.0f);
            explosionParticle.Play();
            Destroy(gameObject);
        }
    }
}
