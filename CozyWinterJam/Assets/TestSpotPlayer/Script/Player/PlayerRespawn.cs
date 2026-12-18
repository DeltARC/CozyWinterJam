using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerRespawn : MonoBehaviour
{
    [SerializeField] GameObject CheckPoint;
    [SerializeField] PnjDetect pnjDetect;
    [SerializeField] PnjRestart pnjRestart;
    [SerializeField] GetClip getClip;
    [SerializeField] GameObject BlackScreen;
    public Vector2 checkPointPosition;
    [SerializeField] GameObject cable;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        checkPointPosition = CheckPoint.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Respawn()
    {
        StartCoroutine(RespawnCoroutine());
    }

    IEnumerator RespawnCoroutine()
    {
        yield return new WaitForSeconds(1f);
        BlackScreen.SetActive(true);   
        pnjRestart.RespawnPnj();
        StartCoroutine(RespawnTransition());

    }

    IEnumerator RespawnTransition()
    {
        yield return new WaitForSeconds(1f);
        transform.position = checkPointPosition;
        cable.SetActive(false);
        BlackScreen.SetActive(false);
        getClip.IHaveClip = false;
    }
}
