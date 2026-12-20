using UnityEngine;

public class FloatingButtons : MonoBehaviour
{
    [SerializeField, Min(0f)] private float amplitude = 6f;
    [SerializeField, Min(0f)] private float cyclesPerSecond = 0.6f;

    private RectTransform buttonTransform;
    private Vector2 startPosition;
    private float phaseOffset;

    private void Awake()
    {
        buttonTransform = transform as RectTransform;
        if (buttonTransform == null)
        {
            Debug.LogError("FloatingButtons doit etre ajoute a un bouton UI avec un RectTransform.", this);
            enabled = false;
            return;
        }

        startPosition = buttonTransform.anchoredPosition;
        phaseOffset = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        float angle = Time.unscaledTime * cyclesPerSecond * Mathf.PI * 2f + phaseOffset;
        float verticalOffset = Mathf.Sin(angle) * amplitude;
        buttonTransform.anchoredPosition = startPosition + Vector2.up * verticalOffset;
    }
}
