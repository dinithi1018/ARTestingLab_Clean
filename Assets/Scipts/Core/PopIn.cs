using System.Collections;
using UnityEngine;
public class PopIn : MonoBehaviour
{
public float duration = 0.3f;
private Vector3 target;
void Awake() { target = transform.localScale; }
void OnEnable()
{
StopAllCoroutines();
StartCoroutine(Pop());
}
IEnumerator Pop()
{
float t = 0f;
transform.localScale = Vector3.zero;
while (t < duration)
{
t += Time.deltaTime;
float k = Mathf.Clamp01(t / duration);
float bounce = 1f + 0.2f * Mathf.Sin(k * Mathf.PI);
transform.localScale = target * (k * bounce);
yield return null;
}
transform.localScale = target;
}
}