using UnityEngine;
using TMPro;
public class CodePanel : MonoBehaviour
{
public TextMeshProUGUI codeText;
private string[] lines = new string[0];
public void SetLines(string[] newLines)
{
lines = newLines ?? new string[0];
Highlight(-1);
}
public void Highlight(int index)
{
var sb = new System.Text.StringBuilder();
for (int i = 0; i < lines.Length; i++)
{
if (i == index)
sb.AppendLine("<mark=#F2C94CCC><color=#000000>" + lines[i] + "</color></mark>");
else
sb.AppendLine("<color=#BBBBBB>" + lines[i] + "</color>");
}
codeText.text = sb.ToString();
}
}