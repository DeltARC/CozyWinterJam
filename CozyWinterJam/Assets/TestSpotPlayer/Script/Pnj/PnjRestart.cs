using UnityEngine;

public class PnjRestart : MonoBehaviour
{
    [SerializeField] PlayerRespawn playerRespawn;
    [SerializeField] PnjDetect pnjDetect;
    [SerializeField] public GameObject message;

    private PnjRestart[] pnjs;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pnjs = FindObjectsByType<PnjRestart>(FindObjectsSortMode.None);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RespawnPnj()
    {
        foreach (var pnj in pnjs)
        {
            pnj.GetComponent<PnjDetect>().playerDetected = false;
            pnj.GetComponent<PnjDetect>().message.SetActive(false);
        }
    }
}
