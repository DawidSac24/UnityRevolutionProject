using UnityEngine;

[RequireComponent(typeof(Patrol))]
public class BotShooter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Weapon weapon;
    [SerializeField] private Transform aimPivot;

    [Header("Aim & Timing")]
    [SerializeField] private float aimHeightOffset = 1.2f;
    [SerializeField] private float aimAngleTolerance = 25f;
    [SerializeField] private float timeBetweenShots = 1.5f; // Temps total entre chaque tir
    [SerializeField] private float lockAimDuration = 0.4f;  // Temps pendant lequel la visée est figée avant le tir

    private Patrol _patrol;
    private float _cycleTimer = 0f;
    private bool _isAimLocked = false;
    private Vector3 _lockedDirection;

    private void Awake()
    {
        _patrol = GetComponent<Patrol>();
        if (weapon == null) weapon = GetComponentInChildren<Weapon>();
    }

    private void Update()
    {
        if (weapon == null || aimPivot == null) return;

        // Si le bot perd le joueur, on réinitialise tout le cycle
        if (!_patrol.IsChasing || _patrol.PlayerTarget == null)
        {
            _cycleTimer = 0f;
            _isAimLocked = false;
            return;
        }

        Vector3 targetCenter = _patrol.PlayerTarget.position + Vector3.up * aimHeightOffset;
        Vector3 currentDirection = (targetCenter - aimPivot.position).normalized;

        // Vérifier que le bot fait globalement face au joueur (sauf s'il a déjà verrouillé son tir)
        if (!_isAimLocked && Vector3.Angle(transform.forward, currentDirection) > aimAngleTolerance)
        {
            _cycleTimer = 0f;
            return;
        }

        _cycleTimer += Time.deltaTime;

        // Phase 1 : Le bot suit le joueur jusqu'au moment de verrouiller sa visée
        if (_cycleTimer < timeBetweenShots - lockAimDuration)
        {
            _isAimLocked = false;
            aimPivot.rotation = Quaternion.LookRotation(currentDirection);
        }
        // Phase 2 : Verrouillage de la direction (le bot ne corrige plus sa visée)
        else if (_cycleTimer < timeBetweenShots)
        {
            if (!_isAimLocked)
            {
                _lockedDirection = currentDirection;
                _isAimLocked = true;
                // Optionnel : jouer un son de charge ou activer un LineRenderer (laser) ici
            }

            aimPivot.rotation = Quaternion.LookRotation(_lockedDirection);
        }
        // Phase 3 : Déclenchement du tir dans la direction verrouillée, puis reset
        else
        {
            aimPivot.rotation = Quaternion.LookRotation(_lockedDirection);
            weapon.TryFire(aimPivot);

            _cycleTimer = 0f;
            _isAimLocked = false;
        }
    }
}