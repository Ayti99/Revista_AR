using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ProgresoRevista : MonoBehaviour
{
    public static ProgresoRevista Instancia;

    [Header("Configuración del Progreso")]
    public int totalDinosaurios = 10;
    public Slider barraProgreso;
    public TextMeshProUGUI textoPorcentaje;

    private string usuarioActual;

    void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
        }
        else
        {
            Destroy(gameObject);
        }

        // Lee qué usuario está activo en esta sesión
        usuarioActual = PlayerPrefs.GetString("UsuarioActual", "invitado");
    }

    void Start()
    {
        if (barraProgreso != null)
        {
            barraProgreso.minValue = 0f;
            barraProgreso.maxValue = 1f;
        }

        RecalcularProgreso();
    }

    // --- LLAVES ÚNICAS POR USUARIO ---
    private string ObtenerLlaveEscaneo(int indiceDino)
    {
        return usuarioActual + "_DinoEscaneado_" + indiceDino;
    }

    private string ObtenerLlaveQuizCompletado(int indiceDino)
    {
        return usuarioActual + "_DinoQuizCompletado_" + indiceDino;
    }

    private string ObtenerLlaveQuizAciertos(int indiceDino)
    {
        return usuarioActual + "_DinoQuizAciertos_" + indiceDino;
    }

    // --- 1. ESCANEO DE IMAGE TARGETS ---
    public void RegistrarDinosaurioEscaneado(int indiceDinosaurio)
    {
        if (indiceDinosaurio < 0 || indiceDinosaurio >= totalDinosaurios) return;

        string clave = ObtenerLlaveEscaneo(indiceDinosaurio);

        if (PlayerPrefs.GetInt(clave, 0) == 0)
        {
            PlayerPrefs.SetInt(clave, 1);
            PlayerPrefs.Save();

            RecalcularProgreso();
            Debug.Log($"[{usuarioActual}] Nuevo dinosaurio escaneado (#{indiceDinosaurio}).");
        }
        else
        {
            Debug.Log($"[{usuarioActual}] El dinosaurio #{indiceDinosaurio} ya estaba registrado.");
        }
    }

    public bool EstaDinosaurioEscaneado(int indiceDinosaurio)
    {
        return PlayerPrefs.GetInt(ObtenerLlaveEscaneo(indiceDinosaurio), 0) == 1;
    }

    // --- 2. FORMULARIOS DE 3 PREGUNTAS POR DINOSAURIO ---
    // Llama a este método al terminar el formulario de un dinosaurio (aciertos de 0 a 3)
    public void RegistrarFormularioDinosaurio(int indiceDinosaurio, int aciertos)
    {
        if (indiceDinosaurio < 0 || indiceDinosaurio >= totalDinosaurios) return;

        PlayerPrefs.SetInt(ObtenerLlaveQuizCompletado(indiceDinosaurio), 1);
        PlayerPrefs.SetInt(ObtenerLlaveQuizAciertos(indiceDinosaurio), aciertos);
        PlayerPrefs.Save();

        Debug.Log($"[{usuarioActual}] Formulario Dino #{indiceDinosaurio} guardado con {aciertos}/3 aciertos.");
    }

    public bool EstaFormularioCompletado(int indiceDinosaurio)
    {
        return PlayerPrefs.GetInt(ObtenerLlaveQuizCompletado(indiceDinosaurio), 0) == 1;
    }

    public int ObtenerAciertosFormulario(int indiceDinosaurio)
    {
        return PlayerPrefs.GetInt(ObtenerLlaveQuizAciertos(indiceDinosaurio), 0);
    }

    // --- ACTUALIZAR SLIDER Y PORCENTAJE ---
    public void RecalcularProgreso()
    {
        int contador = 0;

        for (int i = 0; i < totalDinosaurios; i++)
        {
            if (EstaDinosaurioEscaneado(i))
            {
                contador++;
            }
        }

        float proporcion = (totalDinosaurios > 0) ? (float)contador / totalDinosaurios : 0f;

        if (barraProgreso != null)
        {
            barraProgreso.value = proporcion;
        }

        if (textoPorcentaje != null)
        {
            int porcentaje = Mathf.RoundToInt(proporcion * 100f);
            textoPorcentaje.text = porcentaje + "%";
        }
    }
}