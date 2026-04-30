using UnityEngine;
using UnityEngine.UI;

public class sonidomotor : MonoBehaviour
{
    public AudioSource motorSource;
    public AudioClip motorClip;
    public Slider sliderVolumenMotor;

    public float pitchMinimo = 0.8f; // Ajusta esto
    public float pitchMaximo = 20f;
    public float velocidadMaxima = 30f; // Ajusta esto
    public float volumenMinimo = 0.3f;
    public float volumenMaximo = 0.7f;
    public float suavizado = 2f;
    public float volumenGeneral = 1.0f;

    private BasicKartMovement kartMovement; // Referencia a tu script de movimiento
    private float velocidadActual = 0f;

    void Start()
    {
        // NO intentamos obtener un Rigidbody aquí
        kartMovement = GetComponent<BasicKartMovement>(); // Obtener el script de movimiento

        if (motorSource != null && motorClip != null)
        {
            motorSource.clip = motorClip;
            motorSource.loop = true;
            motorSource.volume = volumenMinimo * volumenGeneral;
            motorSource.Play();
        }

        ConfigurarSlider();
    }

    void ConfigurarSlider()
    {
        if (sliderVolumenMotor != null)
        {
            volumenGeneral = PlayerPrefs.GetFloat("MotorVolume", 1.0f);
            sliderVolumenMotor.value = volumenGeneral;
            sliderVolumenMotor.onValueChanged.AddListener(SetVolumenGeneral);
        }
    }

    void Update()
    {
        // Ahora usamos la referencia a BasicKartMovement
        if (kartMovement != null && motorSource != null)
        {
            velocidadActual = kartMovement.CurrentSpeed; // <-- ¡Aquí leemos la velocidad real del CharacterController!
            ControlarSonidoMotor();
        }
    }

    void ControlarSonidoMotor()
    {
        float factorVelocidad = Mathf.Clamp01(velocidadActual / velocidadMaxima);
        float pitchObjetivo = Mathf.Lerp(pitchMinimo, pitchMaximo, factorVelocidad);
        float volumenObjetivo = Mathf.Lerp(volumenMinimo, volumenMaximo, factorVelocidad) * volumenGeneral;

        motorSource.pitch = Mathf.Lerp(motorSource.pitch, pitchObjetivo, Time.deltaTime * suavizado);
        motorSource.volume = Mathf.Lerp(motorSource.volume, volumenObjetivo, Time.deltaTime * suavizado);
    }

    public void SetVolumenGeneral(float volumen)
    {
        volumenGeneral = Mathf.Clamp01(volumen);
        PlayerPrefs.SetFloat("MotorVolume", volumenGeneral);
        PlayerPrefs.Save();
    }

    public void PausarMotor()
    {
        if (motorSource != null)
            motorSource.Pause();
    }

    public void ReanudarMotor()
    {
        if (motorSource != null && !motorSource.isPlaying)
            motorSource.Play();
    }
}