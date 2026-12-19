using UnityEngine;

public class DarknessSound : MonoBehaviour
{
    [SerializeField] private AudioSource darknessSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        darknessSound.volume = Mathf.Clamp01(1f - (transform.position.y / 10f));
    }
}
