using UnityEngine;

public class Bump1 : MonoBehaviour
{
    [Tooltip("La force suit l'axe haut local de l'objet.")]
    [SerializeField, Min(0f)] private float bumpForce = 15f;
    [SerializeField, Min(0f)] private float controlLockDuration = 0.25f;
    [SerializeField] Animator animator;
    [SerializeField] AudioSource bouing;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponentInParent<PlayerRespawn>() == null)
            return;

        Vector2 direction = ((Vector2)transform.up).normalized;
        if (direction.sqrMagnitude <= Mathf.Epsilon)
        {
            Debug.LogError("Bump1 doit avoir une direction non nulle.", this);
            return;
        }

        Rigidbody2D playerBody = collision.rigidbody;
        if (playerBody == null)
        {
            Debug.LogError("Le joueur touchant Bump1 doit avoir un Rigidbody2D.", this);
            return;
        }

        PlayerMovements playerMovement =
            collision.gameObject.GetComponentInParent<PlayerMovements>();
        if (playerMovement == null)
        {
            Debug.LogError("Le joueur touchant Bump1 doit avoir PlayerMovements.", this);
            return;
        }

        playerMovement.ResetJumps();
        playerMovement.ApplyBumpVelocity(
            direction * bumpForce,
            controlLockDuration);

        animator.Play("Bumper", 0, 0f);
        bouing.Play();
    }
}
