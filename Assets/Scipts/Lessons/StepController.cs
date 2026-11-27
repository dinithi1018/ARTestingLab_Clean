using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class StepController : MonoBehaviour
{
public static StepController instance;
public CodePanel codePanel;
public TextMeshProUGUI subtitleText;
public TextMeshProUGUI stepCounterText; // optional: shows "Step 2 / 5"
public AudioSource audioSource;
private LessonData lesson;
private Dictionary<string, GameObject> objects = new Dictionary<string,
GameObject>();
private int current;
void Awake() { instance = this; }
public void Begin(LessonData data, Transform lessonRoot)
{
lesson = data;
objects.Clear();
foreach (Transform t in lessonRoot.GetComponentsInChildren<Transform>
(true))
objects[t.name] = t.gameObject;
codePanel.SetLines(lesson.codeLines);
GoTo(0, false);
}
public void Next() { if (lesson != null && current < lesson.steps.Length
- 1) GoTo(current + 1, true); }
public void Prev() { if (lesson != null && current > 0) GoTo(current - 1,
true); }
void GoTo(int index, bool withSound)
{
current = index;
foreach (LessonStep s in lesson.steps) SetActive(s.show, false);
for (int i = 0; i <= index; i++)
{
SetActive(lesson.steps[i].show, true);
SetActive(lesson.steps[i].hide, false);
}
LessonStep step = lesson.steps[index];
codePanel.Highlight(step.codeLine);
subtitleText.text = step.description;
if (stepCounterText != null)
stepCounterText.text = "Step " + (index + 1) + " / " +
lesson.steps.Length;
if (withSound && SoundFx.instance != null)
SoundFx.instance.PlayStep();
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