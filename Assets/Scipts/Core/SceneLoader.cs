using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneLoader : MonoBehaviour
{
public void LoadHome() { SceneManager.LoadScene("Home"); }
public void LoadLearn() { SceneManager.LoadScene("Learn"); }
public void LoadResults() { SceneManager.LoadScene("Results"); }
public void StartPreQuiz() { AppState.QuizMode = "pre";
SceneManager.LoadScene("Quiz"); }
public void StartPostQuiz() { AppState.QuizMode = "post";
SceneManager.LoadScene("Quiz"); }
public void StartPracticeQuiz() { AppState.QuizMode = "practice";
SceneManager.LoadScene("Quiz"); }
public void QuitApp() { Application.Quit(); }
}
