using UnityEngine;
public class BugsyReactor : MonoBehaviour
{
public Animator animator;
void OnEnable() { QuizManager.OnAnswered += React; }
void OnDisable() { QuizManager.OnAnswered -= React; }
void React(bool correct)
{
if (animator != null) animator.SetTrigger(correct ? "Caught" :
"Escape");
}
}
