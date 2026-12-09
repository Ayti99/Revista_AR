using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InteraccionDinosARController : MonoBehaviour
{
    public static InteraccionDinosARController Instancia { get; private set; }

    public enum TipoInteraccion
    {
        Animacion,
        Sonido
    }

    [Serializable]
    public class PerfilDinosaurioAR
    {
        [Tooltip("Nombre del dinosaurio, ej: T-Rex o Triceratops")]
        public string nombreDino;

        [Tooltip("Arrastra aquí el mismo modeloFBX que usa DetectarModelo")]
        public GameObject modeloFBX;

        public TipoInteraccion tipoInteraccion = TipoInteraccion.Animacion;

        [Header("Animación (5 dinosaurios)")]
        public Animator animator;
        [Tooltip("Nombre del Trigger en el Animator (si usas Trigger)")]
        public string nombreTriggerAnimacion = "Interactuar";
        [Tooltip("Nombre exacto del estado en el Animator (opcional, si usas Play)")]
        public string nombreEstadoAnimacion = "";

        [Header("Sonido (5 dinosaurios)")]
        public AudioSource audioSource;
        public AudioClip clipSonido;
        public bool detenerSonidoAnterior = true;

        [Header("Texto Opcional")]
        public string textoBotonPersonalizado = "";
        public string mensajeFeedback = "";
    }

    [Header("Botón y UI")]
    public Button botonInteraccion;
    public TMP_Text textoBoton;
    public TMP_Text textoFeedback;

    [Header("Easter Egg Triceratops")]
    public EasterEgg easterEgg;
    [Tooltip("Nombre Dino Triceratops")]
    public int indiceTriceratops = 0;
    public string nombreDinoTriceratops = "Triceratops";

    [Header("10 Dinosaurios (índices 0 a 9)")]
    public PerfilDinosaurioAR[] dinosaurios = new PerfilDinosaurioAR[10];

    private int indiceDinoActivo = -1;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;

        if (botonInteraccion != null)
        {
            botonInteraccion.onClick.RemoveAllListeners();
            botonInteraccion.onClick.AddListener(EjecutarInteraccionActual);
            botonInteraccion.interactable = false;
        }

        if (textoFeedback != null)
        {
            textoFeedback.text = "Escanea un marcador de dinosaurio para interactuar";
        }
    }

    public void NotificarTargetEncontrado(int indice)
    {
        if (indice < 0 || indice >= dinosaurios.Length) return;
        indiceDinoActivo = indice;
        ActualizarEstadoBoton();
    }

    public void NotificarTargetPerdido(int indice)
    {
        if (indiceDinoActivo == indice)
        {
            indiceDinoActivo = BuscarPrimerModeloActivo();
            ActualizarEstadoBoton();
        }
    }

    private int BuscarPrimerModeloActivo()
    {
        for (int i = 0; i < dinosaurios.Length; i++)
        {
            if (dinosaurios[i] != null &&
                dinosaurios[i].modeloFBX != null &&
                dinosaurios[i].modeloFBX.activeInHierarchy)
            {
                return i;
            }
        }
        return -1;
    }

    private void ActualizarEstadoBoton()
    {
        bool hayDino = indiceDinoActivo >= 0 && indiceDinoActivo < dinosaurios.Length;

        if (botonInteraccion != null)
        {
            botonInteraccion.interactable = hayDino;
        }

        if (!hayDino)
        {
            if (textoBoton != null) textoBoton.text = "Interactuar";
            if (textoFeedback != null) textoFeedback.text = "Escanear";
            return;
        }

        PerfilDinosaurioAR dino = dinosaurios[indiceDinoActivo];

        if (textoBoton != null)
        {
            if (!string.IsNullOrEmpty(dino.textoBotonPersonalizado))
            {
                textoBoton.text = dino.textoBotonPersonalizado;
            }
            else
            {
                textoBoton.text = dino.tipoInteraccion == TipoInteraccion.Animacion
                    ? "Animar"
                    : "Sonido";
            }
        }

        if (textoFeedback != null)
        {
            textoFeedback.text = $"{dino.nombreDino} listo.";
        }
    }

    public void EjecutarInteraccionActual()
    {
        if (indiceDinoActivo < 0 || indiceDinoActivo >= dinosaurios.Length)
        {
            MostrarFeedback("No hay ningún dinosaurio activo en pantalla.");
            return;
        }

        PerfilDinosaurioAR dino = dinosaurios[indiceDinoActivo];

        // Cuenta pulsaciones solo cuando el dinosaurio activo es el Triceratops
        bool esTriceratopsPorIndice = indiceDinoActivo == indiceTriceratops;
        bool esTriceratopsPorNombre = !string.IsNullOrEmpty(dino.nombreDino) &&
        dino.nombreDino.Trim().Equals(nombreDinoTriceratops.Trim(), StringComparison.OrdinalIgnoreCase);
        if (easterEgg != null && (esTriceratopsPorIndice || esTriceratopsPorNombre))
        {
            easterEgg.RegistrarInteraccionTriceratops();
        }

        if (dino.tipoInteraccion == TipoInteraccion.Animacion)
        {
            DispararAnimacion(dino);
        }
        else
        {
            DispararSonido(dino);
        }
    }

    private void DispararAnimacion(PerfilDinosaurioAR dino)
    {
        if (dino.animator == null)
        {
            MostrarFeedback($"Falta asignar el Animator de {dino.nombreDino}.");
            return;
        }

        if (!dino.animator.enabled)
        {
            dino.animator.enabled = true;
        }

        if (!string.IsNullOrEmpty(dino.nombreEstadoAnimacion))
        {
            dino.animator.Play(dino.nombreEstadoAnimacion, 0, 0f);
        }
        else if (!string.IsNullOrEmpty(dino.nombreTriggerAnimacion))
        {
            dino.animator.ResetTrigger(dino.nombreTriggerAnimacion);
            dino.animator.SetTrigger(dino.nombreTriggerAnimacion);
        }

        string msg = !string.IsNullOrEmpty(dino.mensajeFeedback)
            ? dino.mensajeFeedback
            : $"¡{dino.nombreDino} animando!";
        MostrarFeedback(msg);
    }

    private void DispararSonido(PerfilDinosaurioAR dino)
    {
        if (dino.audioSource == null)
        {
            MostrarFeedback($"Falta asignar el AudioSource de {dino.nombreDino}.");
            return;
        }

        if (dino.clipSonido == null)
        {
            MostrarFeedback($"Aún no hay sonido asignado para {dino.nombreDino}.");
            return;
        }

        if (dino.detenerSonidoAnterior && dino.audioSource.isPlaying)
        {
            dino.audioSource.Stop();
        }

        float volumenEfectos = AudioManager.Instancia != null
            ? AudioManager.Instancia.ObtenerVolumenEfectosFinal()
            : (PlayerPrefs.GetInt("Config_EfectosActivos", 1) == 1
                ? PlayerPrefs.GetFloat("Config_VolumenEfectos", 1f)
                : 0f);

        dino.audioSource.PlayOneShot(dino.clipSonido, volumenEfectos);

        string msg = !string.IsNullOrEmpty(dino.mensajeFeedback)
            ? dino.mensajeFeedback
            : $"Sonido de {dino.nombreDino}.";
        MostrarFeedback(msg);
    }

    private void MostrarFeedback(string mensaje)
    {
        if (textoFeedback != null)
        {
            textoFeedback.text = mensaje;
        }
    }
}