using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class Transition : MonoBehaviour
{
    [SerializeField] private RectTransform traineau;
    [SerializeField] private Image blackScreen;
    [SerializeField] private float duration = 1.5f;
    [SerializeField] private TwinklingStars twinklingStars;
    [SerializeField] AudioSource traineauSound;
    private bool isLevelTransitioning;

    private bool isTransitioning;

    void Start()
    {
        traineau.gameObject.SetActive(false);
        StartCoroutine(FadeIn());
        
    }

    public void NextLevel()
    {
        if (isTransitioning) return;

        isTransitioning = true;
        StartCoroutine(Transitionn());
    }

    IEnumerator Transitionn()
    {
        traineauSound.Play();
        traineau.gameObject.SetActive(true);

        float timer = 0f;
        Vector2 start = new Vector2(-1300f, 0f);
        Vector2 end = new Vector2(1300f, 0f);

        Color color = blackScreen.color;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / duration);

            traineau.anchoredPosition =
                Vector2.Lerp(start, end, t);

            color.a = t;
            blackScreen.color = color;

            yield return null;
        }
        int activeBuildIndex = SceneManager.GetActiveScene().buildIndex;
        int nextBuildIndex = activeBuildIndex + 1;

        if (activeBuildIndex < 0 || nextBuildIndex >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError($"Cannot load the next level: no build scene follows '{SceneManager.GetActiveScene().name}'.", this);
            isLevelTransitioning = false;
            yield break;
        }

        if (blackScreen == null)
        {
            Debug.LogError("Assign the black screen GameObject in the GetClip Inspector.", this);
            isLevelTransitioning = false;
            yield break;
        }

        yield return new WaitForSeconds(1f);
        twinklingStars.TwinklingStarsCount = 0;
        SceneManager.LoadScene(nextBuildIndex);
        isLevelTransitioning = false;

    }

    IEnumerator FadeIn()
    {
        float timer = 0f;
        Color color = blackScreen.color;

        color.a = 1f;
        blackScreen.color = color;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            color.a = Mathf.Lerp(1f, 0f, timer / duration);
            blackScreen.color = color;

            yield return null;
        }

        color.a = 0f;
        blackScreen.color = color;
    }
}
