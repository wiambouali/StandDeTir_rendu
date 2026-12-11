using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class ResultsPanel : MonoBehaviour
{
    [SerializeField] private ScoreKeeper scoreKeeper;
    [SerializeField] private GameObject panel;
    [SerializeField] private Text resultsText;

    private void Awake()
    {
        bool ok = Require.Field(this, scoreKeeper, nameof(scoreKeeper))
                & Require.Field(this, panel, nameof(panel))
                & Require.Field(this, resultsText, nameof(resultsText));
        if (!ok)
        {
            enabled = false;
            return;
        }
        panel.SetActive(false);
    }

    private void OnEnable()
    {
        RoundTimer.RoundOver += Show;
    }

    private void OnDisable()
    {
        RoundTimer.RoundOver -= Show;
    }

    private void Show()
    {
        ScoreSheet sheet = scoreKeeper.Sheet;
        bool newRecord = BestScore.Submit(sheet.Score);

        var text = new StringBuilder();
        text.AppendLine("FIN DE LA MANCHE");
        text.AppendLine();
        text.AppendLine($"Score : {sheet.Score}");
        text.AppendLine($"Tirs : {sheet.Shots}   Impacts : {sheet.Hits}");
        text.AppendLine($"Précision : {sheet.Accuracy:0.0} %");
        text.AppendLine(newRecord ? $"Meilleur score : {BestScore.Get()}  (nouveau record !)" : $"Meilleur score : {BestScore.Get()}");
        text.AppendLine();
        text.AppendLine("Points par type de cible :");

        bool any = false;
        foreach (KindTotal total in sheet.PointsByKind())
        {
            text.AppendLine($"  {total.Kind} : {total.Count} cible(s), {total.Points} pts");
            any = true;
        }
        if (!any)
        {
            text.AppendLine("  aucune cible abattue");
        }

        text.AppendLine();
        text.Append("R : rejouer");

        resultsText.text = text.ToString();
        panel.SetActive(true);
    }
}
