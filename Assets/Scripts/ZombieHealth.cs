using UnityEngine;

public class ZombieHealth : MonoBehaviour
{
    [SerializeField]
    private int health = 100;

    public void TakeDamage(int damageAmount)
    {
        health -= damageAmount;

        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}
