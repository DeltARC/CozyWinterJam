using UnityEngine;

public class Fire : MonoBehaviour
{
    [SerializeField] AudioSource fireSound; // Reference to the AudioSource component for the fire sound
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerRespawn player = other.GetComponentInParent<PlayerRespawn>();

        if (player != null)
        {
            fireSound.Play(); // Play the fire sound when the player enters the trigger
            player.RespawnFire();
        }
    }
}

