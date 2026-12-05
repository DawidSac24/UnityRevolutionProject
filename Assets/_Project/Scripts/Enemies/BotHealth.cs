using _Project.Scripts.Core;
using UnityEngine;

public class BotHealth : MonoBehaviour, IDamageable
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Start()
    {
        maxHealth = 50;
        health = maxHealth;
    }
    

    public float health { get; set; }
    public float maxHealth { get; set; }
    public void TakeDamage(float ammount)
    {
        if (ammount < 0 || health <= 0) return;
        health = Mathf.Max(0, health - ammount);

        if (health == 0)
        {
            Destroy(gameObject);
        }
    }
}
