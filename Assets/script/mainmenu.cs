using UnityEngine;
using UnityEngine.SceneManagement;

public class mainmenu : MonoBehaviour
{
    public GameObject menuopciones;
    public GameObject menuprincipal;
    public GameObject menucontroles;

    void Start()
    {
        abrirprincipal();
    }

    public void abriropciones()
    {
        menuprincipal.SetActive(false);
        menucontroles.SetActive(false);
        menuopciones.SetActive(true);
    }

    public void abrircontroles()
    {
        menuprincipal.SetActive(false);
        menuopciones.SetActive(false);
        menucontroles.SetActive(true);
    }

    public void abrirprincipal()
    {
        if (menuopciones != null) menuopciones.SetActive(false);
        if (menucontroles != null) menucontroles.SetActive(false);
        if (menuprincipal != null) menuprincipal.SetActive(true);
    }

    public void salirjuego()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void iniciarjuego()
    {
        SceneManager.LoadScene("Mapa 1");
    }
}