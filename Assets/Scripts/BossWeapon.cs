using UnityEngine;
using System.Collections;

public class BossWeapon : MonoBehaviour
{
    private PlayerController playerControllerScript;
    private Rigidbody bossWeaponRb;
    [SerializeField] private float speed = 20.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
        bossWeaponRb = GetComponent<Rigidbody>();
    }

    // FixedUpdate is called once per physics frame
    void FixedUpdate()
    {
        StartCoroutine(OnScreenTime());
        Vector3 direction = ((playerControllerScript.transform.position + new Vector3(0, 1.5f, 0)) - transform.position).normalized;
        bossWeaponRb.MovePosition(transform.position + direction * speed * Time.fixedDeltaTime);
    }

    IEnumerator OnScreenTime()
    {
        yield return new WaitForSeconds(5);
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }
}
