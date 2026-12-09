using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class FormularioDinoController : MonoBehaviour
{
    [Serializable]
    public struct PreguntaVF
    {
        [Tooltip("Déjalo vacío si ya escribiste la pregunta en Texto Pregunta")]
        public string enunciado;
        public bool respuestaCorrecta; // true = Checkmark (Verdadero), false = Tache (Falso)
        public TMP_Text textoPregunta;
        public Button botonVerdadero;
        public Button botonFalso;
        public Image indicadorEstado; // Opcional
    }

    [Header("Identidad y Navegación")]
    [Tooltip("Clave única sin espacios, ej: TRex, Triceratops, Velociraptor")]
    public string dinoId = "TRex";
    public string nombreEscenaTablaLogros = "TablaLogros";
    public Button botonVolver;

    [Header("Preguntas (3 por formulario)")]
    public PreguntaVF[] preguntas = new PreguntaVF[3];
    public Button botonEnviarRespuestas;

    [Header("Retroalimentación Visual")]
    public TMP_Text textoFeedback;
    public Color colorSeleccionado = new Color(0.20f, 0.75f, 0.45f, 1f);
    public Color colorNoSeleccionado = Color.white;
    public Color colorCorrecto = new Color(0.18f, 0.80f, 0.35f, 1f);
    public Color colorIncorrecto = new Color(0.88f, 0.25f, 0.25f, 1f);
    public Color colorNeutral = Color.white;

    private bool?[] respuestasUsuario;

    private void Awake()
    {
        respuestasUsuario = new bool?[preguntas.Length];

        if (textoFeedback != null)
        {
            textoFeedback.text = string.Empty;
            textoFeedback.gameObject.SetActive(false);
        }

        if (botonVolver != null)
        {
            botonVolver.onClick.AddListener(() => SceneManager.LoadScene(nombreEscenaTablaLogros));
        }

        if (botonEnviarRespuestas != null)
        {
            botonEnviarRespuestas.onClick.AddListener(EvaluarRespuestas);
        }

        for (int i = 0; i < preguntas.Length; i++)
        {
            int index = i;
            if (preguntas[i].textoPregunta != null && !string.IsNullOrEmpty(preguntas[i].enunciado))
            {
                preguntas[i].textoPregunta.text = preguntas[i].enunciado;
            }

            if (preguntas[i].botonVerdadero != null)
            {
                preguntas[i].botonVerdadero.onClick.AddListener(() => SeleccionarRespuesta(index, true));
            }

            if (preguntas[i].botonFalso != null)
            {
                preguntas[i].botonFalso.onClick.AddListener(() => SeleccionarRespuesta(index, false));
            }
        }

        RefrescarBotonesSeleccion();
    }

    public void SeleccionarRespuesta(int indicePregunta, bool esVerdadero)
    {
        if (indicePregunta < 0 || indicePregunta >= preguntas.Length) return;

        respuestasUsuario[indicePregunta] = esVerdadero;

        if (preguntas[indicePregunta].indicadorEstado != null)
        {
            preguntas[indicePregunta].indicadorEstado.color = colorNeutral;
        }

        RefrescarBotonesSeleccion();
    }

    private void RefrescarBotonesSeleccion()
    {
        for (int i = 0; i < preguntas.Length; i++)
        {
            bool? sel = respuestasUsuario[i];

            if (preguntas[i].botonVerdadero != null && preguntas[i].botonVerdadero.targetGraphic != null)
            {
                preguntas[i].botonVerdadero.targetGraphic.color = (sel == true) ? colorSeleccionado : colorNoSeleccionado;
            }

            if (preguntas[i].botonFalso != null && preguntas[i].botonFalso.targetGraphic != null)
            {
                preguntas[i].botonFalso.targetGraphic.color = (sel == false) ? colorSeleccionado : colorNoSeleccionado;
            }
        }
    }

    public void EvaluarRespuestas()
    {
        for (int i = 0; i < preguntas.Length; i++)
        {
            if (!respuestasUsuario[i].HasValue)
            {
                MostrarFeedback($"Te falta responder la pregunta {i + 1}.");
                return;
            }
        }

        int aciertos = 0;

        for (int i = 0; i < preguntas.Length; i++)
        {
            bool acerto = respuestasUsuario[i].Value == preguntas[i].respuestaCorrecta;
            if (acerto) aciertos++;

            if (preguntas[i].indicadorEstado != null)
            {
                preguntas[i].indicadorEstado.color = acerto ? colorCorrecto : colorIncorrecto;
            }

            if (preguntas[i].botonVerdadero != null && preguntas[i].botonVerdadero.targetGraphic != null && respuestasUsuario[i] == true)
            {
                preguntas[i].botonVerdadero.targetGraphic.color = acerto ? colorCorrecto : colorIncorrecto;
            }
            if (preguntas[i].botonFalso != null && preguntas[i].botonFalso.targetGraphic != null && respuestasUsuario[i] == false)
            {
                preguntas[i].botonFalso.targetGraphic.color = acerto ? colorCorrecto : colorIncorrecto;
            }
        }

        if (aciertos == preguntas.Length)
        {
            PlayerPrefs.SetInt($"DinoLogro_{dinoId}", 1);
            PlayerPrefs.Save();

            MostrarFeedback($"¡Excelente! {aciertos}/{preguntas.Length} correctas. Logro de {dinoId} desbloqueado.");
            Invoke(nameof(IrATablaLogros), 1.2f);
        }
        else
        {
            MostrarFeedback($"Obtuviste {aciertos}/{preguntas.Length} correctas. Corrige tus respuestas y vuelve a presionar enviar.");
        }
    }

    private void MostrarFeedback(string mensaje)
    {
        if (textoFeedback == null) return;
        textoFeedback.text = mensaje;
        textoFeedback.gameObject.SetActive(true);
    }

    private void IrATablaLogros()
    {
        SceneManager.LoadScene(nombreEscenaTablaLogros);
    }
}