using UnityEngine;

public class MeleeEnemy : BaseEnemy
{
    [SerializeField] private int smashDamage = 20;

    public override void Attack()
    {
        // We don't call base.Attack() here because we want completely new behavior
        Debug.Log($"{enemyName} lunges forward for {smashDamage} melee damage!");

        if (meshRenderer != null)
            meshRenderer.material.color = Color.red;

        // Visual feedback: Melee enemy gets bigger/aggressive
        transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
    }
}
