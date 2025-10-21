using Opsive.BehaviorDesigner.Runtime;
using UnityEngine;

public class AttackObject : MonoBehaviour
{
    public Rigidbody2D rb { get; set; }
    public BehaviorTree tree {  get; set; }
    public Animator anim { get; set; }
    public Entity_VFX vfx { get; set; }
    public Entity_SFX sfx {  get; set; }

    public Transform target { get; set; }

    public Vector3 targetDir { get; set; }
    public bool facingRight { get; set; }
    public bool touchedGround {  get; set; }
    public bool canShoot { get; set; }

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        tree = GetComponentInChildren<BehaviorTree>();
        anim = GetComponentInChildren<Animator>();
        vfx = GetComponent<Entity_VFX>();
        sfx = GetComponent<Entity_SFX>();

        facingRight = true;
        touchedGround = false;
        canShoot = false;
    }

    public void SetCanShoot(bool can) => canShoot = can;

    public void FlipByTarget()
    {
        if (target.position.x < transform.position.x && facingRight)
            Flip();
        if (target.position.x >= transform.position.x && !facingRight)
            Flip();
    }

    public void Flip()
    {
        transform.Rotate(0, 180, 0);
        facingRight = !facingRight;
    }

}
