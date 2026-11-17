using UnityEngine;
[System.Serializable]
public class LessonStep
{
[TextArea(2, 4)]
public string description; // also shown as the subtitle
public int codeLine = -1; // -1 = no line highlighted
public AudioClip narration; // optional
public string[] show; // object names to switch on at this step
public string[] hide; // object names to switch off at this step
}
[CreateAssetMenu(menuName = "TestingLab/Lesson")]
public class LessonData : ScriptableObject
{
public string title;
public string linkedModule = "Software Engineering";
public string[] codeLines;
public LessonStep[] steps;
}
