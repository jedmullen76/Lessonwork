using UnityEngine;

public class BaseEnemy : MonoBehaviour
{
    [SerializeField] protected string enemyName = "Unknown Enemy";
    [SerializeField] protected int health = 100;

    // Protected so child classes can change their own colors
    protected Renderer meshRenderer;

    protected virtual void Start()
    {
        // Grab the renderer so we can do visual whitebox feedback
        meshRenderer = GetComponent<Renderer>();
    }

    // Unity ContextMenu quirk: Right-clicking directly on a virtual method sometimes skips overrides!
    // We use a non-virtual wrapper method to ensure the child's override is triggered.
    [ContextMenu("Execute Attack")]
    public void TestAttack()
    {
        Attack(); // This correctly routes to the child's version if it exists!
    }

    public virtual void Attack()
    {
        Debug.Log($"{enemyName} performs a basic, boring attack.");
        if (meshRenderer != null) meshRenderer.material.color = Color.white;
    }
}
