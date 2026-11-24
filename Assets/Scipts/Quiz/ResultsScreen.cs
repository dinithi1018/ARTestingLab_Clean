using UnityEngine;
using TMPro;
public class ResultsScreen : MonoBehaviour
{
public TextMeshProUGUI summaryText;
void Start() { Refresh(); }
public void Refresh()
{
int pre = ScoreStore.Get("pre"), post = ScoreStore.Get("post");
string preText = pre < 0 ? "not taken yet" : pre + " / " +
ScoreStore.Total("pre");
string postText = post < 0 ? "not taken yet" : post + " / " +
ScoreStore.Total("post");
string gain = "-";
string percent = "-";
if (pre >= 0 && post >= 0)
{
gain = ((post - pre) >= 0 ? "+" : "") + (post - pre) + " points";
if (pre > 0) percent = Mathf.RoundToInt((post - pre) * 100f /
pre) + "%";
}
summaryText.text = "Pre-quiz: " + preText + "\nPost-quiz: " +
postText + "\nGain: " + gain + "\nImprovement: " + percent;
}
public void ResetScores() // for testing with new people
{
ScoreStore.Clear();
Refresh();
}
}