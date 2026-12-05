using System.Collections.Generic;
using _Project.Scripts.Core;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Weapon Stats")] [SerializeField]
    private float damage = 10f;

    [SerializeField] private float fireRate = 0.1f;
    [SerializeField] private float range = 100f;

    [Header("Shooting Audio")]
    [SerializeField] private AudioSource shotSource;
    [SerializeField] private AudioClip[] shotClips;

    [Header("References")] [SerializeField]
    private Transform muzzlePoint;

    [Header("Projectile Effects")]
    [SerializeField] private GameObject bulletVfxPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 0.05f;
    [SerializeField] private float bulletLifeTime = 3f;
    [SerializeField] private GameObject impactPrefab;

    private struct ProjectileData
    {
        public Transform Transform;
        public Vector3 Direction;
        public bool HasTarget;
        public RaycastHit Hit;
    }

    private readonly List<ProjectileData> _activeProjectiles = new List<ProjectileData>();
    private Animator _animator;

    private float _nextFireTime = 0f;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void TryFire(Transform cameraTransform)
    {
        if (Time.time >= _nextFireTime)
        {
            _nextFireTime = Time.time + fireRate;
            if (_animator != null && _animator.runtimeAnimatorController != null)
                _animator.SetTrigger("Fire");
            ExecuteShot(cameraTransform);
        }
    }

    private void ExecuteShot(Transform cameraTransform)
    {
        PlayShootSound();

        Vector3 direction = cameraTransform.forward;
        bool hasHit = Physics.Raycast(muzzlePoint.position, direction, out RaycastHit hit, range);
        Debug.DrawRay(muzzlePoint.position, direction * range, Color.red, 1);

        if (hasHit && hit.collider.TryGetComponent<IDamageable>(out var target))
            target.TakeDamage(damage, hit.point, hit.normal);

        if (bulletVfxPrefab == null) return;

        Transform origin = firePoint != null ? firePoint : muzzlePoint;
        var projectile = Instantiate(bulletVfxPrefab, origin.position, origin.rotation);
        Destroy(projectile, bulletLifeTime);
        if (projectile.TryGetComponent<Rigidbody>(out var body))
        {
            body.linearVelocity = origin.forward * bulletSpeed;
            return;
        }

        _activeProjectiles.Add(new ProjectileData
        {
            Transform = projectile.transform,
            Direction = direction,
            HasTarget = hasHit,
            Hit = hit
        });
    }

    private void Update()
    {
        float distance = bulletSpeed * Time.deltaTime;
        for (int i = _activeProjectiles.Count - 1; i >= 0; i--)
        {
            var projectile = _activeProjectiles[i];
            var visual = projectile.Transform;
            if (visual == null)
            {
                _activeProjectiles.RemoveAt(i);
                continue;
            }

            if (!projectile.HasTarget)
            {
                visual.position += projectile.Direction * distance;
                continue;
            }

            visual.position = Vector3.MoveTowards(visual.position, projectile.Hit.point, distance);
            if (visual.position != projectile.Hit.point) continue;

            if (impactPrefab != null)
                Instantiate(impactPrefab, projectile.Hit.point, Quaternion.LookRotation(projectile.Hit.normal));

            Destroy(visual.gameObject);
            _activeProjectiles.RemoveAt(i);
        }
    }

    private void PlayShootSound()
    {
        if (shotSource == null || shotClips == null || shotClips.Length == 0) return;

        int index = UnityEngine.Random.Range(0, shotClips.Length);
        shotSource.PlayOneShot(shotClips[index]);
    }
}