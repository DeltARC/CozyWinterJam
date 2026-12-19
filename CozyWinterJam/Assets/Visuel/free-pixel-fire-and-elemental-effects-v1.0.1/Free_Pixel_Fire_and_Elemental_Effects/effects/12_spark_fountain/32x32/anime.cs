using UnityEngine;

public class anime : MonoBehaviour
{
    [SerializeField] Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator.Play("anime");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
