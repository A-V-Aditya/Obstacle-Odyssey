using System.Collections;
using UnityEngine;

public class EnemyWeapon : MonoBehaviour
{
    [SerializeField] private float speed = 20.0f;

    void Start()
    {
        // No need to handle enemyScript or rotation logic here anymore
    }

    void Update()
    {
        // Move the weapon forward
        transform.Translate(Vector3.forward * Time.deltaTime * speed);

        // Destroy the weapon after it has been on screen for 5 seconds
        StartCoroutine(OnScreenTime());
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
