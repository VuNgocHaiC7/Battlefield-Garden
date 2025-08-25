using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CompeletedLevel : MonoBehaviour
{
    public void CompletedLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int unlockedLevels = PlayerPrefs.GetInt("UnlockedLevels", 1);

        if (unlockedLevels <= currentSceneIndex) // Đảm bảo chỉ mở khóa nếu chưa mở trước đó
        {
            PlayerPrefs.SetInt("UnlockedLevels", currentSceneIndex + 1);
            PlayerPrefs.Save();
        }

        SceneManager.LoadScene("OptionMenu");

    }

}
