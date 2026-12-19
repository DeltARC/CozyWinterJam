using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Story : MonoBehaviour
{
    [SerializeField] GameObject[] story;
    int i = 0;

    [SerializeField] AudioSource storySound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        story[i].SetActive(false);
        i++;
        story[i].SetActive(true);
        storySound.Play();
        StartCoroutine(Wait());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(3f);
        story[i].SetActive(false);
        i++;
        if (i < story.Length)
        {
            story[i].SetActive(true);
            storySound.Play();
            StartCoroutine(Wait());
        }
        else
        {
            SceneManager.LoadScene("Lvl_01");
        }
    }
}
