using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public Button[] levelButtons;

    private void Start()
    {
        int unlockedLevels = PlayerPrefs.GetInt("UnlockedLevels", 1); // Lưu số màn chơi đã mở khóa

        // Duyệt qua các button level
        for (int i = 0; i < levelButtons.Length; i++)
        {
            if (i + 1 <= unlockedLevels)
            {
                levelButtons[i].interactable = true;
            }
            else
            {
                levelButtons[i].interactable = false;
            }
        }
    }

    public void LoadLevel(int levelIndex)
    {
        SceneManager.LoadScene("Gameplay" + levelIndex);
    }
}
