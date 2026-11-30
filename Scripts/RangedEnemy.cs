using UnityEngine;

public class RangedEnemy : BaseEnemy
{
    [SerializeField] private float retreatDistance = 2f;

    public override void Attack()
    {
        Debug.Log($"{enemyName} fires a projectile from afar!");

        if (meshRenderer != null)
            meshRenderer.material.color = Color.blue;

        // Visual feedback: Ranged enemy steps back to keep distance
        transform.position -= transform.forward * retreatDistance;
    }
}
