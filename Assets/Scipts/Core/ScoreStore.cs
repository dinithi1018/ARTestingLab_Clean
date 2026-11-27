using UnityEngine;
public static class ScoreStore
{
public static void Save(string mode, int score, int total)
{
PlayerPrefs.SetInt(mode + "Score", score);
PlayerPrefs.SetInt(mode + "Total", total);
PlayerPrefs.Save();
}
public static int Get(string mode) { return PlayerPrefs.GetInt(mode +
"Score", -1); }
public static int Total(string mode) { return PlayerPrefs.GetInt(mode +
"Total", 10); }
public static void Clear()
{
PlayerPrefs.DeleteKey("preScore");
PlayerPrefs.DeleteKey("preTotal");
PlayerPrefs.DeleteKey("postScore");
PlayerPrefs.DeleteKey("postTotal");
PlayerPrefs.DeleteKey("practiceScore");
PlayerPrefs.DeleteKey("practiceTotal");
PlayerPrefs.Save();
}
}