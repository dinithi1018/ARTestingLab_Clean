using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class Question
{
    public string q;
    public string[] options;
    public int correct;
    public string why;
}

[System.Serializable]
public class QuestionSet
{
    public Question[] questions;
}

public class QuizManager : MonoBehaviour
{
    public static event System.Action<bool> OnAnswered;

    public bool startFromAppState = true;
    public GameObject quizPanel;
    public TextMeshProUGUI questionText, feedbackText, progressText;
    public Button[] optionButtons;
    public Button nextButton;

    private QuestionSet set;
    private List<Question> current = new List<Question>();
    private int index, score;
    private string mode;

    void Awake()
    {
        TextAsset file = Resources.Load<TextAsset>("questions");
        if (file == null)
        {
            Debug.LogError("questions.json was not found in Assets/Resources");
            return;
        }
        set = JsonUtility.FromJson<QuestionSet>(file.text);
    }

    void Start()
    {
        if (startFromAppState)
        {
            if (AppState.QuizMode == "post") StartPost(); else StartPre();
        }
        else
        {
            quizPanel.SetActive(false);
        }
    }

    public void StartPre() { StartQuiz("pre", Range(0, 10)); }
    public void StartPost() { StartQuiz("post", Range(10, 10)); }
    public void StartChallenge() { StartQuiz("challenge", new int[] { 20, 21, 22 }); }

    int[] Range(int from, int count)
    {
        int[] a = new int[count];
        for (int i = 0; i < count; i++) a[i] = from + i;
        return a;
    }

    void StartQuiz(string m, int[] indexes)
    {
        if (set == null || set.questions == null) return;
        mode = m;
        current.Clear();
        foreach (int i in indexes)
        {
            if (i < set.questions.Length) current.Add(set.questions[i]);
        }
        index = 0;
        score = 0;
        quizPanel.SetActive(true);
        Show();
    }

    void Show()
    {
        Question q = current[index];
        questionText.text = q.q;
        progressText.text = (index + 1) + " / " + current.Count;
        feedbackText.text = "";
        nextButton.gameObject.SetActive(false);

        for (int i = 0; i < optionButtons.Length; i++)
        {
            int choice = i;
            bool used = i < q.options.Length;
            optionButtons[i].gameObject.SetActive(used);
            optionButtons[i].interactable = true;
            if (used)
            {
                optionButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = q.options[i];
            }
            optionButtons[i].onClick.RemoveAllListeners();
            optionButtons[i].onClick.AddListener(() => Answer(choice));
        }
    }

    void Answer(int choice)
    {
        Question q = current[index];
        bool ok = choice == q.correct;
        if (ok) score++;

        string message;
        if (ok)
            message = "Correct. " + q.why;
        else
            message = "Not quite. The answer is: " + q.options[q.correct] + ". " + q.why;
        feedbackText.text = message;

        foreach (Button b in optionButtons) b.interactable = false;
        nextButton.gameObject.SetActive(true);
        if (OnAnswered != null) OnAnswered(ok);
    }

    public void Next()
    {
        index++;
        if (index >= current.Count) Finish(); else Show();
    }

    public void Close()
    {
        quizPanel.SetActive(false);
    }

    void Finish()
    {
        if (mode == "challenge")
        {
            quizPanel.SetActive(false);
            return;
        }
        ScoreStore.Save(mode, score, current.Count);
        SceneManager.LoadScene("Results");
    }
}