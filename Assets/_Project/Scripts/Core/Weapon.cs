using System;
using _Project.Scripts.Core;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(AudioSource))]
public class Weapon : MonoBehaviour
{
    [Header("Weapon Stats")] [SerializeField]
    private float damage = 10f;

    public uint magazineSize = 12;
    [SerializeField] private float fireRate = 0.1f;
    [SerializeField] private float range = 100f;

    [Header("Audio")]
    [FormerlySerializedAs("shotClips")]
    [SerializeField] private AudioClip[] shootingClips;
    [SerializeField] private AudioClip reloadingClip;

    [Header("References")]
    [SerializeField] private Transform muzzlePoint;
    private AudioSource audioSource;
    private Animator animator;

    public event Action<uint> OnAmmoChanged;

    private uint _ammo;
    private uint ammo
    {
        get => +_ammo;
        set
        {
            _ammo = value;
            OnAmmoChanged?.Invoke(_ammo);
        }
    }
    private float _nextFireTime = 0f;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
    }

    public void Start()
    {
        _ammo = magazineSize;
    }

    public void TryFire(Transform cameraTransform)
    {
        if (ammo == 0)
            return;

        if (Time.time >= _nextFireTime)
        {
            _nextFireTime = Time.time + fireRate;
            ExecuteShot(cameraTransform);
        }
    }

    public void TryReload()
    {
        if (ammo == magazineSize) return;

        ExecuteReload();
    }

    private void ExecuteShot(Transform cameraTransform)
    {
        PlayShootSound();
        animator.SetTrigger("Fire");

        ammo--;

        RaycastHit hit;
        // Debug.DrawRay(muzzlePoint.position, cameraTransform.forward * range, Color.red, 1);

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

    private void ExecuteReload()
    {
        PlayReloadSound();
        animator.SetTrigger("Reload");

        ammo = magazineSize;
    }


    private void PlayShootSound()
    {
        if (shootingClips == null || shootingClips.Length == 0) return;

        int index = UnityEngine.Random.Range(0, shootingClips.Length);
        audioSource.PlayOneShot(shootingClips[index]);
    }

    private void PlayReloadSound()
    {
        audioSource.PlayOneShot(reloadingClip);
    }
}