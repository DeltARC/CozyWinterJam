using System;
using UnityEngine;

public class DetectPlayerSpot : MonoBehaviour
{
    [SerializeField] PnjDetect[] Pnj;
    [SerializeField] PlayerMovements playerMovemens;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Pnj = FindObjectsByType<PnjDetect>(FindObjectsSortMode.None);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerController>())
        {
            foreach (var pnj in Pnj)
            {
                pnj.PnjDetectPlayer();
            }
        }
    }
}
