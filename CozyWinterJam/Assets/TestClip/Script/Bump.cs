using UnityEngine;

public class Bump : MonoBehaviour
{
    [SerializeField] private int bumpForce = 15;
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
        if (collision.gameObject.GetComponentInParent<PlayerRespawn>())
        {
            collision.gameObject.GetComponentInParent<PlayerMovements>().ResetJumps();

            collision.rigidbody.linearVelocity = new Vector2(
                collision.rigidbody.linearVelocity.x, 0f);

            collision.rigidbody.AddForce(Vector2.up * bumpForce, ForceMode2D.Impulse);

            animator.Play("Bumper", 0, 0f);
            bouing.Play();
        }
    }
}
