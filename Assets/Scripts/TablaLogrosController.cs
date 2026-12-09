using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class TablaLogrosController : MonoBehaviour
{
    [Serializable]
    public struct TarjetaDinosaurio
    {
        [Tooltip("Debe coincidir exactamente con dinoId del formulario, ej: TRex")]
        public string dinoId;
        [Tooltip("Nombre exacto de la escena del formulario, ej: Forum_TRex")]
        public string nombreEscenaFormulario;

        [Header("Referencias UI de la Tarjeta")]
        public Button botonTarjeta;       // El botón sobre el panel del dinosaurio
        public TMP_Text textoEstado;      // Tu Text (TMP)_bloqueado
        public Image imagenCandadoCheck;  // Tu Image_candado

        [Header("Sprites de Estado")]
        public Sprite spriteBloqueado;    // Sprite del candado
        public Sprite spriteDesbloqueado; // Sprite del checkmark
    }

    [Header("Encabezado y Navegación")]
    public TMP_Text textoContadorDesbloqueados; // Ej: tu Text (TMP)_1/5
    public int totalObjetivoContador = 5;
    public Button botonVolver;
    public string nombreEscenaVolver = "MenuPrincipal";

    [Header("Textos de Estado")]
    public string textoBloqueado = "Bloqueado";
    public string textoDesbloqueado = "Desbloqueado";

    [Header("Tarjetas Configuradas")]
    public TarjetaDinosaurio[] tarjetas;

    private void Start()
    {
        if (botonVolver != null && !string.IsNullOrEmpty(nombreEscenaVolver))
        {
            botonVolver.onClick.AddListener(() => SceneManager.LoadScene(nombreEscenaVolver));
        }

        ActualizarInterfazLogros();
    }

    public void ActualizarInterfazLogros()
    {
        int desbloqueados = 0;

        for (int i = 0; i < tarjetas.Length; i++)
        {
            TarjetaDinosaurio tarjeta = tarjetas[i];
            bool estaDesbloqueado = !string.IsNullOrEmpty(tarjeta.dinoId) &&
                                    PlayerPrefs.GetInt($"DinoLogro_{tarjeta.dinoId}", 0) == 1;

            if (estaDesbloqueado)
            {
                desbloqueados++;
            }

            if (tarjeta.textoEstado != null)
            {
                tarjeta.textoEstado.text = estaDesbloqueado ? textoDesbloqueado : textoBloqueado;
            }

            if (tarjeta.imagenCandadoCheck != null)
            {
                if (estaDesbloqueado && tarjeta.spriteDesbloqueado != null)
                {
                    tarjeta.imagenCandadoCheck.sprite = tarjeta.spriteDesbloqueado;
                }
                else if (!estaDesbloqueado && tarjeta.spriteBloqueado != null)
                {
                    tarjeta.imagenCandadoCheck.sprite = tarjeta.spriteBloqueado;
                }
            }

            if (tarjeta.botonTarjeta != null)
            {
                string escenaDestino = tarjeta.nombreEscenaFormulario;
                tarjeta.botonTarjeta.onClick.RemoveAllListeners();
                tarjeta.botonTarjeta.onClick.AddListener(() => AbrirFormulario(escenaDestino));
            }
        }

        if (textoContadorDesbloqueados != null)
        {
            int denominador = totalObjetivoContador > 0 ? totalObjetivoContador : tarjetas.Length;
            textoContadorDesbloqueados.text = $"{desbloqueados}/{denominador} dinosaurios desbloqueados";
        }
    }

    private void AbrirFormulario(string nombreEscena)
    {
        if (string.IsNullOrEmpty(nombreEscena))
        {
            Debug.LogWarning("No se ha asignado nombreEscenaFormulario para esta tarjeta.");
            return;
        }

        SceneManager.LoadScene(nombreEscena);
    }
}