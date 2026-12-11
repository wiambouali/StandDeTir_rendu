using System.Collections.Generic;
using System.Linq;

public class ScoreSheet
{
    private readonly List<Kill> kills = new List<Kill>();

    public int Shots { get; private set; }
    public int Hits { get; private set; }
    public int Score => kills.Sum(kill => kill.Points);
    public int TargetsDown => kills.Count;

    public float Accuracy => Shots == 0 ? 0f : 100f * Hits / Shots;

    public void RecordShot()
    {
        Shots++;
    }

    public void RecordHit()
    {
        Hits++;
    }

    public void RecordKill(string kind, int points)
    {
        kills.Add(new Kill(kind, points));
    }

    public IEnumerable<KindTotal> PointsByKind()
    {
        return kills
            .GroupBy(kill => kill.Kind)
            .Select(group => new KindTotal(group.Key, group.Count(), group.Sum(kill => kill.Points)))
            .OrderByDescending(total => total.Points);
    }

    private readonly struct Kill
    {
        public readonly string Kind;
        public readonly int Points;

        public Kill(string kind, int points)
        {
            Kind = kind;
            Points = points;
        }
    }
}

public readonly struct KindTotal
{
    public readonly string Kind;
    public readonly int Count;
    public readonly int Points;

    public KindTotal(string kind, int count, int points)
    {
        Kind = kind;
        Count = count;
        Points = points;
    }
}
