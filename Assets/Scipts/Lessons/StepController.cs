using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class StepController : MonoBehaviour
{
public static StepController instance;
public CodePanel codePanel;
public TextMeshProUGUI subtitleText;
public AudioSource audioSource;
private LessonData lesson;
private Dictionary<string, GameObject> objects = new Dictionary<string, GameObject>();
private int current;
void Awake() { instance = this; }
// called by LessonRoot when a lesson is shown
public void Begin(LessonData data, Transform lessonRoot)
{
lesson = data;
objects.Clear();
foreach (Transform t in lessonRoot.GetComponentsInChildren<Transform>(true))
objects[t.name] = t.gameObject;
codePanel.SetLines(lesson.codeLines);
GoTo(0);
}
public void Next() { if (lesson != null && current < lesson.steps.Length - 1) GoTo(current + 1); }
public void Prev() { if (lesson != null && current > 0) GoTo(current - 1); }
void GoTo(int index)
{
current = index;
// reset everything any step controls, then replay steps 0..index
foreach (LessonStep s in lesson.steps) SetActive(s.show, false);
for (int i = 0; i <= index; i++)
{
SetActive(lesson.steps[i].show, true);
SetActive(lesson.steps[i].hide, false);
}
LessonStep step = lesson.steps[index];
codePanel.Highlight(step.codeLine);
subtitleText.text = step.description;
audioSource.Stop();
if (step.narration != null) audioSource.PlayOneShot(step.narration);
}
void SetActive(string[] names, bool on)
{
if (names == null) return;
foreach (string n in names)
if (objects.TryGetValue(n, out GameObject go)) go.SetActive(on);
}
}
