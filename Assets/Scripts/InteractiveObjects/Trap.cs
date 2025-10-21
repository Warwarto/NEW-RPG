using UnityEngine;

public class Trap : MonoBehaviour
{
    private Collider2D col;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Player player = collision.gameObject.GetComponent<Player>();
            player.health.ReduceHealth(0, 0.3f);
            if (!player.health.isDead)
            {
                player.stateMachine.ChangeState(player.weaknessState);
                player.ResetPosition();
            }
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<Enemy>().EntityDeath();
        }
    }

}
