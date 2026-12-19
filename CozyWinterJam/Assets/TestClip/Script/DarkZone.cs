using System.Collections;
using UnityEngine;

public class DarkZone : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] CanClip canClip;
    [SerializeField] private AudioSource darknessSound;

    void Update()
    {
        if (canClip.IsActivate == true)
        {
            Open();
        }
    }

    public void Open()
    {
        StartCoroutine(Fade());
    }

    private IEnumerator Fade()
    {
        GetComponent<Collider2D>().enabled = false;
        float timer = 0f;
        Color color = sprite.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            color.a = Mathf.Lerp(
                1f, 0f, timer / fadeDuration);

            sprite.color = color;
            darknessSound.Play();

            yield return null;
        }

        gameObject.SetActive(false);

    }
}

