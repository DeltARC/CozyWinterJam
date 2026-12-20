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
    [SerializeField, Min(2)] private int cableSegments = 20;
    [SerializeField, Min(0f)] private float cableSag = 4f;
    public bool IHaveClip = false;
    [SerializeField] GameObject StreetLamp;
    [SerializeField] private List<GameObject> lightOnObjects = new List<GameObject>();
    [SerializeField] Sprite stars;
    [SerializeField] Material starMaterial;
    [SerializeField] List<GameObject> StreetRamp;
    private InputSystem_Actions inputActions;
    private GameObject currentObject;
    private LineRenderer cableLine;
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
        cableLine = cable.GetComponent<LineRenderer>();
        cableSegments = Mathf.Max(2, cableSegments);
        cableLine.positionCount = cableSegments + 1;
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

            if (distance > maxCableLength)
            {
                cable.SetActive(false);
                IHaveClip = false;
                startObject = null;
            }
        }
        if (cable.activeSelf && startObject != null)
            UpdateCableLine(cableLine, transform.position, startObject.transform.position);

        if (IHaveClip && inputActions.Movement.Interact.WasPressedThisFrame())
            {
               if (currentObject != null && StreetRamp.Contains(currentObject) && currentObject != startObject)
                {
                   int streetRampIndex = StreetRamp.IndexOf(currentObject);
                    CreateConnectedCable();
                    TurnOnStreetLamp();
                    currentObject.GetComponent<SpriteRenderer>().sprite = stars;
                    currentObject.GetComponent<SpriteRenderer>().material = starMaterial;
                    currentObject.GetComponent<CanClip>().IsActivate = true;

                   if (streetRampIndex < lightOnObjects.Count)
                   {
                       GameObject lightOnObject = lightOnObjects[streetRampIndex];
                       if (lightOnObject != null)
                           lightOnObject.SetActive(true);
                       else
                           Debug.LogError($"Light On Objects element {streetRampIndex} is not assigned.", this);

                       lightOnObjects.RemoveAt(streetRampIndex);
                   }
                   else
                   {
                       Debug.LogError("Add a Light On Objects entry for each StreetRamp entry, in the same order.", this);
                   }

                   StreetRamp.RemoveAt(streetRampIndex);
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
                    UpdateCableLine(cableLine, transform.position, startObject.transform.position);
                    clipSound.Play();
                }
            }
            else if (currentObject != null && inputActions.Movement.Interact.WasPressedThisFrame())
            {
                startObject = currentObject;
                cable.SetActive(true);
                UpdateCableLine(cableLine, transform.position, startObject.transform.position);
                IHaveClip = true;
                clipSound.Play();
            }


    }

    private void CreateConnectedCable()
    {
        GameObject connectedCable = Instantiate(cable, cable.transform.position, cable.transform.rotation);
        connectedCable.name = cable.name + " (Connected)";
        connectedCable.SetActive(true);

        LineRenderer connectedCableLine = connectedCable.GetComponent<LineRenderer>();
        connectedCableLine.positionCount = cableSegments + 1;
        UpdateCableLine(connectedCableLine, startObject.transform.position, currentObject.transform.position);
    }

    private void UpdateCableLine(LineRenderer line, Vector3 start, Vector3 end)
    {
        for (int i = 0; i <= cableSegments; i++)
        {
            float t = (float)i / cableSegments;
            Vector3 point = Vector3.Lerp(start, end, t)
                + Vector3.down * (cableSag * 4f * t * (1f - t));
            line.SetPosition(i, point);
        }
    }

    private IEnumerator TransitionToNextLevel()
    {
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

        startObject = currentObject;
        IHaveClip = true;
        cable.SetActive(true);

        UpdateCableLine(cableLine, transform.position,
            startObject.transform.position);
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

