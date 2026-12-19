using System.Collections;
using UnityEngine;

public class PereNoelMove : MonoBehaviour
{
    int speed = 10;
    [SerializeField] GameObject gift;
    [SerializeField] AudioSource pereNoel;
    private Vector2 direction = Vector2.right;
    bool HOHOHO = true;
    GameObject newGift;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Stop());
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);

    }

    IEnumerator Stop()
    {
        yield return new WaitForSeconds(1.55f);

        direction = Vector2.up;

        StartCoroutine(Gifts());
    }

    IEnumerator Gifts()
    {
       yield return new WaitForSeconds(0.25f);
        
        newGift = Instantiate(gift, new Vector2(transform.position.x, transform.position.y - 1), Quaternion.identity);
        if(HOHOHO == true)
        {
            pereNoel.Play();
            HOHOHO = false;
        }

        StartCoroutine(DestroyGifts());

    }

    IEnumerator DestroyGifts()
    {
        yield return new WaitForSeconds(1.25f);

        Destroy(newGift);


    }
}
