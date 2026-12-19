using System.Collections;
using UnityEngine;

public class DarkZone : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] CanClip canClip;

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
        float timer = 0f;
        Color color = sprite.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            color.a = Mathf.Lerp(
                1f, 0f, timer / fadeDuration);

            sprite.color = color;

            yield return null;
        }

        gameObject.SetActive(false);
    }
}

