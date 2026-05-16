using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offset = new Vector3(8.0f, 4.0f, -15.0f);
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = offset;
        transform.position += player.transform.position;
    }
}
