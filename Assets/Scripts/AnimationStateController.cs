using UnityEngine;
using System.Collections;
using TMPro;

public class AnimationStateController : MonoBehaviour
{
    private PlayerController playerControllerScript;
    private Animator animatorScript;
    public GameObject playerWeaponPrefab;
    public GameObject wallDestroyerPrefab;
    private int isRunningHash;
    private int isFiringHash;
    private bool hasFired = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
        animatorScript = GetComponent<Animator>();
        isRunningHash = Animator.StringToHash("Is_Running");
        isFiringHash = Animator.StringToHash("Is_Firing");
    }

    // Update is called once per frame
    void Update()
    {
        bool isRunning = animatorScript.GetBool(isRunningHash);
        bool forwardPressed = Input.GetKey(KeyCode.RightArrow);
        bool backwardPressed = Input.GetKey(KeyCode.LeftArrow);
        bool firePressed = Input.GetKeyDown(KeyCode.LeftShift);
        bool destroyerPressed = Input.GetKeyDown(KeyCode.RightShift);

        // Handle running animation
        if (!isRunning && (forwardPressed || backwardPressed))
        {
            animatorScript.SetBool(isRunningHash, true);
        }
        else if (isRunning && !forwardPressed && !backwardPressed)
        {
            animatorScript.SetBool(isRunningHash, false);
        }

        // Handle firing animation and action
        if (!isRunning && firePressed && !hasFired)
        {
            hasFired = true;
            animatorScript.SetBool(isFiringHash, true);
            StartCoroutine(Fire(1));
        }
        else if (!isRunning && destroyerPressed && playerControllerScript.wallDestroyerCount > 0)
        {
            animatorScript.SetBool(isFiringHash, true);
            StartCoroutine(Fire(2));
            playerControllerScript.wallDestroyerCount--;
            if (playerControllerScript.wallDestroyerCount < 0)
            {
                playerControllerScript.wallDestroyerCount = 0;
            }
        }
        else
        {
            animatorScript.SetBool(isFiringHash, false);
        }
    }

    IEnumerator Fire(int val)
    {
        yield return new WaitForSeconds(0.5f);
        if(val==1)
        {
            Instantiate(playerWeaponPrefab, transform.position + new Vector3(0, 1.5f, 0), playerWeaponPrefab.transform.rotation);
            hasFired = false;
        }
        else
        {
            Instantiate(wallDestroyerPrefab, transform.position + new Vector3(0, 1.5f, 0), wallDestroyerPrefab.transform.rotation);
        }
    }
}
