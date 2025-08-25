using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioController1 : MonoBehaviour
{
    public static AudioController1 Instance;
    public AudioSource backgroundAudio;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Giữ lại khi đổi scene
            backgroundAudio.Stop(); // Ngăn nhạc chạy khi scene mới load
        }
        else
        {
            Destroy(gameObject);// Tránh trùng lặp
        }
    }

    private void Start()
    {
        backgroundAudio = GetComponent<AudioSource>();
    }

    public void PlayMusic()
    {
        if (backgroundAudio!= null && !backgroundAudio.isPlaying)
        {
            backgroundAudio.Play();
        }
    }

    public void StopMusic()
    {
        backgroundAudio.Stop();
    }

    public void PauseMusic()
    {
        if (backgroundAudio != null)
        {
            backgroundAudio.Pause();
        }
    }

}
