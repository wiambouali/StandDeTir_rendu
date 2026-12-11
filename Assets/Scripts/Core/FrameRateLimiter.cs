using UnityEngine;

public class FrameRateLimiter : MonoBehaviour
{
    [SerializeField] private int targetFrameRate = -1;

    private void Awake()
    {
        if (targetFrameRate > 0)
        {
            QualitySettings.vSyncCount = 0;
        }
        Application.targetFrameRate = targetFrameRate;
    }
}
