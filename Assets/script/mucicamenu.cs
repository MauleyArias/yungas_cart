using UnityEngine;
using UnityEngine.UI;

public class MenuMusicManager : MonoBehaviour
{
    public AudioSource musicAudioSource;
    public AudioClip menuMusic;
    public Slider volumeSlider;
    public float musicVolume = 0.7f;

    void Start()
    {
        ConfigurarMusica();
        ConfigurarSlider();
    }

    void ConfigurarMusica()
    {
        if (musicAudioSource != null && menuMusic != null)
        {
            musicAudioSource.clip = menuMusic;
            musicAudioSource.loop = true;
            musicAudioSource.volume = musicVolume;
            musicAudioSource.Play();
        }
    }

    void ConfigurarSlider()
    {
        if (volumeSlider != null)
        {
            if (PlayerPrefs.HasKey("MusicVolume"))
            {
                musicVolume = PlayerPrefs.GetFloat("MusicVolume");
            }

            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.value = musicVolume;
            volumeSlider.onValueChanged.AddListener(SetMusicVolume);
        }
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);

        if (musicAudioSource != null)
        {
            musicAudioSource.volume = musicVolume;
        }

        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.Save();
    }
}