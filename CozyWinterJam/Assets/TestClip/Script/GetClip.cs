using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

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
       
    }

    // Update is called once per frame
    void Update()
    {
        if (IHaveClip && startObject != null)
        {
            float distance = Vector3.Distance(
                transform.position,
                startObject.transform.position
            );

            if (distance > maxCableLength)
            {
                cable.SetActive(false);
                IHaveClip = false;
                startObject = null;
            }
        }
        cable.GetComponent<LineRenderer>().SetPosition(0, transform.position);

        Debug.Log("Objet actuel : " + currentObject);
        Debug.Log("Objet de départ : " + startObject);
        Debug.Log("Dans la liste : " + StreetRamp.Contains(currentObject));
        Debug.Log("Objets différents : " + (currentObject != startObject));
        if (IHaveClip && inputActions.Movement.Interact.WasPressedThisFrame())
            {
               if (currentObject != null && StreetRamp.Contains(currentObject) && currentObject != startObject)
                {
                    TurnOnStreetLamp();
                    currentObject.GetComponent<SpriteRenderer>().sprite = stars;
                    currentObject.GetComponent<SpriteRenderer>().material = starMaterial;
                    currentObject.GetComponent<CanClip>().IsActivate = true;
                    StreetRamp.Remove(currentObject.gameObject);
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

