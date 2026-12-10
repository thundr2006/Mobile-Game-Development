using UnityEngine;

public class BasicShooterEnemy : Enemy
{
    public Vector3 velocity;
    public GameObject projectile;
    public float attackRangeSQR;
    private float nextAttackTime;
    public float cooldown;

    protected override void FixedUpdate() {
        base.FixedUpdate();

        if (transform.position.z > 5) {
            transform.position += velocity * Time.fixedDeltaTime; 
        }
        TryShoot();
    }

    bool TryShoot() {
        if (nextAttackTime > Time.time) return false;
        Vector3 delta = (Player.Singleton.shipTransform.position-transform.position);
        if (delta.sqrMagnitude > attackRangeSQR) return false;
        
        nextAttackTime = Time.time + cooldown;
        GameObject attack = Instantiate(projectile, transform.position, Quaternion.identity);
        attack.GetComponent<EnemyProjectile>().velocity = attack.GetComponent<EnemyProjectile>().velocity.magnitude * delta.normalized;
        return true;
    }
}
