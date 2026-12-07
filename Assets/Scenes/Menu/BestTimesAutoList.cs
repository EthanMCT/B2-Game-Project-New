using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BestTimesAutoList : MonoBehaviour
{
    public RectTransform container;  // The "BestTimesPanel"
    public GameObject textPrefab;    // A simple TextMeshProUGUI object

    void Start()
    {
        foreach (string levelName in LevelManager.Levels)
        {
            string key = "BestTime_" + levelName;
            float time = PlayerPrefs.GetFloat(key, float.MaxValue);

            string display;
            if (time == float.MaxValue)
            {
                display = $"{levelName}: --:--.---";
            }
            else
            {
                int min = Mathf.FloorToInt(time / 60f);
                int sec = Mathf.FloorToInt(time % 60f);
                int ms = Mathf.FloorToInt((time * 1000) % 1000);
                display = $"{levelName}: {min:00}:{sec:00}.{ms:000}";
            }

            GameObject textObj = Instantiate(textPrefab, container);
            textObj.GetComponent<TextMeshProUGUI>().text = display;
        }
    }
}
