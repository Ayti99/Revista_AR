using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instancia { get; private set; }

    [Header("Música de Fondo")]
    public AudioSource fuenteMusica;
    public AudioClip clipMusicaFondo;

    // Claves de PlayerPrefs
    private const string KEY_VOL_MUSICA = "Config_VolumenMusica";
    private const string KEY_VOL_EFECTOS = "Config_VolumenEfectos";
    private const string KEY_MUSICA_ON = "Config_MusicaActiva";
    private const string KEY_EFECTOS_ON = "Config_EfectosActivos";

    public float VolumenMusica { get; private set; } = 0.5f;
    public float VolumenEfectos { get; private set; } = 1.0f;
    public bool MusicaActiva { get; private set; } = true;
    public bool EfectosActivos { get; private set; } = true;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);

        CargarConfiguracionAudio();
        InicializarMusica();
    }

    private void CargarConfiguracionAudio()
    {
        VolumenMusica = PlayerPrefs.GetFloat(KEY_VOL_MUSICA, 0.5f);
        VolumenEfectos = PlayerPrefs.GetFloat(KEY_VOL_EFECTOS, 1.0f);
        MusicaActiva = PlayerPrefs.GetInt(KEY_MUSICA_ON, 1) == 1;
        EfectosActivos = PlayerPrefs.GetInt(KEY_EFECTOS_ON, 1) == 1;

        AplicarEstadoMusica();
    }

    private void InicializarMusica()
    {
        if (fuenteMusica == null)
        {
            fuenteMusica = GetComponent<AudioSource>();
        }
        
        if (fuenteMusica == null) return;
        
        fuenteMusica.loop = true;
        fuenteMusica.playOnAwake = false;
        
        if (clipMusicaFondo != null && fuenteMusica.clip != clipMusicaFondo)
        {
            fuenteMusica.clip = clipMusicaFondo;
        }
        
        AplicarEstadoMusica();
        
        if (MusicaActiva && fuenteMusica.clip != null && !fuenteMusica.isPlaying)
        {
            fuenteMusica.Play();
        }
    }
    
    public void RestablecerValoresPorDefecto()
    {
        EstablecerVolumenMusica(0.5f);
        EstablecerVolumenEfectos(1.0f);
        EstablecerMusicaActiva(true);
        EstablecerEfectosActivos(true);
    }
    
    public void EstablecerVolumenMusica(float nuevoVolumen)
    {
        VolumenMusica = Mathf.Clamp01(nuevoVolumen);
        PlayerPrefs.SetFloat(KEY_VOL_MUSICA, VolumenMusica);
        PlayerPrefs.Save();
        AplicarEstadoMusica();
    }

    public void EstablecerVolumenEfectos(float nuevoVolumen)
    {
        VolumenEfectos = Mathf.Clamp01(nuevoVolumen);
        PlayerPrefs.SetFloat(KEY_VOL_EFECTOS, VolumenEfectos);
        PlayerPrefs.Save();
    }

    public void EstablecerMusicaActiva(bool activa)
    {
        MusicaActiva = activa;
        PlayerPrefs.SetInt(KEY_MUSICA_ON, MusicaActiva ? 1 : 0);
        PlayerPrefs.Save();
        AplicarEstadoMusica();
    }

    public void AlternarMusica()
    {
        EstablecerMusicaActiva(!MusicaActiva);
    }

    public void EstablecerEfectosActivos(bool activos)
    {
        EfectosActivos = activos;
        PlayerPrefs.SetInt(KEY_EFECTOS_ON, EfectosActivos ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void AlternarEfectos()
    {
        EstablecerEfectosActivos(!EfectosActivos);
    }

    // Volumen final que deben usar los sonidos de dinosaurios / efectos
    public float ObtenerVolumenEfectosFinal()
    {
        return EfectosActivos ? VolumenEfectos : 0f;
    }

    private void AplicarEstadoMusica()
    {
        if (fuenteMusica == null) return;

        fuenteMusica.mute = !MusicaActiva;
        fuenteMusica.volume = MusicaActiva ? VolumenMusica : 0f;

        if (MusicaActiva && fuenteMusica.clip != null && !fuenteMusica.isPlaying)
        {
            fuenteMusica.Play();
        }
    }
}