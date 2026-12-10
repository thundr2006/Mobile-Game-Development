using UnityEngine;

public class Enemy : Entity {
    public override void DealDamage(float amount)
    {
        base.DealDamage(amount);
        if (health == 0) { //If no health...
            Destroy(gameObject); // destroy self!
        }
    }
}
