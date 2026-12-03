using UnityEngine;

public class PlayerFallDeath : MonoBehaviour
{
    [SerializeField] private float deathHeight = -20f;
    [SerializeField] private GameLoopManager gameLoopManager;

    private void Update()
    {
        if (transform.position.y < deathHeight)
        {
            gameLoopManager.GameOver();
        }
    }
}