using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelSelectUI : MonoBehaviour
{
    public GameObject buttonPrefab; // Assign LevelButton prefab
    public Transform buttonContainer; // Assign Content GameObject

    void Start()
    {
        foreach (var level in LevelManager.Levels)
        {
            GameObject btn = Instantiate(buttonPrefab, buttonContainer);
            TMP_Text text = btn.GetComponentInChildren<TMP_Text>();
            text.text = level;

            Button button = btn.GetComponent<Button>();
            string levelName = level; // Avoid closure bug
            button.onClick.AddListener(() => SceneManager.LoadScene(levelName));
        }
    }

    public void OnBackPressed()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
