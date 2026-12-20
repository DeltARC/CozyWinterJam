using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class FloatingButtons : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler, ISelectHandler
{
    [SerializeField, Min(0f)] private float amplitude = 6f;
    [SerializeField, Min(0f)] private float cyclesPerSecond = 0.6f;
    [SerializeField] private AudioClip hoverSound;
    [SerializeField, Range(0f, 1f)] private float hoverVolume = 0.5f;
    [SerializeField] private Sprite selectedSprite;

    private RectTransform buttonTransform;
    private AudioSource audioSource;
    private Vector2 startPosition;
    private float phaseOffset;
    private int lastSoundFrame = -1;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        buttonTransform = transform as RectTransform;
        if (buttonTransform == null)
        {
            Debug.LogError("FloatingButtons doit etre ajoute a un bouton UI avec un RectTransform.", this);
            enabled = false;
            return;
        }

        startPosition = buttonTransform.anchoredPosition;
        phaseOffset = Random.Range(0f, Mathf.PI * 2f);

        Button button = GetComponent<Button>();
        if (button != null)
        {
            SpriteState spriteState = button.spriteState;
            Sprite focusSprite = selectedSprite != null ? selectedSprite : spriteState.highlightedSprite;
            if (focusSprite != null)
            {
                spriteState.selectedSprite = focusSprite;
                button.spriteState = spriteState;
                button.transition = Selectable.Transition.SpriteSwap;
            }
        }
    }

    private void Update()
    {
        float angle = Time.unscaledTime * cyclesPerSecond * Mathf.PI * 2f + phaseOffset;
        float verticalOffset = Mathf.Sin(angle) * amplitude;
        buttonTransform.anchoredPosition = startPosition + Vector2.up * verticalOffset;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        PlayHoverSound();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        PlayHoverSound();
    }

    public void OnSelect(BaseEventData eventData)
    {
        PlayHoverSound();
    }

    private void PlayHoverSound()
    {
        if (hoverSound == null || lastSoundFrame == Time.frameCount)
            return;

        audioSource.PlayOneShot(hoverSound, hoverVolume);
        lastSoundFrame = Time.frameCount;
    }
}
