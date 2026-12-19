using System.Collections;
using UnityEngine;
using UnityEngine.U2D;

public class Cloud : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private float disappearTime = 2f;
    [SerializeField] AudioSource cloudSound;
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
        if (collision.gameObject.GetComponent<PlayerRespawn>())
        {
           StartCoroutine(Disappear());
        }   
    }

    private IEnumerator Disappear()
    {
        float timer = 0f;
        Color color = sprite.color;

        while (timer < disappearTime)
        {
            float speed = Mathf.Lerp(5f, 20f, timer / disappearTime);

            color.a = Mathf.Lerp(0.2f, 1f,(Mathf.Sin(timer * speed) + 1f) / 2f);

            sprite.color = color;

            timer += Time.deltaTime;
            yield return null;
        }

        sprite.enabled = false;
        GetComponent<Collider2D>().enabled = false;
        cloudSound.Play();

        StartCoroutine(Respawn());
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(3f);

        Color color = sprite.color;
        color.a = 1f;
        sprite.color = color;

        sprite.enabled = true;
        GetComponent<Collider2D>().enabled = true;
    }
}
