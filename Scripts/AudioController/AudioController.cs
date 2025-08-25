using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AudioController : MonoBehaviour
{
    public Slider audioSlider;
    private AudioSource _audioSoure;

    private void Start()
    {
        _audioSoure = GetComponent<AudioSource>();

        if(audioSlider)
        {
            float saveAudio = PlayerPrefs.GetFloat("Volume", 1.0f);
            audioSlider.value = saveAudio;
            _audioSoure.volume = saveAudio;

            audioSlider.onValueChanged.AddListener(UpdateAudio);
        }
    }

    public void UpdateAudio(float value)
    {
        if(audioSlider)
        {
            _audioSoure.volume = value;
            PlayerPrefs.SetFloat("Volume",value);
        }
    }
    public void StopMucsic()
    {
        if(_audioSoure)
        {
            _audioSoure.Stop();
        }
    }
}
