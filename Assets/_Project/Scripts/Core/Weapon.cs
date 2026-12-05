using System;
using _Project.Scripts.Core;
using UnityEngine;

[RequireComponent(typeof(Animator))] public class Weapon : MonoBehaviour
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

    private Animator _animator;

    private float _nextFireTime = 0f;

    public void Start()
    {
        _animator = GetComponent<Animator>();
    }

    public void TryFire(Transform cameraTransform)
    {
        if (Time.time >= _nextFireTime)
        {
            _nextFireTime = Time.time + fireRate;
            _animator.SetTrigger("Fire");
            ExecuteShot(cameraTransform);
        }
    }

    private void ExecuteShot(Transform cameraTransform)
    {
        PlayShootSound();

        RaycastHit hit;
        Debug.DrawRay(muzzlePoint.position, cameraTransform.forward * range, Color.red, 1);

        if (Physics.Raycast(muzzlePoint.position, cameraTransform.forward, out hit, range))
        {
            IDamageable damageable = hit.collider.GetComponent<IDamageable>();

            if (damageable != null)
            {
                // can take damage
                damageable.TakeDamage(damage, hit.point, hit.normal);
            }
            else
            {
                // hit a wall or something indestructible
                // TODO: Spawn a bullet hole decal or dust particle here
            }
        }
    }

    private void PlayShootSound()
    {
        if (shotSource == null || shotClips == null || shotClips.Length == 0) return;

        int index = UnityEngine.Random.Range(0, shotClips.Length);
        shotSource.PlayOneShot(shotClips[index]);
    }
}