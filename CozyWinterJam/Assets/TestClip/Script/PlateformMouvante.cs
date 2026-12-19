using UnityEngine;

public class PlateformMouvante : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float duration = 3f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        float t = Mathf.PingPong(timer / duration, 1f);
        t = Mathf.SmoothStep(0f, 1f, t);

        transform.position = Vector3.Lerp(pointA.position,pointB.position,t);
    }
}
