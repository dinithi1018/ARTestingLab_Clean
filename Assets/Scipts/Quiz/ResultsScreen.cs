using UnityEngine;
using TMPro;

public class ResultsScreen : MonoBehaviour
{
    public TextMeshProUGUI summaryText;

    void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        int pre = ScoreStore.Get("pre");
        int post = ScoreStore.Get("post");
        int practice = ScoreStore.Get("practice");

        string preText = pre < 0 ? "not taken yet" : pre + " / " + ScoreStore.Total("pre");
        string postText = post < 0 ? "not taken yet" : post + " / " + ScoreStore.Total("post");
        string practiceText = practice < 0 ? "not taken yet" : practice + " / " + ScoreStore.Total("practice");

        string gain = "-";
        string percent = "-";

        if (pre >= 0 && post >= 0)
        {
            gain = ((post - pre) >= 0 ? "+" : "") + (post - pre) + " points";

            if (pre > 0)
                percent = Mathf.RoundToInt((post - pre) * 100f / pre) + "%";
        }

        summaryText.text = "Pre-quiz: " + preText
            + "\nPost-quiz: " + postText
            + "\nGain: " + gain
            + "\nImprovement: " + percent
            + "\nPractice (20): " + practiceText;
    }

    public void ResetScores()   // for testing with new people
    {
        ScoreStore.Clear();
        Refresh();
    }
}