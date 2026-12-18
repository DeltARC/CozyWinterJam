using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] CanClip canClip;
    [SerializeField] float speed = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(canClip.IsActivate == true)
        {
            transform.Translate(Vector3.down * speed * Time.deltaTime);
        }
    }


}
