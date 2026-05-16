using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class Boss : MonoBehaviour
{
    private PlayerController playerControllerScript;
    private Animator animatorScript;
    private Rigidbody bossRb;
    private Animator playerAnim;
    private AudioSource bossAudio;
    public AudioClip shotSound;
    public TextMeshProUGUI bossHealthText;
    public List<GameObject> bossWeapons;
    private Coroutine fireCoroutine;
    private int isFiringHash;
    private int index;
    private Quaternion leftFire = Quaternion.Euler(0, -90, 0);
    private Quaternion rightFire = Quaternion.Euler(0, 90, 0);
    private Quaternion currentRotation;
    public int bossHealth = 100;
    public bool levelOver = false;
    public bool isNear = false;
    public bool isAlive = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
        animatorScript = GetComponent<Animator>();
        bossRb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        bossAudio = GetComponent<AudioSource>();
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

        bossHealthText.SetText("Boss Health: " + bossHealth);

        if (!playerControllerScript.isAlive)
        {
            animatorScript.SetBool(isFiringHash, false);
            if (fireCoroutine != null)
            {
                StopCoroutine(fireCoroutine);
            }
            return; // Exit Update if the player is not alive
        }

        if (bossHealth <= 0)
        {
            bossHealthText.SetText("Boss Health: " + 0);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("PlayerWeapon"))
        {
            bossHealth -= 10;
            bossAudio.PlayOneShot(shotSound, 1.0f);

            if (bossHealth <= 0)
            {
                playerAnim.SetBool("Death_b", true);
                playerAnim.SetInteger("DeathType_int", 2);
                isAlive = false;
                levelOver = true;
                
                if (fireCoroutine != null)
                {
                    StopCoroutine(fireCoroutine);
                }
                
                isNear = false;
                unlockNewLevel();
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

    private void unlockNewLevel()
    {
        if (SceneManager.GetActiveScene().buildIndex >= PlayerPrefs.GetInt("reachedIndex"))
        {
            PlayerPrefs.SetInt("reachedIndex", SceneManager.GetActiveScene().buildIndex + 1);
            PlayerPrefs.SetInt("unlockedLevel", PlayerPrefs.GetInt("unlockedLevel", 1) + 1);
            PlayerPrefs.Save();
        }

    }

    IEnumerator HoldFire()
    {
        while (isNear && isAlive && playerControllerScript.isAlive)
        {
            yield return new WaitForSeconds(1.25f);
            animatorScript.SetBool(isFiringHash, true);
            index = Random.Range(0, bossWeapons.Count);
            Instantiate(bossWeapons[index], transform.position + new Vector3(0, 1.5f, 0), bossWeapons[index].transform.rotation);
        }
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(1.5f);
        Destroy(gameObject);
        SceneManager.LoadSceneAsync("MainMenu");
    }
}
