using UnityEngine;

public class WingedEnemy : Enemy
{
    public Vector3 velocity;
    public GameObject projectile;
    public float attackRangeSQR;
    private float nextAttackTime;
    public float cooldown;
    private Vector2 startPosition;
    private float startTime; 

    public void Start() {
        startPosition = transform.position;
        startTime = Time.time;
    }

    protected override void FixedUpdate() {
        if (GameManager.Singleton.gameState != GameState.Running) return;
        base.FixedUpdate();

        if (transform.position.z > 5) {
            transform.position += velocity * Time.fixedDeltaTime; 
        }

        //move up and down
        Vector2 currentPosition = startPosition + new Vector2(0,Mathf.Sin((Time.time-startTime)*4f)*0.5f);
        transform.position = new Vector3(currentPosition.x, currentPosition.y, transform.position.z);

        TryShoot();
    }

    bool TryShoot() {
        if (nextAttackTime > Time.time) return false;
        Vector3 delta = (Player.Singleton.shipTransform.position-transform.position);
        if (delta.sqrMagnitude > attackRangeSQR) return false;
        
        nextAttackTime = Time.time + cooldown;

        Vector3 rotationTowards = -(delta - Vector3.up*delta.y).normalized;
        GameObject attack = Instantiate(projectile, transform.position, Quaternion.LookRotation(rotationTowards, Vector3.up) * projectile.transform.rotation);
        attack.GetComponent<EnemyProjectile>().velocity = attack.GetComponent<EnemyProjectile>().velocity.magnitude * delta.normalized;
        return true;
    }
}
