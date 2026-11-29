using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class UIVolume : MonoBehaviour
{
    public AudioMixer audioMixer;
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sFXVolvumeSlider;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        SetAudio();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetAudio()
    {
        float tempFloat = 0;
        audioMixer.GetFloat("MasterVolume", out tempFloat);
        masterVolumeSlider.SetValueWithoutNotify(Mathf.Pow(10.0f, tempFloat / 20.0f));

        audioMixer.GetFloat("SFXVolume", out tempFloat);
        sFXVolvumeSlider.SetValueWithoutNotify(Mathf.Pow(10.0f, tempFloat / 20.0f));

        audioMixer.GetFloat("MusicVolume", out tempFloat);
        musicVolumeSlider.SetValueWithoutNotify(Mathf.Pow(10.0f, tempFloat / 20.0f));
    }


    //When the player changes the Master slider, adjust the Master volume
    public void OnMasterVolumeChange()
    {
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(masterVolumeSlider.value) * 20);
    }
    //When the player changes the SFX slider, adjust the SFX volume
    public void OnSFXVolumeChange()
    {
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(sFXVolvumeSlider.value) * 20);
    }
    //When the player changes the music slider, adjust the music volume
    public void OnMusicVolumeChange()
    {
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(musicVolumeSlider.value) * 20);
    }
}
