using System.Collections;
using UnityEngine;
using UnityEngine.U2D;

public class Cloud : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private float disappearTime = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerMovement>())
        {
           StartCoroutine(Disappear());
        }
    }

    private IEnumerator Disappear()
    {
        float timer = 0f;

        while (timer < disappearTime)
        {
            float interval = Mathf.Lerp(0.3f, 0.1f, timer / disappearTime);

            sprite.enabled = !sprite.enabled;

            yield return new WaitForSeconds(interval);

            timer += interval;
        }

        sprite.enabled = false;
        GetComponent<Collider2D>().enabled = false;
        StartCoroutine(Respawn());
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(3f);
        sprite.enabled = true;
        GetComponent<Collider2D>().enabled = true;
        gameObject.SetActive(true);
    }
}
