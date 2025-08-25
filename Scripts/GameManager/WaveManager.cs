using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WaveManager : MonoBehaviour
{
    public Slider waveProgressBar;
    public GameObject winUI;
    public GameObject finalWave;
    public bool isGameover = false;// Biến kiểm tra thắng/thua

    private int _zombiesDefeated = 0;// Zombie đã bị tiêu diệt
    private bool _finalWaveTriggered = false; // Kiểm tra đã kích hoạt tổng tấn công chưa
    
    private void Start()
    {
        waveProgressBar.maxValue = ZombieSpawner.ins.totalZombies - ZombieSpawner.ins.finalTotalAttack;//Số zombie max value để đầy slider
        waveProgressBar.value = 0;
    }

    public void UpdateWaveProgress()
    {
        _zombiesDefeated++;
        waveProgressBar.value = Mathf.Min(_zombiesDefeated, waveProgressBar.maxValue);// Chỉ hiển thị tối đa số zombie trên thanh tiến trình

        //Debug.Log("Zombies Defeated: " + _zombiesDefeated + " / " + ZombieSpawner.ins.totalZombies);

        // Khi tiêu diệt đến zombie thứ 15, kích hoạt tổng tấn công
        if ((_zombiesDefeated == ZombieSpawner.ins.totalZombies - ZombieSpawner.ins.finalTotalAttack) && !_finalWaveTriggered)
        {
            _finalWaveTriggered=true;
            StartCoroutine(ShowFinalWave());
            ZombieSpawner.ins.FinalAttack();
        }

        if (_zombiesDefeated >= ZombieSpawner.ins.totalZombies)
        {
            WinGame();
        }
    }

    private IEnumerator ShowFinalWave()
    {
        finalWave.SetActive(true);
        yield return new WaitForSeconds(2f);
        finalWave.SetActive(false);
    }

    public void WinGame()
    {
        isGameover=true;
        winUI.SetActive(true);
        AudioController1.Instance.StopMusic();
    }
}
