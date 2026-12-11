using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ScoreSheetTests
{
    [Test]
    public void Accuracy_WithNoShot_IsZeroAndNotNaN()
    {
        var sheet = new ScoreSheet();
        Assert.AreEqual(0f, sheet.Accuracy);
        Assert.IsFalse(float.IsNaN(sheet.Accuracy));
    }

    [Test]
    public void Accuracy_IsHitsOverShots_InPercent()
    {
        var sheet = new ScoreSheet();
        sheet.RecordShot();
        sheet.RecordShot();
        sheet.RecordShot();
        sheet.RecordHit();
        Assert.AreEqual(33.33f, sheet.Accuracy, 0.01f);
    }

    [Test]
    public void Score_IsTheSumOfThePoints()
    {
        var sheet = new ScoreSheet();
        sheet.RecordKill("Fixe", 10);
        sheet.RecordKill("Mobile", 20);
        sheet.RecordKill("Blindée", 30);
        Assert.AreEqual(60, sheet.Score);
        Assert.AreEqual(3, sheet.TargetsDown);
    }

    [Test]
    public void PointsByKind_GroupsTheTargetsByType()
    {
        var sheet = new ScoreSheet();
        sheet.RecordKill("Fixe", 10);
        sheet.RecordKill("Fixe", 10);
        sheet.RecordKill("Blindée", 30);

        var totals = sheet.PointsByKind().ToList();

        Assert.AreEqual(2, totals.Count);
        KindTotal fixedTargets = totals.Single(t => t.Kind == "Fixe");
        Assert.AreEqual(2, fixedTargets.Count);
        Assert.AreEqual(20, fixedTargets.Points);
        Assert.AreEqual("Blindée", totals[0].Kind);
    }
}

public class BestScoreTests
{
    private bool hadValue;
    private int savedValue;

    [SetUp]
    public void SaveRealBestScore()
    {
        hadValue = PlayerPrefs.HasKey(BestScore.Key);
        savedValue = PlayerPrefs.GetInt(BestScore.Key, 0);
        PlayerPrefs.DeleteKey(BestScore.Key);
    }

    [TearDown]
    public void RestoreRealBestScore()
    {
        if (hadValue) PlayerPrefs.SetInt(BestScore.Key, savedValue);
        else PlayerPrefs.DeleteKey(BestScore.Key);
        PlayerPrefs.Save();
    }

    [Test]
    public void BestScore_IsOnlyReplacedByAHigherScore()
    {
        Assert.IsTrue(BestScore.Submit(120));
        Assert.IsFalse(BestScore.Submit(80));
        Assert.IsFalse(BestScore.Submit(120));
        Assert.AreEqual(120, BestScore.Get());
        Assert.IsTrue(BestScore.Submit(150));
        Assert.AreEqual(150, BestScore.Get());
    }
}
