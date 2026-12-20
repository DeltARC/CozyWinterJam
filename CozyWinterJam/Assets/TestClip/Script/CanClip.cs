using UnityEngine;

public class CanClip : MonoBehaviour
{
    public bool IsActivate;
    [SerializeField] private GameObject Tuto;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<PlayerRespawn>())
        {
            Tuto.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerRespawn>())
        {
            Tuto.SetActive(false);
        }   
    }
}
