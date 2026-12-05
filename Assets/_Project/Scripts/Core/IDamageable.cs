namespace _Project.Scripts.Core
{
    public interface IDamageable
    {
        float health { get; set; }
        float maxHealth { get; set; }

        public void TakeDamage(float ammount);
    }
}