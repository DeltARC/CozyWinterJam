using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class GetClip : MonoBehaviour
{
    [SerializeField] GameObject cable;
    public bool IHaveClip = false;
    [SerializeField] GameObject StreetLamp;
    [SerializeField] Sprite stars;
    [SerializeField] Material starMaterial;
    [SerializeField] List<GameObject> StreetRamp;
    private InputSystem_Actions inputActions;
    private GameObject currentObject;
    int rotationSpeed = 100;
    private GameObject startObject;
    [SerializeField] AudioSource clipSound;
    [SerializeField] AudioSource StarSound;
    [SerializeField] GameObject PereNoel;
    [SerializeField] private float maxCableLength = 10f;
    private float blinkTimer = 0f;
    [SerializeField] private TwinklingStars twinklingStars;
    [SerializeField] private UIManager uIManager;
    [SerializeField, Min(1)] private int twinklingStarsQuota = 5;
    [SerializeField] private GameObject blackScreen;
    private bool isLevelTransitioning;
    private bool warnedAboutMissingUIManager;

    [SerializeField] Transition canvas;


    private void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }
    void Start()
    {
        UpdateScoreUI();
    }

    // Update is called once per frame
    void Update()
    {
        if (IHaveClip && startObject != null)
        {
            float distance = Vector3.Distance(transform.position,startObject.transform.position);
            LineRenderer line = cable.GetComponent<LineRenderer>();


            if (distance > maxCableLength)
            {
                cable.SetActive(false);
                IHaveClip = false;
                startObject = null;
            }
        }
        cable.GetComponent<LineRenderer>().SetPosition(0, transform.position);

        if (IHaveClip && inputActions.Movement.Interact.WasPressedThisFrame())
            {
               if (currentObject != null && StreetRamp.Contains(currentObject) && currentObject != startObject)
                {
                    TurnOnStreetLamp();
                    currentObject.GetComponent<SpriteRenderer>().sprite = stars;
                    currentObject.GetComponent<SpriteRenderer>().material = starMaterial;
                    currentObject.GetComponent<CanClip>().IsActivate = true;
                    StreetRamp.Remove(currentObject.gameObject);
                    twinklingStars.TwinklingStarsCount++;
                    UpdateScoreUI();
                    if (twinklingStars.TwinklingStarsCount >= twinklingStarsQuota && !isLevelTransitioning)
                    {
                        isLevelTransitioning = true;
                        StartCoroutine(TransitionToNextLevel());
                    }
                    clipSound.Play();
                    StarSound.Play();
                    PereNoel.SetActive(true);

            }
                else if (currentObject != null)
            {
                    startObject = currentObject;
                    cable.SetActive(true);
                    cable.GetComponent<LineRenderer>().SetPosition(1, currentObject.transform.position);
                    clipSound.Play();
                }
            }
            else if (currentObject != null && inputActions.Movement.Interact.WasPressedThisFrame())
            {
                startObject = currentObject;
                cable.SetActive(true);
                cable.GetComponent<LineRenderer>().SetPosition(1, currentObject.transform.position);
                IHaveClip = true;
                clipSound.Play();
            }


    }

    private IEnumerator TransitionToNextLevel()
    {
        Debug.Log(canvas);
        canvas.NextLevel();
        canvas.NextLevel();
        yield return new WaitForSeconds(3f);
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

        blackScreen.SetActive(true);
        twinklingStars.TwinklingStarsCount = 0;
        UpdateScoreUI();

        yield return new WaitForSeconds(1f);

        SceneManager.LoadScene(nextBuildIndex);
    }

    private void UpdateScoreUI()
    {
        if (uIManager == null)
        {
            if (!warnedAboutMissingUIManager)
            {
                Debug.LogWarning("UIManager is not assigned; the score text will not be updated.", this);
                warnedAboutMissingUIManager = true;
            }

            return;
        }

        uIManager.UpdateScoreText(twinklingStars.TwinklingStarsCount);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<CanClip>())
        {
            if (collision.gameObject.GetComponent<CanClip>())
            {
                currentObject = collision.gameObject;
            }
            

        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<CanClip>())
        {
            if (collision.gameObject == currentObject)
            {
                currentObject = null;
            }

            
        }
    }

    void TurnOnStreetLamp()
    {
        StartCoroutine(TurnOnStreetLampCoroutine());
        IHaveClip = false;
        cable.SetActive(false);
    }

    IEnumerator TurnOnStreetLampCoroutine()
    {
        GameObject star = currentObject;

        yield return CompleteAnimation(star);

        float time = 0f;

        while (time < 5f)
        {
            star.transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);

            time += Time.deltaTime;

            yield return null;
        }
    }

    IEnumerator CompleteAnimation(GameObject star)
    {
        Vector3 initialScale = star.transform.localScale;

        float time = 0f;
        float duration = 0.5f;

        while (time < duration)
        {
            time += Time.deltaTime;

            float t = Mathf.Clamp01(time / duration);

            float scale = 1f + Mathf.Sin(t * Mathf.PI * 2f)
                * 0.5f * (1f - t);

            star.transform.localScale = initialScale * scale;

            yield return null;
        }

        star.transform.localScale = initialScale;
    }
}

