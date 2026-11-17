using UnityEngine;
public class LessonRoot : MonoBehaviour
{
public static LessonRoot Current;
public GameObject[] lessonObjects; // Lesson1 ... Lesson5, in order
public LessonData[] lessons; // the 5 lesson assets, same order
private int index;
void Awake() { Current = this; }
void Start() { Show(0); }
void OnDestroy() { if (Current == this) Current = null; }
public void Show(int i)
{
index = Mathf.Clamp(i, 0, lessonObjects.Length - 1);
for (int k = 0; k < lessonObjects.Length; k++)
lessonObjects[k].SetActive(k == index);
StepController.instance.Begin(lessons[index],lessonObjects[index].transform);
if (LessonNav.instance != null)
LessonNav.instance.UpdateTitle(lessons[index].title);
}
public void NextLesson() { Show(index + 1); }
public void PrevLesson() { Show(index - 1); }
// layer toggle: switches one child of the current lesson on or off
public void ToggleChild(string childName)
{
foreach (Transform t in lessonObjects[index].GetComponentsInChildren<Transform>(true))
{
if (t.name == childName) {
t.gameObject.SetActive(!t.gameObject.activeSelf); return; }
}
}
}
