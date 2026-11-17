using UnityEngine;
using TMPro;
public class LessonNav : MonoBehaviour
{
public static LessonNav instance;
public TextMeshProUGUI titleText;
void Awake() { instance = this; }
public void UpdateTitle(string t) { titleText.text = t; }
public void NextLesson() { if (LessonRoot.Current != null) LessonRoot.Current.NextLesson(); }
public void PrevLesson() { if (LessonRoot.Current != null) LessonRoot.Current.PrevLesson(); }
public void ToggleLayer(string childName) { if (LessonRoot.Current != null) LessonRoot.Current.ToggleChild(childName); }
}