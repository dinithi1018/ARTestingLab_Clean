using UnityEngine;
public class SoundFx : MonoBehaviour
{
public static SoundFx instance;
public AudioSource source;
public AudioClip stepClip, correctClip, wrongClip;
void Awake() { instance = this; }
void Play(AudioClip clip)
{
if (source != null && clip != null) source.PlayOneShot(clip);
}
public void PlayStep() { Play(stepClip); }
public void PlayCorrect() { Play(correctClip); }
public void PlayWrong() { Play(wrongClip); }
}