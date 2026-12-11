using System;
using UnityEngine;

public class RoundTimer : MonoBehaviour
{
    public static event Action RoundOver;

    [SerializeField] private float duration = 60f;

    public float Duration => duration;
    public float Remaining { get; private set; }
    public bool IsOver { get; private set; }

    private void Awake()
    {
        Remaining = duration;
    }

    private void Update()
    {
        if (IsOver)
        {
            return;
        }

        Remaining = Mathf.Max(0f, Remaining - Time.deltaTime);
        if (Remaining <= 0f)
        {
            IsOver = true;
            RoundOver?.Invoke();
        }
    }
}
