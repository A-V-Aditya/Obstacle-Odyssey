using System.Collections;
using UnityEngine;
using TMPro;

public class Enemy : MonoBehaviour
{
    private PlayerController playerControllerScript;
    private Boss bossScript;
    private Animator animatorScript;
    private Rigidbody enemyRb;
    private Animator playerAnim;
    private AudioSource enemyAudio;
    public AudioClip shotSound;
    private Coroutine fireCoroutine;
    public GameObject enemyWeaponPrefab;
    private int enemyHealth = 50;
    private int isFiringHash;
    private Quaternion leftFire = Quaternion.Euler(0, -90, 0);
    private Quaternion rightFire = Quaternion.Euler(0, 90, 0);
    private Quaternion currentRotation;
    public bool isNear = false;
    public bool isAlive = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
        bossScript = GameObject.Find("Boss").GetComponent<Boss>();
        animatorScript = GetComponent<Animator>();
        enemyRb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        enemyAudio = GetComponent<AudioSource>();
        isFiringHash = Animator.StringToHash("Is_Firing");
        InvokeRepeating("CalculatePosition", 1.0f, 0.5f); // Check position more frequently
    }

    // Update is called once per frame
    void Update()
    {
        if (playerControllerScript.transform.position.x <= transform.position.x)
        {
            transform.rotation = Quaternion.Euler(0, -90, 0);
            currentRotation = leftFire;
        }
        else if (playerControllerScript.transform.position.x >= transform.position.x)
        {
            transform.rotation = Quaternion.Euler(0, 90, 0);
            currentRotation = rightFire;
        }

        if (!playerControllerScript.isAlive)
        {
            animatorScript.SetBool(isFiringHash, false);
            if (fireCoroutine != null)
            {
                StopCoroutine(fireCoroutine);
            }
            return; // Exit Update if the player is not alive
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("PlayerWeapon"))
        {
            enemyHealth -= 10;
            enemyAudio.PlayOneShot(shotSound, 1.0f);

            if (enemyHealth <= 0)
            {
                playerAnim.SetBool("Death_b", true);
                playerAnim.SetInteger("DeathType_int", 2);
                isAlive = false;
                if (fireCoroutine != null)
                {
                    StopCoroutine(fireCoroutine);
                }
                isNear = false;
                StartCoroutine(Wait());
            }
        }
    }

    private void CalculatePosition()
    {
        if (Vector3.Distance(transform.position, playerControllerScript.transform.position) < 23)
        {
            if (!isNear)
            {
                isNear = true;
                playerControllerScript.rightBound = bossScript.transform.position.x + 5;
                fireCoroutine = StartCoroutine(HoldFire());
            }
        }
        else
        {
            if (isNear)
            {
                isNear = false;

                if (fireCoroutine != null)
                {
                    StopCoroutine(fireCoroutine);
                    animatorScript.SetBool(isFiringHash, false);
                }
            }
        }
    }

    IEnumerator HoldFire()
    {
        while (isNear && isAlive && playerControllerScript.isAlive)
        {
            yield return new WaitForSeconds(1.25f);
            animatorScript.SetBool(isFiringHash, true);
            Instantiate(enemyWeaponPrefab, transform.position + new Vector3(0, 1.5f, 0), currentRotation);
        }
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(1.5f);
        Destroy(gameObject);
    }
}
