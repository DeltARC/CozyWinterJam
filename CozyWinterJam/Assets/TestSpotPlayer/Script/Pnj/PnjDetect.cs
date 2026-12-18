using UnityEngine;

public class PnjDetect : MonoBehaviour
{
    [SerializeField] private GameObject message;
    public bool playerDetected = false;
    [SerializeField] private GameObject player;
    [SerializeField] private PlayerRespawn playerRespawn;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PnjDetectPlayer()
    {
        message.SetActive(true);
        playerDetected = true;
        playerRespawn.Respawn();

    }
}
