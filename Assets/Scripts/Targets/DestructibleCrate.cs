using UnityEngine;

public class DestructibleCrate : MonoBehaviour, IDamageable
{
    [SerializeField] private int health = 3;

    public void TakeDamage(int amount, Vector3 hitPoint)
    {
        health -= amount;
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
