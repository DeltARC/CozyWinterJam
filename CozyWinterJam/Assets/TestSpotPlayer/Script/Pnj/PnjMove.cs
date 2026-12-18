using UnityEngine;

public class PnjMove : MonoBehaviour
{
    [SerializeField] int speed = 2;
    bool right = true;
    [SerializeField] PnjDetect pnjDetect;
    [SerializeField] SpriteRenderer PNJsprite;


    // Update is called once per frame
    void Update()
    {
        if (right == true && pnjDetect.playerDetected == false)
        {
            PNJsprite.flipX = false;
            TranslateRight();
        }
        else if (right == false && pnjDetect.playerDetected == false)
        {
            PNJsprite.flipX = true;
            TranslateLeft();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.GetComponent<TriggerPnj>())
        {
            right = !right;

        }
    }

    void TranslateRight()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);
        
    }
    void TranslateLeft()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime);

    }
}
