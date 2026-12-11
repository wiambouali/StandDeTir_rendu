using System;
using UnityEngine;

public abstract class Target : MonoBehaviour, IDamageable
{
    public static event Action<Target> Damaged;
    public static event Action<Target> Destroyed;

    [SerializeField] private int maxHealth = 1;
    [SerializeField] private int points = 10;
    [SerializeField] private float lifetime = 7f;

    public int Points => points;
    public int MaxHealth => maxHealth;
    public int Health { get; private set; }
    public bool IsDown { get; private set; }

    public abstract string Kind { get; }

    private float age;

    protected virtual void Awake()
    {
        Health = maxHealth;
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;
        Tick(deltaTime);

        age += deltaTime;
        if (age >= lifetime && !IsDown)
        {
            IsDown = true;
            Destroy(gameObject);
        }
    }

    protected virtual void Tick(float deltaTime) { }

    protected virtual void OnHit() { }

    public void TakeDamage(int amount, Vector3 hitPoint)
    {
        if (IsDown || amount <= 0)
        {
            return;
        }

        Health = Mathf.Max(0, Health - amount);
        Damaged?.Invoke(this);

        if (Health > 0)
        {
            OnHit();
            return;
        }

        IsDown = true;
        Destroyed?.Invoke(this);
        Destroy(gameObject);
    }
}
