using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class GetClip : MonoBehaviour
{
    bool InTrigger = false;
    [SerializeField] GameObject cable;
    bool IHaveClip = false;
    [SerializeField] GameObject StreetLamp;
    [SerializeField] List<GameObject> StreetRamp;

    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        cable.GetComponent<LineRenderer>().SetPosition(0, transform.position);
        if (InTrigger == true)
        {
            
            
        }
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<CanClip>())
        {
            if(IHaveClip == true)
            {
                if (StreetRamp.Contains(collision.gameObject))
                {
                    TurnOnStreetLamp();
                    collision.gameObject.GetComponent<SpriteRenderer>().color = Color.yellow;
                    StreetRamp.Remove(collision.gameObject);

                }
                else
                {
                    cable.SetActive(true);
                    cable.GetComponent<LineRenderer>().SetPosition(1, collision.transform.position);
                    InTrigger = true;
                }
            }   
            else
            {
                cable.SetActive(true);
                cable.GetComponent<LineRenderer>().SetPosition(1, collision.transform.position);
                InTrigger = true;
                IHaveClip = true;
            }

        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<CanClip>())
        {
            InTrigger = false;
            
        }
    }

    void TurnOnStreetLamp()
    {
        Debug.Log("TurnOnStreetLamp");
        cable.SetActive(false);
        IHaveClip = false;


    }


}
