using UnityEngine;

public class Enemy : Entity {
    public override void DealDamage(float amount)
    {
        base.DealDamage(amount);
        if (health == 0f) { //If no health...
            Destroy(gameObject); // destroy self!
        }
    }

    public virtual void OnDestroy() {
        LevelManager.current.enemySpawner.currentSpawned.Remove(gameObject);
    }
}
