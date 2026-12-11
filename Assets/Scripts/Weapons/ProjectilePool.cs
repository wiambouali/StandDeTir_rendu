using UnityEngine;
using UnityEngine.Pool;

public class ProjectilePool : MonoBehaviour
{
    [SerializeField] private Projectile prefab;
    [SerializeField] private int defaultCapacity = 20;
    [SerializeField] private int maxSize = 100;

    private ObjectPool<Projectile> pool;

    public int CountAll => pool.CountAll;
    public int CountActive => pool.CountActive;
    public int CountInactive => pool.CountInactive;

    private void Awake()
    {
        if (!Require.Field(this, prefab, nameof(prefab)))
        {
            enabled = false;
            return;
        }
        pool = new ObjectPool<Projectile>(
            Create,
            projectile => projectile.gameObject.SetActive(true),
            projectile => projectile.gameObject.SetActive(false),
            projectile => Destroy(projectile.gameObject),
            true,
            defaultCapacity,
            maxSize);
    }

    public Projectile Get()
    {
        return pool.Get();
    }

    private Projectile Create()
    {
        Projectile projectile = Instantiate(prefab, transform);
        projectile.SetPool(pool);
        projectile.gameObject.SetActive(false);
        return projectile;
    }
}
