using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private CollisionDetectionMode detection = CollisionDetectionMode.ContinuousDynamic;

    private Rigidbody rb;
    private IObjectPool<Projectile> pool;
    private float age;
    private bool released;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void SetPool(IObjectPool<Projectile> owner)
    {
        pool = owner;
    }

    public void Launch(Vector3 position, Vector3 velocity)
    {
        released = false;
        age = 0f;
        transform.SetPositionAndRotation(position, Quaternion.LookRotation(velocity));
        rb.position = position;
        rb.collisionDetectionMode = detection;
        rb.angularVelocity = Vector3.zero;
        rb.linearVelocity = velocity;
    }

    private void Update()
    {
        age += Time.deltaTime;
        if (age >= lifetime)
        {
            Release();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (released)
        {
            return;
        }
        IDamageable damageable = collision.collider.GetComponentInParent<IDamageable>();
        damageable?.TakeDamage(damage, collision.GetContact(0).point);
        Release();
    }

    private void Release()
    {
        if (released)
        {
            return;
        }
        released = true;
        rb.linearVelocity = Vector3.zero;
        if (pool != null)
        {
            pool.Release(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
