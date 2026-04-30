using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameplayAudioManager : MonoBehaviour
{
    public AudioSource gameplayMusicSource;
    public AudioClip gameplayMusic;
    public AudioSource ambientSource;
    public AudioClip windSound;
    public Slider sliderVolumenMusica;
    public Slider sliderVolumenAmbiente;
    public TextMeshProUGUI textoPorcentajeMusica;
    public TextMeshProUGUI textoPorcentajeAmbiente;

    private float musicVolume = 0.6f;
    private float ambientVolume = 0.3f;

    void Start()
    {
        CargarConfiguracionAudio();
        ConfigurarSliders();

        if (gameplayMusicSource != null && gameplayMusic != null)
        {
            gameplayMusicSource.clip = gameplayMusic;
            gameplayMusicSource.loop = true;
            gameplayMusicSource.volume = musicVolume;
            gameplayMusicSource.Play();
        }

        if (ambientSource != null && windSound != null)
        {
            ambientSource.clip = windSound;
            ambientSource.loop = true;
            ambientSource.volume = ambientVolume;
            ambientSource.Play();
        }
    }

    void ConfigurarSliders()
    {
        if (sliderVolumenMusica != null)
        {
            sliderVolumenMusica.minValue = 0f;
            sliderVolumenMusica.maxValue = 1f;
            sliderVolumenMusica.value = musicVolume;
            sliderVolumenMusica.onValueChanged.AddListener(SetVolumenMusica);
            ActualizarTextoPorcentajeMusica();
        }

        if (sliderVolumenAmbiente != null)
        {
            sliderVolumenAmbiente.minValue = 0f;
            sliderVolumenAmbiente.maxValue = 1f;
            sliderVolumenAmbiente.value = ambientVolume;
            sliderVolumenAmbiente.onValueChanged.AddListener(SetVolumenAmbiente);
            ActualizarTextoPorcentajeAmbiente();
        }
    }

    public void SetVolumenMusica(float volumen)
    {
        musicVolume = Mathf.Clamp01(volumen);

        if (gameplayMusicSource != null)
        {
            gameplayMusicSource.volume = musicVolume;
        }

        ActualizarTextoPorcentajeMusica();
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.Save();
    }

    public void SetVolumenAmbiente(float volumen)
    {
        ambientVolume = Mathf.Clamp01(volumen);

        if (ambientSource != null)
        {
            ambientSource.volume = ambientVolume;
        }

        ActualizarTextoPorcentajeAmbiente();
        PlayerPrefs.SetFloat("AmbientVolume", ambientVolume);
        PlayerPrefs.Save();
    }

    void ActualizarTextoPorcentajeMusica()
    {
        if (textoPorcentajeMusica != null)
        {
            textoPorcentajeMusica.text = $"{Mathf.RoundToInt(musicVolume * 100)}%";
        }
    }

    void ActualizarTextoPorcentajeAmbiente()
    {
        if (textoPorcentajeAmbiente != null)
        {
            textoPorcentajeAmbiente.text = $"{Mathf.RoundToInt(ambientVolume * 100)}%";
        }
    }

    void CargarConfiguracionAudio()
    {
        if (PlayerPrefs.HasKey("MusicVolume"))
        {
            musicVolume = PlayerPrefs.GetFloat("MusicVolume");
        }

        if (PlayerPrefs.HasKey("AmbientVolume"))
        {
            ambientVolume = PlayerPrefs.GetFloat("AmbientVolume");
        }
    }

    public void PausarMusicaGameplay()
    {
        if (gameplayMusicSource != null)
        {
            gameplayMusicSource.Pause();
        }
    }

    public void ReanudarMusicaGameplay()
    {
        if (gameplayMusicSource != null && !gameplayMusicSource.isPlaying)
        {
            gameplayMusicSource.Play();
        }
    }

    public void CambiarMusica(AudioClip nuevaMusica)
    {
        if (gameplayMusicSource != null)
        {
            gameplayMusicSource.Stop();
            gameplayMusicSource.clip = nuevaMusica;
            gameplayMusicSource.Play();
        }
    }
}