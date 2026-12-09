using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ConfiguracionUIController : MonoBehaviour
{
    [Header("Sliders de Volumen (Min 0, Max 1)")]
    public Slider sliderMusica;
    public TMP_Text textoPorcentajeMusica;
    [Range(0f, 1f)]
    public float volumenInicialMusica = 0.5f; 
    public Slider sliderEfectos;
    public TMP_Text textoPorcentajeEfectos;
    [Range(0f, 1f)]
    public float volumenInicialEfectos = 1.0f; 

    [Header("Botones ON / OFF (Un botón por cada canal)")]
    public Button botonMusicaOnOff;
    public TMP_Text textoBotonMusica;
    public Button botonEfectosOnOff;
    public TMP_Text textoBotonEfectos;

    [Header("Opcional: Mostrar Nombre de Usuario")]
    public TMP_Text textoNombreUsuario;
    public string claveNombreUsuario = "NombreUsuario";

    private void Start()
    {
        float volMusica = AudioManager.Instancia != null
            ? AudioManager.Instancia.VolumenMusica
            : PlayerPrefs.GetFloat("Config_VolumenMusica", volumenInicialMusica);

        float volEfectos = AudioManager.Instancia != null
            ? AudioManager.Instancia.VolumenEfectos
            : PlayerPrefs.GetFloat("Config_VolumenEfectos", volumenInicialEfectos);

        bool musicaOn = AudioManager.Instancia != null
            ? AudioManager.Instancia.MusicaActiva
            : PlayerPrefs.GetInt("Config_MusicaActiva", 1) == 1;

        bool efectosOn = AudioManager.Instancia != null
            ? AudioManager.Instancia.EfectosActivos
            : PlayerPrefs.GetInt("Config_EfectosActivos", 1) == 1;

        if (sliderMusica != null)
        {
            sliderMusica.minValue = 0f;
            sliderMusica.maxValue = 1f;
            sliderMusica.SetValueWithoutNotify(volMusica);
            sliderMusica.onValueChanged.RemoveAllListeners();
            sliderMusica.onValueChanged.AddListener(AlCambiarSliderMusica);
        }

        if (sliderEfectos != null)
        {
            sliderEfectos.minValue = 0f;
            sliderEfectos.maxValue = 1f;
            sliderEfectos.SetValueWithoutNotify(volEfectos);
            sliderEfectos.onValueChanged.RemoveAllListeners();
            sliderEfectos.onValueChanged.AddListener(AlCambiarSliderEfectos);
        }

        ActualizarTextoPorcentaje(textoPorcentajeMusica, volMusica);
        ActualizarTextoPorcentaje(textoPorcentajeEfectos, volEfectos);

        if (botonMusicaOnOff != null)
        {
            botonMusicaOnOff.onClick.RemoveAllListeners();
            botonMusicaOnOff.onClick.AddListener(AlPresionarMusicaOnOff);
        }

        if (botonEfectosOnOff != null)
        {
            botonEfectosOnOff.onClick.RemoveAllListeners();
            botonEfectosOnOff.onClick.AddListener(AlPresionarEfectosOnOff);
        }

        ActualizarTextosBotones(musicaOn, efectosOn);

        if (textoNombreUsuario != null)
        {
            string nombre = PlayerPrefs.GetString(claveNombreUsuario, "Explorador");
            textoNombreUsuario.text = $"Usuario: {nombre}";
        }
    }

    private void AlCambiarSliderMusica(float valor)
    {
        ActualizarTextoPorcentaje(textoPorcentajeMusica, valor);

        if (AudioManager.Instancia != null)
        {
            AudioManager.Instancia.EstablecerVolumenMusica(valor);
        }
        else
        {
            PlayerPrefs.SetFloat("Config_VolumenMusica", valor);
            PlayerPrefs.Save();
        }
    }

    private void AlCambiarSliderEfectos(float valor)
    {
        ActualizarTextoPorcentaje(textoPorcentajeEfectos, valor);

        if (AudioManager.Instancia != null)
        {
            AudioManager.Instancia.EstablecerVolumenEfectos(valor);
        }
        else
        {
            PlayerPrefs.SetFloat("Config_VolumenEfectos", valor);
            PlayerPrefs.Save();
        }
    }

    public void AlPresionarMusicaOnOff()
    {
        bool nuevoEstado;
        if (AudioManager.Instancia != null)
        {
            AudioManager.Instancia.AlternarMusica();
            nuevoEstado = AudioManager.Instancia.MusicaActiva;
        }
        else
        {
            nuevoEstado = PlayerPrefs.GetInt("Config_MusicaActiva", 1) != 1;
            PlayerPrefs.SetInt("Config_MusicaActiva", nuevoEstado ? 1 : 0);
            PlayerPrefs.Save();
        }

        bool efectosActual = AudioManager.Instancia != null
            ? AudioManager.Instancia.EfectosActivos
            : PlayerPrefs.GetInt("Config_EfectosActivos", 1) == 1;

        ActualizarTextosBotones(nuevoEstado, efectosActual);
    }

    public void AlPresionarEfectosOnOff()
    {
        bool nuevoEstado;
        if (AudioManager.Instancia != null)
        {
            AudioManager.Instancia.AlternarEfectos();
            nuevoEstado = AudioManager.Instancia.EfectosActivos;
        }
        else
        {
            nuevoEstado = PlayerPrefs.GetInt("Config_EfectosActivos", 1) != 1;
            PlayerPrefs.SetInt("Config_EfectosActivos", nuevoEstado ? 1 : 0);
            PlayerPrefs.Save();
        }

        bool musicaActual = AudioManager.Instancia != null
            ? AudioManager.Instancia.MusicaActiva
            : PlayerPrefs.GetInt("Config_MusicaActiva", 1) == 1;

        ActualizarTextosBotones(musicaActual, nuevoEstado);
    }

    private void ActualizarTextosBotones(bool musicaOn, bool efectosOn)
    {
        if (textoBotonMusica != null)
        {
            textoBotonMusica.text = musicaOn ? "ON" : "OFF";
        }

        if (textoBotonEfectos != null)
        {
            textoBotonEfectos.text = efectosOn ? "ON" : "OFF";
        }
    }

    private void ActualizarTextoPorcentaje(TMP_Text texto, float valorNormalizado)
    {
        if (texto == null) return;
        int porcentaje = Mathf.RoundToInt(Mathf.Clamp01(valorNormalizado) * 100f);
        texto.text = $"{porcentaje}%";
    }
}