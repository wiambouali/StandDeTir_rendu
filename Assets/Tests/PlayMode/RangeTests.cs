using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class RangeTests
{
    private TargetSpawner spawner;
    private ProjectilePool pool;
    private RoundTimer timer;

    [UnitySetUp]
    public IEnumerator LoadRange()
    {
        SceneManager.LoadScene("Range");
        yield return null;
        yield return null;
        spawner = Object.FindAnyObjectByType<TargetSpawner>();
        pool = Object.FindAnyObjectByType<ProjectilePool>();
        timer = Object.FindAnyObjectByType<RoundTimer>();
    }

    [TearDown]
    public void ResetFrameRate()
    {
        Application.targetFrameRate = -1;
    }

    private void StopSpawner()
    {
        spawner.enabled = false;
        foreach (Target t in Object.FindObjectsByType<Target>()) Object.Destroy(t.gameObject);
    }

    private Target Spawn<T>(Vector3 position) where T : Target
    {
        Target prefab = spawner.Prefabs.First(p => p is T);
        return Object.Instantiate(prefab, position, Quaternion.identity);
    }

    private static void SetPrivate(object owner, string field, object value)
    {
        owner.GetType().GetField(field, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(owner, value);
    }

    [UnityTest]
    public IEnumerator ArmoredTarget_NeedsExactlyTwoHits()
    {
        StopSpawner();
        yield return null;
        Target armored = Spawn<ArmoredTarget>(new Vector3(0, 2, 12));
        int destroyedEvents = 0;
        System.Action<Target> count = t => { if (t == armored) destroyedEvents++; };
        Target.Destroyed += count;

        armored.TakeDamage(1, armored.transform.position);
        Assert.IsFalse(armored.IsDown, "une blindée ne doit pas tomber au 1er impact");
        Assert.AreEqual(0, destroyedEvents);

        armored.TakeDamage(1, armored.transform.position);
        armored.TakeDamage(1, armored.transform.position);
        Target.Destroyed -= count;

        Assert.IsTrue(armored.IsDown, "une blindée doit tomber au 2e impact");
        Assert.AreEqual(1, destroyedEvents, "l'event Destroyed doit partir une seule fois");
    }

    [UnityTest]
    public IEnumerator EachType_GivesItsOwnPoints()
    {
        StopSpawner();
        yield return null;
        var keeper = Object.FindAnyObjectByType<ScoreKeeper>();
        Target[] targets = { Spawn<StaticTarget>(new Vector3(-3, 2, 12)), Spawn<MovingTarget>(new Vector3(0, 2, 12)), Spawn<ArmoredTarget>(new Vector3(3, 2, 12)) };
        foreach (Target t in targets)
        {
            while (!t.IsDown) t.TakeDamage(1, t.transform.position);
        }
        yield return null;

        Assert.AreEqual(10 + 20 + 30, keeper.Sheet.Score);
        var byKind = keeper.Sheet.PointsByKind().ToDictionary(k => k.Kind, k => k.Points);
        Assert.AreEqual(10, byKind["Fixe"]);
        Assert.AreEqual(20, byKind["Mobile"]);
        Assert.AreEqual(30, byKind["Blindée"]);
    }

    [UnityTest]
    public IEnumerator FastProjectile_Continuous_NeverPassesThroughAThinTarget()
    {
        StopSpawner();
        yield return null;
        Target target = Spawn<StaticTarget>(new Vector3(0, 2, 12.3f));
        yield return new WaitForFixedUpdate();

        Projectile bullet = pool.Get();
        bullet.Launch(new Vector3(0, 2, 0), Vector3.forward * 250f);
        yield return new WaitForSeconds(0.3f);

        Assert.IsTrue(target == null || target.IsDown, "en Continuous Dynamic, la balle doit toucher la cible");
    }

    [UnityTest]
    public IEnumerator FastProjectile_Discrete_CanPassThrough()
    {
        StopSpawner();
        yield return null;
        Target target = Spawn<StaticTarget>(new Vector3(0, 2, 12.3f));
        yield return new WaitForFixedUpdate();

        Projectile bullet = pool.Get();
        SetPrivate(bullet, "detection", CollisionDetectionMode.Discrete);
        bullet.Launch(new Vector3(0, 2, 0), Vector3.forward * 250f);
        yield return new WaitForSeconds(0.3f);

        Assert.IsTrue(target != null && !target.IsDown, "en Discrete, la balle traverse la cible fine");
        SetPrivate(bullet, "detection", CollisionDetectionMode.ContinuousDynamic);
    }

    [UnityTest]
    public IEnumerator MissedProjectile_GoesBackToThePoolAfter3Seconds()
    {
        StopSpawner();
        yield return null;
        Projectile bullet = pool.Get();
        bullet.Launch(new Vector3(0, 3, 0), Vector3.up * 30f);
        Assert.AreEqual(1, pool.CountActive);

        yield return new WaitForSeconds(2.8f);
        Assert.AreEqual(1, pool.CountActive, "trop tôt : la balle doit encore voler");

        yield return new WaitForSeconds(0.4f);
        Assert.AreEqual(0, pool.CountActive, "après 3 s la balle doit être rendue au pool");
        Assert.IsFalse(bullet.gameObject.activeSelf);
    }

    [UnityTest]
    public IEnumerator Pool_KeepsTheNumberOfObjectsStable()
    {
        StopSpawner();
        yield return null;
        int afterWarmUp = 0;
        for (int i = 0; i < 80; i++)
        {
            pool.Get().Launch(new Vector3(0, 3, 0), new Vector3(Random.Range(-2f, 2f), 30f, Random.Range(-2f, 2f)));
            if (i == 40) afterWarmUp = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Length;
            yield return new WaitForSeconds(0.1f);
        }
        int atTheEnd = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Length;

        Assert.LessOrEqual(pool.CountAll, 35, "le pool doit réutiliser les balles (≈ 30 en vol au maximum)");
        Assert.That(atTheEnd, Is.InRange(afterWarmUp - 2, afterWarmUp + 2), "le nombre d'objets doit rester stable");
    }

    [UnityTest]
    public IEnumerator Round_StopsOnTime_AtAnyFrameRate([Values(30, 144)] int frameRate)
    {
        Application.targetFrameRate = frameRate;
        SetPrivate(timer, "duration", 3f);
        timer.GetType().GetProperty("Remaining").SetValue(timer, 3f);
        float start = Time.time;
        bool roundOverEvent = false;
        System.Action onOver = () => roundOverEvent = true;
        RoundTimer.RoundOver += onOver;

        while (!timer.IsOver) yield return null;
        float elapsed = Time.time - start;
        RoundTimer.RoundOver -= onOver;

        Assert.AreEqual(3f, elapsed, 0.1f, "la manche doit durer sa durée en secondes, pas en images");
        Assert.IsTrue(roundOverEvent);
        Assert.IsFalse(spawner.IsRunning, "le générateur doit s'arrêter avec la manche");

        int wave = spawner.Wave;
        yield return new WaitForSeconds(4f);
        Assert.AreEqual(wave, spawner.Wave, "aucune nouvelle vague après la fin");
    }
}
