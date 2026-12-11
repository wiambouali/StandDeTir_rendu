using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundEffects : MonoBehaviour
{
    [SerializeField] private AudioClip shot;
    [SerializeField] private AudioClip hit;
    [SerializeField] private AudioClip targetDown;
    [SerializeField] private AudioClip roundOver;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        Require.Field(this, shot, nameof(shot));
        Require.Field(this, hit, nameof(hit));
        Require.Field(this, targetDown, nameof(targetDown));
        Require.Field(this, roundOver, nameof(roundOver));
    }

    private void OnEnable()
    {
        Gun.Fired += PlayShot;
        Target.Damaged += PlayHit;
        Target.Destroyed += PlayTargetDown;
        RoundTimer.RoundOver += PlayRoundOver;
    }

    private void OnDisable()
    {
        Gun.Fired -= PlayShot;
        Target.Damaged -= PlayHit;
        Target.Destroyed -= PlayTargetDown;
        RoundTimer.RoundOver -= PlayRoundOver;
    }

    private void PlayShot() => Play(shot, 0.6f);
    private void PlayHit(Target target) => Play(hit, 0.8f);
    private void PlayTargetDown(Target target) => Play(targetDown, 0.9f);
    private void PlayRoundOver() => Play(roundOver, 1f);

    private void Play(AudioClip clip, float volume)
    {
        if (clip != null)
        {
            source.PlayOneShot(clip, volume);
        }
    }
}
