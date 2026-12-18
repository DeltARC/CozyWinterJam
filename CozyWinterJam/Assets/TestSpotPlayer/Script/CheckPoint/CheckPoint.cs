using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    [SerializeField] Material starMaterial;
    [SerializeField] private GameObject confetti;
    [SerializeField] AudioSource GiftSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Collision avec : " + collision.gameObject.name);
        if (collision.gameObject.GetComponent<PlayerRespawn>())
        {
            Debug.Log("Joueur détecté");
            GetComponent<SpriteRenderer>().material = starMaterial;
            if(confetti != null)
            {
                confetti.SetActive(true);
                GiftSound.Play();
                confetti = null;
            }
            

        }
    }
}
