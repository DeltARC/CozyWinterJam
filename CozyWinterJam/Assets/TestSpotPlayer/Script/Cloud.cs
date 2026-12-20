using System.Collections;
using UnityEngine;
using UnityEngine.U2D;

public class Cloud : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private float disappearTime = 2f;
    [SerializeField] AudioSource cloudSound;
    [SerializeField] float duration = 0.3f;
    [SerializeField] float squash = 0.25f;
    private Vector3 initialScale;
    private bool isAnimating;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialScale = transform.localScale;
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

        if (collision.gameObject.GetComponentInParent<PlayerMovements>()
            && collision.GetContact(0).normal.y < -0.5f
            && !isAnimating)
        {
            StartCoroutine(CloudAnimation());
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

    IEnumerator CloudAnimation()
    {
        isAnimating = true;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;

            float t = Mathf.Clamp01(time / duration);
            float effect = Mathf.Sin(t * Mathf.PI) * squash;

            transform.localScale = new Vector3(
                initialScale.x * (1 + effect),
                initialScale.y * (1 - effect),
                initialScale.z
            );

            yield return null;
        }

        transform.localScale = initialScale;
        isAnimating = false;
    }
}
