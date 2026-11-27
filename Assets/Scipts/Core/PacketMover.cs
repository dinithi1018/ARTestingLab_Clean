using UnityEngine;
public class PacketMover : MonoBehaviour
{
public Vector3 from; // local position to start from
public Vector3 to; // local position to end at
public float duration = 1.5f;
private float t;
void OnEnable()
{
t = 0f;
transform.localPosition = from;
}
void Update()
{
t += Time.deltaTime / duration;
if (t > 1f) t = 0f;
transform.localPosition = Vector3.Lerp(from, to, t);
}
}