using System.Collections;
using UnityEngine;

public class PnjDetect : MonoBehaviour
{
    [SerializeField] public GameObject message;
    public bool playerDetected = false;
    [SerializeField] private GameObject player;
    [SerializeField] private PlayerRespawn playerRespawn;
    [SerializeField] private AudioSource surprise;
    [SerializeField] private Animator animator;
    [SerializeField]
     private SpriteRenderer PnjSprite;
    bool Reloaded = true;   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PnjDetectPlayer()
    { 
        if(Reloaded == true)
        {
            if (player.transform.position.x - transform.position.x < 0)
            {
                PnjSprite.flipX = true;
            }
            else
                        
            {
                PnjSprite.flipX = false;
            }
                        

            playerDetected = true;
            message.SetActive(true);
            surprise.Play();
            playerRespawn.Respawn();
            Reloaded = false;
            StartCoroutine(Reload());
            animator.SetBool("Spotted", true);
        }
    }

    IEnumerator Reload()
    {
        yield return new WaitForSeconds(2f);
        
        Reloaded = true;
        animator.SetBool("Spotted", false);
    }
}
