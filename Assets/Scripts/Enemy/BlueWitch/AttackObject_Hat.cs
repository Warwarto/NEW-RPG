using UnityEngine;

public class AttackObject_Hat : AttackObject
{
    private PolygonCollider2D polygonCollider;

    [SerializeField] private float shootVelocity;

    protected override void Awake()
    {
        base.Awake();
        polygonCollider = GetComponent<PolygonCollider2D>();

        tree.SetVariableValue("animator", anim);
        tree.SetVariableValue("shootVelocity", shootVelocity);
    }

    public void SetTarget(Transform target) => this.target = target;

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            rb.linearVelocity = Vector3.zero;
            touchedGround = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            touchedGround = false;
        }
    }
}
