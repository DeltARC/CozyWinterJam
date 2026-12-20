using UnityEngine;

public class Parallax : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField, Range(0f, 1f)] private float parallaxFactor = 0.3f;

    private Vector3 previousPlayerPosition;

    private void Awake()
    {
        if (player == null)
        {
            Debug.LogError("Assigne le Transform du joueur au script Parallax.", this);
            enabled = false;
            return;
        }

        previousPlayerPosition = player.position;
    }

    private void LateUpdate()
    {
        Vector3 playerMovement = player.position - previousPlayerPosition;
        transform.position += new Vector3(playerMovement.x, 0f, 0f)
            * parallaxFactor;
        previousPlayerPosition = player.position;
    }
}
