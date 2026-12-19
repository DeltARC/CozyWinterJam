using System.Collections;
using UnityEngine;

public class DarkZone : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private CanClip[] canClip;
    [SerializeField] private AudioSource darknessSound;

    private bool isOpening;

    void Update()
    {
        if (isOpening) return;

        foreach (var clip in canClip)
        {
            if (clip.IsActivate == false)
            {
                return;
            }
        }

        isOpening = true;
        Open();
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

            color.a = Mathf.Lerp(1f, 0f, timer / fadeDuration);

            sprite.color = color;
            darknessSound.Play();

            yield return null;
        }

        gameObject.SetActive(false);

    }
}

