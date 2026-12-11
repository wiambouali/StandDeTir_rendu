using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    [SerializeField] private Target[] prefabs;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float firstWaveDelay = 1f;
    [SerializeField] private int firstWaveSize = 3;
    [SerializeField] private int extraTargetsPerWave = 1;
    [SerializeField] private float timeBetweenWaves = 6f;
    [SerializeField] private float speedUpPerWave = 0.5f;
    [SerializeField] private float minTimeBetweenWaves = 2.5f;
    [SerializeField] private float gapInsideWave = 0.2f;

    public int Wave { get; private set; }
    public bool IsRunning { get; private set; }
    public IReadOnlyList<Target> Prefabs => prefabs;

    private readonly Dictionary<Transform, Target> occupied = new Dictionary<Transform, Target>();

    private void Awake()
    {
        bool ok = Require.NotEmpty(this, prefabs, nameof(prefabs)) & Require.NotEmpty(this, spawnPoints, nameof(spawnPoints));
        if (!ok)
        {
            enabled = false;
        }
    }

    private void OnEnable()
    {
        RoundTimer.RoundOver += Stop;
        IsRunning = true;
        StartCoroutine(SpawnWaves());
    }

    private void OnDisable()
    {
        RoundTimer.RoundOver -= Stop;
        StopAllCoroutines();
        IsRunning = false;
    }

    private IEnumerator SpawnWaves()
    {
        yield return new WaitForSeconds(firstWaveDelay);

        while (true)
        {
            Wave++;
            int count = firstWaveSize + extraTargetsPerWave * (Wave - 1);

            List<Transform> points = spawnPoints
                .Where(point => !IsOccupied(point))
                .OrderBy(_ => Random.value)
                .Take(count)
                .ToList();

            foreach (Transform point in points)
            {
                occupied[point] = Instantiate(PickPrefab(), point.position, point.rotation);
                yield return new WaitForSeconds(gapInsideWave);
            }

            float wait = Mathf.Max(minTimeBetweenWaves, timeBetweenWaves - speedUpPerWave * (Wave - 1));
            yield return new WaitForSeconds(wait);
        }
    }

    private bool IsOccupied(Transform point)
    {
        return occupied.TryGetValue(point, out Target target) && target != null;
    }

    private Target PickPrefab()
    {
        int unlocked = Mathf.Min(prefabs.Length, Wave);
        return prefabs[Random.Range(0, unlocked)];
    }

    private void Stop()
    {
        StopAllCoroutines();
        IsRunning = false;
    }
}
