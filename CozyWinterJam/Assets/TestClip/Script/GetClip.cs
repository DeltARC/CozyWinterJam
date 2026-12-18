using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class GetClip : MonoBehaviour
{
    [SerializeField] GameObject cable;
    public bool IHaveClip = false;
    [SerializeField] GameObject StreetLamp;
    [SerializeField] List<GameObject> StreetRamp;
    private InputSystem_Actions inputActions;
    private GameObject currentObject;

    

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
        cable.GetComponent<LineRenderer>().SetPosition(0, transform.position);
        cable.GetComponent<LineRenderer>()
        .SetPosition(0, transform.position);

     
            if (IHaveClip && inputActions.Movement.Interact.WasPressedThisFrame())
            {
                if (StreetRamp.Contains(currentObject.gameObject))
                {
                    TurnOnStreetLamp();
                    currentObject.GetComponent<SpriteRenderer>().color = Color.yellow;
                    StreetRamp.Remove(currentObject.gameObject);

                }
                else
                {
                    cable.SetActive(true);
                    cable.GetComponent<LineRenderer>().SetPosition(1, currentObject.transform.position);
                }
            }
            else if (currentObject != null && inputActions.Movement.Interact.WasPressedThisFrame())
            {
                cable.SetActive(true);
                cable.GetComponent<LineRenderer>().SetPosition(1, currentObject.transform.position);
                IHaveClip = true;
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
        cable.SetActive(false);
        IHaveClip = false;


    }


}
