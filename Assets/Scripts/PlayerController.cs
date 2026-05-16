using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    private Enemy enemyScript;
    private Boss bossScript;
    private Animator playerAnim;
    private Rigidbody playerRb;
    private AudioSource playerAudio;
    private AudioSource altAudio;
    public TextMeshProUGUI playerHealthText;
    public TextMeshProUGUI winText;
    public TextMeshProUGUI loseText;
    public AudioClip jumpSound;
    public AudioClip shotSound;
    [SerializeField] private float speed = 15.0f;
    [SerializeField] private bool isOnGround = true;
    [SerializeField] private float jumpForce = 650.0f;
    [SerializeField] private float gravityModifier = 1.0f;
    private float horizontalInput;
    private float leftBound = 1.5f;
    private float yRotation = 90.0f;
    public int wallDestroyerCount = 0;
    public int playerHealth = 100;
    public float rightBound;
    public bool isAlive = true;
    public bool canMove = true;
    public bool gameOver = false;
    public bool isOnTop = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        enemyScript = GameObject.Find("Enemy").GetComponent<Enemy>();
        bossScript = GameObject.Find("Boss").GetComponent<Boss>();
        playerAudio = GetComponent<AudioSource>();
        altAudio = GetComponent<AudioSource>();
        rightBound = bossScript.transform.position.x - 1.5f;
        Physics.gravity *= gravityModifier;
    }

    // Update is called once per frame
    void Update()
    {
        playerHealthText.SetText("Health: " + playerHealth);

        horizontalInput = Input.GetAxis("Horizontal");

        if (canMove)
        {
            MovePlayer();
        }

        if (playerHealth <= 0)
        {
            playerHealthText.SetText("Health: " + 0);
            loseText.SetText("YOU LOSE");
        }
        else if (bossScript.bossHealth<=0)
        {
            winText.SetText("LEVEL COMPLETE");
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Road"))
        {
            isOnGround = true;
        }

        if (collision.gameObject.CompareTag("Cube"))
        {
            isOnTop = true;
            isOnGround = true;
        }
        else
        {
            isOnTop = false;
        }

        if (collision.gameObject.CompareTag("Spike"))
        {
            playerHealth = 0;
        }

        if (collision.gameObject.CompareTag("EnemyWeapon"))
        {
            playerHealth -= 2;
            altAudio.PlayOneShot(shotSound, 1.0f);
        }
        else if(collision.gameObject.CompareTag("BossWeapon1"))
        {
            playerHealth -= 10;
            altAudio.PlayOneShot(shotSound, 1.0f);
        }
        else if (collision.gameObject.CompareTag("BossWeapon2"))
        {
            playerHealth -= 5;
            altAudio.PlayOneShot(shotSound, 1.0f);
        }

        if (playerHealth <= 0)
        {
            playerAnim.SetBool("Death_b", true);
            playerAnim.SetInteger("DeathType_int", 1);
            isAlive = false;
            StartCoroutine(Wait());
        }

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            isOnGround = true;
        }
    }

    public void MovePlayer()
    {
        if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Translate(Vector3.forward * Time.deltaTime * speed * horizontalInput);
            Quaternion newRotation = Quaternion.Euler(0, yRotation, 0);
            transform.rotation = newRotation;
        }
        else if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Translate(Vector3.back * Time.deltaTime * speed * horizontalInput);
            Quaternion newRotation = Quaternion.Euler(0, -yRotation, 0);
            transform.rotation = newRotation;
        }
       
        if (playerRb.transform.position.y < 4.0)
        {
            if (Input.GetKeyDown(KeyCode.Space) && isOnGround)
            {
                isOnGround = false;
                playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                playerAnim.SetTrigger("Jump_trig");
                playerAudio.PlayOneShot(jumpSound, 1.0f);
            }
        }

        if (Input.GetKeyDown(KeyCode.I))
        {
            SceneManager.LoadSceneAsync("MainMenu");
        }

        if (Input.GetKeyDown(KeyCode.O))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        if (transform.position.x < leftBound)
        {
            transform.position = new Vector3(leftBound, transform.position.y, transform.position.z);
        }

        if (transform.position.x > rightBound)
        {
            transform.position = new Vector3(rightBound, transform.position.y, transform.position.z);
        }
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(1.5f);
        Destroy(gameObject);
        gameOver = true;
        SceneManager.LoadSceneAsync("MainMenu");
    }
}
