using UnityEngine;

[RequireComponent(typeof(Patrol))]
public class BotShooter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Weapon weapon;
    [SerializeField] private Transform aimPivot; // Un objet vide enfant du bot (ex: au niveau du torse/tête)

    [Header("Settings")]
    [SerializeField] private float aimHeightOffset = 1.2f; // Hauteur du torse du joueur
    [SerializeField] private float aimAngleTolerance = 25f; // Angle max pour autoriser le tir

    private Patrol _patrol;

    private void Awake()
    {
        _patrol = GetComponent<Patrol>();

        if (weapon == null)
        {
            weapon = GetComponentInChildren<Weapon>();
        }
    }

    private void Update()
    {
        if (weapon == null || aimPivot == null) return;

        // On tire uniquement si le bot est en poursuite et a une cible
        if (_patrol.IsChasing && _patrol.PlayerTarget != null)
        {
            Vector3 targetCenter = _patrol.PlayerTarget.position + Vector3.up * aimHeightOffset;
            Vector3 directionToPlayer = (targetCenter - aimPivot.position).normalized;

            // Orienter le pivot de visée exactement vers le torse du joueur
            aimPivot.rotation = Quaternion.LookRotation(directionToPlayer);

            // Vérifier que le bot fait globalement face au joueur avant de tirer
            float angle = Vector3.Angle(transform.forward, directionToPlayer);
            if (angle <= aimAngleTolerance)
            {
                weapon.TryFire(aimPivot);
            }
        }
    }
}