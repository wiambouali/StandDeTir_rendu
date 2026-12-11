using System;
using UnityEngine;
using UnityEngine.InputSystem;

public enum FireMode
{
    Projectile,
    Hitscan
}

public class Gun : MonoBehaviour
{
    public static event Action Fired;

    [SerializeField] private FireMode mode = FireMode.Projectile;
    [SerializeField] private InputAction fireAction = new InputAction("Fire", InputActionType.Button, "<Mouse>/leftButton");
    [SerializeField] private Camera aimCamera;
    [SerializeField] private Transform muzzle;
    [SerializeField] private ProjectilePool projectilePool;
    [SerializeField] private float projectileSpeed = 60f;
    [SerializeField] private float range = 100f;
    [SerializeField] private float fireInterval = 0.15f;
    [SerializeField] private int rayDamage = 1;

    public FireMode Mode => mode;

    private float cooldown;
    private bool canFire = true;

    private void Awake()
    {
        bool ok = Require.Field(this, aimCamera, nameof(aimCamera))
                & Require.Field(this, muzzle, nameof(muzzle))
                & Require.Field(this, projectilePool, nameof(projectilePool));
        if (!ok)
        {
            enabled = false;
        }
    }

    private void OnEnable()
    {
        fireAction.Enable();
        RoundTimer.RoundOver += StopFiring;
    }

    private void OnDisable()
    {
        fireAction.Disable();
        RoundTimer.RoundOver -= StopFiring;
    }

    private void Update()
    {
        cooldown -= Time.deltaTime;
        if (canFire && cooldown <= 0f && fireAction.WasPressedThisFrame())
        {
            Fire();
        }
    }

    public void Fire()
    {
        cooldown = fireInterval;
        Fired?.Invoke();

        if (mode == FireMode.Hitscan)
        {
            FireRay();
        }
        else
        {
            FireProjectile();
        }
    }

    private void FireRay()
    {
        Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, range, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            IDamageable damageable = hit.collider.GetComponentInParent<IDamageable>();
            damageable?.TakeDamage(rayDamage, hit.point);
        }
    }

    private void FireProjectile()
    {
        Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Vector3 aimPoint = Physics.Raycast(ray, out RaycastHit hit, range, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
            ? hit.point
            : ray.GetPoint(range);
        Vector3 direction = (aimPoint - muzzle.position).normalized;

        Projectile projectile = projectilePool.Get();
        projectile.Launch(muzzle.position, direction * projectileSpeed);
    }

    private void StopFiring()
    {
        canFire = false;
    }
}
