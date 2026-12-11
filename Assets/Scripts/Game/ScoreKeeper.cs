using System;
using UnityEngine;

public class ScoreKeeper : MonoBehaviour
{
    public event Action Changed;

    public ScoreSheet Sheet { get; } = new ScoreSheet();

    private bool counting = true;

    private void OnEnable()
    {
        Gun.Fired += OnFired;
        Target.Damaged += OnTargetDamaged;
        Target.Destroyed += OnTargetDestroyed;
        RoundTimer.RoundOver += OnRoundOver;
    }

    private void OnDisable()
    {
        Gun.Fired -= OnFired;
        Target.Damaged -= OnTargetDamaged;
        Target.Destroyed -= OnTargetDestroyed;
        RoundTimer.RoundOver -= OnRoundOver;
    }

    private void OnFired()
    {
        if (!counting) return;
        Sheet.RecordShot();
        Changed?.Invoke();
    }

    private void OnTargetDamaged(Target target)
    {
        if (!counting) return;
        Sheet.RecordHit();
        Changed?.Invoke();
    }

    private void OnTargetDestroyed(Target target)
    {
        if (!counting) return;
        Sheet.RecordKill(target.Kind, target.Points);
        Changed?.Invoke();
    }

    private void OnRoundOver()
    {
        counting = false;
    }
}
