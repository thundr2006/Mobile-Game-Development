using UnityEngine;
using System.Collections.Generic;

public class PlayerProjectile : Entity
{
    public float damage = 0;
    public float destroyTimer = 15f;
    public Vector3 velocity;
    private readonly List<Entity> collidedEntities = new List<Entity>();
    private int collisionsRemaining=1;
    public GameObject onDestroyPrefab; // like if it spawns a explosion particle..

    void Start() {
        Destroy(gameObject, destroyTimer);
    }

    protected override void FixedUpdate() {
        if (GameManager.Singleton.gameState != GameState.Running) return;
        transform.rotation = Quaternion.LookRotation(velocity, transform.position-Player.Singleton.transform.position) * Quaternion.Euler(90,0,0);
        transform.position += velocity*Time.fixedDeltaTime;
    }
    public virtual void OnTriggerEnter(Collider other) {
        Entity entity = other.GetComponent<Entity>();
        if (!entity) return; //If it didnt collide with an entity.. return!
        if (other.GetComponent<PlayerEntity>()) return; //Collided with the player, return!
        if (other.GetComponent<PlayerProjectile>()) return; //Collided with a player-made projectile, return!

        if (collidedEntities.Contains(entity)) return; //Already collided with!
        //If the entity is not a player or a player-made projectile...
        entity.DealDamage(damage);
        collidedEntities.Add(entity);
        collisionsRemaining--;
        
        if (collisionsRemaining == 0) Destroy(gameObject); //If the projectile has used up all its collisions.. destroy! (negative collisions means its just not destroyed..)
    }

    void OnDestroy() {
        if (!onDestroyPrefab) return;
        Instantiate(onDestroyPrefab, transform.position, transform.rotation);
    }
}
