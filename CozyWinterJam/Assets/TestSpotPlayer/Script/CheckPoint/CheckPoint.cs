using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    [SerializeField] Material starMaterial;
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
        if (collision.gameObject.GetComponent<PlayerMovement>())
        {
            GetComponent<SpriteRenderer>().color = Color.green;
            GetComponent<SpriteRenderer>().material = starMaterial;
        }
    }
}
