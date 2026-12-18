using UnityEngine;

public class PnjRestart : MonoBehaviour
{
    [SerializeField] PlayerRespawn playerRespawn;
    [SerializeField] PnjDetect pnjDetect;
    [SerializeField] private GameObject message;
    Vector2 initialPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RespawnPnj()
    {
        transform.position = initialPosition;
        pnjDetect.playerDetected = false;
        message.SetActive(false);
    }
}
