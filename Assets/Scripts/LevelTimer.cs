using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelTimer : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    private float timer = 0f;
    private bool isTiming = true;

    void Start()
    {
        timer = 0f;
        isTiming = true;
    }

    void Update()
    {
        if (!isTiming) return;

        timer += Time.deltaTime;

        int minutes = Mathf.FloorToInt(timer / 60f);
        int seconds = Mathf.FloorToInt(timer % 60f);
        int milliseconds = Mathf.FloorToInt((timer * 1000f) % 1000f);

        timerText.text = $"{minutes:00}:{seconds:00}.{milliseconds:000}";
    }

    public void OnLevelComplete()
    {
        isTiming = false;

        string levelName = SceneManager.GetActiveScene().name;
        string key = "BestTime_" + levelName;

        float best = PlayerPrefs.GetFloat(key, float.MaxValue);
        if (timer < best)
        {
            PlayerPrefs.SetFloat(key, timer);
            PlayerPrefs.Save();
        }
    }
}
