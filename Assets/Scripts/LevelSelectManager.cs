
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelectManager : MonoBehaviour
{
    [Header("Level Buttons")]
    [SerializeField] private Button[] levelButtons;

    [Header("Scene Names")]
    [SerializeField] private string[] levelScenes;

    private void Start()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelNumber = i + 1;

            // Enable only unlocked levels
            levelButtons[i].interactable =
                levelNumber <= unlockedLevel;

            // Connect button to its level
            int sceneIndex = i;

            levelButtons[i].onClick.RemoveAllListeners();

            levelButtons[i].onClick.AddListener(() =>
            {
                SceneManager.LoadScene(levelScenes[sceneIndex]);
            });
        }
    }
}
