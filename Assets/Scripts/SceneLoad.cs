using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoad : MonoBehaviour
{
    private const string KEY_ESCENA_ANTERIOR = "EscenaAnteriorConfig";

    // INICIO
    public void CambiarAEscenaInicio()
    {
        SceneManager.LoadScene("Inicio");
    }

    // REGISTRO
    public void CambiarAEscenaRegistro()
    {
        SceneManager.LoadScene("Registro");
    }

    // JUEGO AR
    public void CambiarAEscenaJuegoAR()
    {
        SceneManager.LoadScene("JuegoAR");
    }

    // CREDITOS
    public void CambiarAEscenaCreditos()
    {
        SceneManager.LoadScene("Creditos");
    }

    // TABLA DE LOGROS
    public void CambiarAEscenaTablaLogros()
    {
        SceneManager.LoadScene("TablaLogros");
    }

    // CONFIGURACION (guarda automáticamente la escena desde donde se abrió)
    public void CambiarAEscenaConfig()
    {
        string escenaActual = SceneManager.GetActiveScene().name;
        PlayerPrefs.SetString(KEY_ESCENA_ANTERIOR, escenaActual);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Configuracion");
    }

    // ESCENA ANTERIOR CONFIGURACION
    public void CambiarAEscenaAnterior()
    {
        string escenaAnterior = PlayerPrefs.GetString(KEY_ESCENA_ANTERIOR, "JuegoAR");

        if (string.IsNullOrEmpty(escenaAnterior) || escenaAnterior == "Configuracion")
        {
            escenaAnterior = "JuegoAR";
        }

        SceneManager.LoadScene(escenaAnterior);
    }

    // INICIAR NUEVA EXPERIENCIA (borra progreso y manda a Registro)
    public void IniciarNuevaExperiencia()
    {
    // Guardamos temporalmente el audio para no resetear el volumen del usuario
    float volMusica = PlayerPrefs.GetFloat("Config_VolumenMusica", 0.7f);
    float volEfectos = PlayerPrefs.GetFloat("Config_VolumenEfectos", 1.0f);
    int musicaOn = PlayerPrefs.GetInt("Config_MusicaActiva", 1);
    int efectosOn = PlayerPrefs.GetInt("Config_EfectosActivos", 1);

    PlayerPrefs.DeleteAll();

    PlayerPrefs.SetFloat("Config_VolumenMusica", volMusica);
    PlayerPrefs.SetFloat("Config_VolumenEfectos", volEfectos);
    PlayerPrefs.SetInt("Config_MusicaActiva", musicaOn);
    PlayerPrefs.SetInt("Config_EfectosActivos", efectosOn);
    PlayerPrefs.Save();

    SceneManager.LoadScene("Registro");
    }

    public void SalirDeAplicacion()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}