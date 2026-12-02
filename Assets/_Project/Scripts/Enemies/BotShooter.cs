using UnityEngine;

[RequireComponent(typeof(Patrol))]
public class BotShooter : MonoBehaviour
{
    private const string TAG_PLAYER = "Player";

    [Header("References")]
    [SerializeField] private Weapon _weapon;
    [Tooltip("Transform placé à la même position que le muzzlePoint de l'arme, hors du collider du bot.")]
    [SerializeField] private Transform _aimOrigin;

    [Header("Bot Shooting Settings")]
    [SerializeField, Min(0f)] private float _shootRange = 10f;
    [SerializeField] private float _aimHeightOffset = 1.3f;
    [SerializeField, Min(0f)] private float _botFireInterval = 0.8f;
    [SerializeField, Min(0f)] private float _reactionDelay = 0.3f;
    [SerializeField, Range(0f, 180f)] private float _maxShootAngle = 35f;
    [SerializeField] private LayerMask _lineOfSightMask = ~0;

    private Patrol _patrol;
    private float _nextBotShotTime;
    private bool _wasChasing;

    private void Awake()
    {
        _patrol = GetComponent<Patrol>();

        if (_weapon == null)
        {
            Debug.LogError($"{nameof(BotShooter)} on {name} is missing a Weapon reference.", this);
        }

        if (_aimOrigin == null)
        {
            Debug.LogError($"{nameof(BotShooter)} on {name} is missing an AimOrigin reference.", this);
        }
    }

    private void Update()
    {
        if (_weapon == null || _aimOrigin == null || _patrol == null) return;

        bool isChasing = _patrol.IsChasing && _patrol.PlayerTarget != null;
        if (!isChasing)
        {
            _wasChasing = false;
            return;
        }

        if (!_wasChasing)
        {
            _wasChasing = true;
            _nextBotShotTime = Mathf.Max(_nextBotShotTime, Time.time + _reactionDelay);
        }

        Vector3 targetPoint = _patrol.PlayerTarget.position + Vector3.up * _aimHeightOffset;
        if (!CanShootTarget(_patrol.PlayerTarget, targetPoint)) return;

        _aimOrigin.LookAt(targetPoint);

        if (Time.time >= _nextBotShotTime)
        {
            _nextBotShotTime = Time.time + _botFireInterval;
            _weapon.TryFire(_aimOrigin);
        }
    }

    private bool CanShootTarget(Transform target, Vector3 targetPoint)
    {
        float distance = Vector3.Distance(transform.position, target.position);
        if (distance > _shootRange) return false;

        Vector3 flatDirection = target.position - transform.position;
        flatDirection.y = 0f;
        if (flatDirection.sqrMagnitude > 0.001f &&
            Vector3.Angle(transform.forward, flatDirection) > _maxShootAngle)
        {
            return false;
        }

        return HasLineOfSight(targetPoint);
    }

    private bool HasLineOfSight(Vector3 targetPoint)
    {
        Vector3 toTarget = targetPoint - _aimOrigin.position;
        float distance = toTarget.magnitude;
        if (distance <= 0.001f) return true;

        if (Physics.Raycast(_aimOrigin.position, toTarget / distance, out RaycastHit hit, distance, _lineOfSightMask))
        {
            Transform hitTransform = hit.collider.transform;
            return hitTransform.CompareTag(TAG_PLAYER) ||
                   (hitTransform.parent != null && hitTransform.parent.CompareTag(TAG_PLAYER));
        }

        return false;
    }
}