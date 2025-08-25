using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager instance;
    public TextMeshProUGUI[] cooldownText;
    public float displayTime = 1f;
    public GameObject startCooldown;
    public GameObject zombieBackground;
    public GameObject tussock;
    public GameObject gameoverUI;
    public GameObject optionMenu;

    public Button[] plantButtons; //Các button để quản lí 

    private bool _canOpenMenu = false;// Chặn mở menu khi countdown chưa xong
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        
        StartCoroutine(CountdownCoroutine());
        StartCoroutine(StartZombieBackground());
    }

    private IEnumerator CountdownCoroutine()
    {
        // Ẩn tất cả text trước khi bắt đầu
        foreach (var text in cooldownText)
        {
            text.gameObject.SetActive(false);
        }

        for (int i = 0; i < cooldownText.Length; i++)
        {
            cooldownText[i].gameObject.SetActive(true);
            yield return new WaitForSeconds(displayTime);
            cooldownText[i].gameObject.SetActive(false);
        }
        startCooldown.SetActive(false);
        _canOpenMenu = true;// Cho phép mở menu sau khi cooldown xong
        SetPlantButtonIntertable(true);
        AudioController1.Instance.PlayMusic();
    }

    private IEnumerator StartZombieBackground()
    {
        SetPlantButtonIntertable(false);
        yield return new WaitForSeconds(4);
        zombieBackground.SetActive(false);
        tussock.SetActive(true);
    }

    public void GameOver()
    {
        gameoverUI.SetActive(true);
        Time.timeScale = 0; // Dừng mọi hoạt động trong game
        AudioController1.Instance.StopMusic();
    }

    public void Menu()
    {
        if (!_canOpenMenu) return;  // Nếu chưa hết cooldown thì không mở menu

        if (optionMenu != null)
        {
            optionMenu.SetActive(true);
        }
        Time.timeScale = 0;
        AudioController1.Instance.PauseMusic();
    }

    public void ContinueGame()
    {
        if (optionMenu != null)
        {
            optionMenu.SetActive(false);
        }
        Time.timeScale = 1;
        AudioController1.Instance.PlayMusic();
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MenuUI");
    }

    public void Replay()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);// Load lại scene hiện tại
    }

    private void SetPlantButtonIntertable(bool state)
    {
        foreach (var button in plantButtons)
        {
            if (button != null)
            {
                button.interactable = state;
            }
        }
    }
}
