using UnityEngine;

public class Tutp : MonoBehaviour

{
    [SerializeField] private float amplitude = 0.1f;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float pulse = 0.05f;

    private Vector3 startPosition;
    private Vector3 startScale;

    void Start()
    {
        startPosition = transform.localPosition;
        startScale = transform.localScale;
    }

    void Update()
    {
        float wave = Mathf.Sin(Time.time * speed);

        transform.localPosition = startPosition
            + Vector3.up * wave * amplitude;

        transform.localScale = startScale
            * (1f + wave * pulse);
    }
}

