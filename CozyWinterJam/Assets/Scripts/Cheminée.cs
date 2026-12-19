using System.Collections;
using UnityEngine;

public class Cheminée : MonoBehaviour
{
    [SerializeField] private Collider2D fireCollider;
    [SerializeField] private float fireDuration = 5f;
    [SerializeField] private float restDuration = 3f;
    [SerializeField] GameObject Fire;
    [SerializeField] GameObject Smoke;
    [SerializeField] private float smokeDuration = 1.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(FireCycle());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator FireCycle()
    {
        while (true)
        {
            // Repos
            Debug.Log("Repos");
            Fire.SetActive(false);
            Smoke.SetActive(false);
            fireCollider.enabled = false;


            yield return new WaitForSeconds(restDuration);

            Debug.Log("Fumée");
            Smoke.SetActive(true);

            yield return new WaitForSeconds(smokeDuration);

            // Feu
            Debug.Log("Feu");
            Fire.SetActive(true);
            fireCollider.enabled = true;

            yield return new WaitForSeconds(fireDuration);
        }
    }

}
