using UnityEngine;

public class FloaterEnemy : Enemy
{
    public Vector3 velocity;
    public GameObject projectile;
    public float attackRangeSQR;
    private float nextAttackTime;
    public float cooldown;
    private float lastMoveTime;
    public float moveCooldown;
    private Vector2 startPosition;
    private Vector2 beforeGoalPosition;
    private Vector2 goalPosition;

    public void Start() {
        startPosition = transform.position;
    }

    protected override void FixedUpdate() {
        if (GameManager.Singleton.gameState != GameState.Running) return;
        base.FixedUpdate();
        TryNewPosition();

        if (transform.position.z > 5f) {
            transform.position += velocity * Time.fixedDeltaTime; 
        }

        //move to random place on screen
        Vector2 currentPosition = Vector2.Lerp(beforeGoalPosition,goalPosition, Mathf.Min(1f,(Time.time-lastMoveTime)/2f));
        transform.position = new Vector3(currentPosition.x, currentPosition.y, transform.position.z);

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

    bool TryNewPosition() {
        if ((lastMoveTime + moveCooldown) > Time.time) return false;
        lastMoveTime = Time.time;
        beforeGoalPosition = transform.position;
        goalPosition = startPosition + new Vector2(Random.Range(-2, 2),Random.Range(-2, 2));
        return true;
    }
}
