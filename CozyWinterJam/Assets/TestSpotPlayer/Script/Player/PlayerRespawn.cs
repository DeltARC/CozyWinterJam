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
        checkPointPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private bool isRespawning;

    public void Respawn()
    {
        if (isRespawning) return;

        isRespawning = true;

        StartCoroutine(RespawnCoroutine());
    }
    public void RespawnFire()
    {
        if (isRespawning) return;

        isRespawning = true;

        StartCoroutine(RespawnCoroutineFire());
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

        isRespawning = false;
    }


    IEnumerator RespawnCoroutineFire()
    {
        yield return new WaitForSeconds(0.2f);

        isRespawning = true;
        StartCoroutine(RespawnFires());
    }

    IEnumerator RespawnFires()
    {
        yield return new WaitForSeconds(0.2f);

        BlackScreen.SetActive(true);
        pnjRestart.RespawnPnj();

        yield return new WaitForSeconds(1f);

        transform.position = checkPointPosition;
        cable.SetActive(false);
        getClip.IHaveClip = false;

        BlackScreen.SetActive(false);

        isRespawning = false;
    }
}
