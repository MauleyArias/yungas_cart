using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseManagerComplete : MonoBehaviour
{
    public GameObject panelPausa;
    public Button botonPausa;
    public Slider sliderMusica;
    public Slider sliderEfectos;
    public AudioSource musicaGameplay;
    public AudioSource efectosGameplay;
    public AudioSource musicaPausa;

    private bool juegoPausado = false;
    private float volumenMusica = 0.7f;
    private float volumenEfectos = 0.8f;

    void Start()
    {
        CargarConfiguracionAudio();

        if (sliderMusica != null)
        {
            sliderMusica.value = volumenMusica;
            sliderMusica.onValueChanged.AddListener(SetVolumenMusica);
        }

        if (sliderEfectos != null)
        {
            sliderEfectos.value = volumenEfectos;
            sliderEfectos.onValueChanged.AddListener(SetVolumenEfectos);
        }

        ReanudarJuego();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePausa();
        }
    }

    public void TogglePausa()
    {
        if (juegoPausado)
        {
            ReanudarJuego();
        }
        else
        {
            PausarJuego();
        }
    }

    void PausarJuego()
    {
        juegoPausado = true;
        Time.timeScale = 0f;

        if (panelPausa != null)
            panelPausa.SetActive(true);

        if (botonPausa != null)
            botonPausa.interactable = false;

        if (musicaGameplay != null)
            musicaGameplay.Pause();

        if (efectosGameplay != null)
            efectosGameplay.Pause();

        if (musicaPausa != null && !musicaPausa.isPlaying)
            musicaPausa.Play();
    }

    void ReanudarJuego()
    {
        juegoPausado = false;
        Time.timeScale = 1f;

        if (panelPausa != null)
            panelPausa.SetActive(false);

        if (botonPausa != null)
            botonPausa.interactable = true;

        if (musicaGameplay != null && !musicaGameplay.isPlaying)
            musicaGameplay.Play();

        if (efectosGameplay != null)
            efectosGameplay.UnPause();

        if (musicaPausa != null && musicaPausa.isPlaying)
            musicaPausa.Stop();
    }

    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VolverAlMenuPrincipal()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void SetVolumenMusica(float volumen)
    {
        volumenMusica = Mathf.Clamp01(volumen);

        if (musicaGameplay != null)
            musicaGameplay.volume = volumenMusica;

        if (musicaPausa != null)
            musicaPausa.volume = volumenMusica;

        PlayerPrefs.SetFloat("MusicVolume", volumenMusica);
        PlayerPrefs.Save();
    }

    public void SetVolumenEfectos(float volumen)
    {
        volumenEfectos = Mathf.Clamp01(volumen);

        if (efectosGameplay != null)
            efectosGameplay.volume = volumenEfectos;

        PlayerPrefs.SetFloat("EffectsVolume", volumenEfectos);
        PlayerPrefs.Save();
    }

    private void CargarConfiguracionAudio()
    {
        volumenMusica = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        volumenEfectos = PlayerPrefs.GetFloat("EffectsVolume", 0.8f);

        SetVolumenMusica(volumenMusica);
        SetVolumenEfectos(volumenEfectos);
    }
}