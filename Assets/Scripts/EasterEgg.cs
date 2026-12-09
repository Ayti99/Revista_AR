using System.Collections;
using UnityEngine;
using TMPro;

public class EasterEgg : MonoBehaviour
{
    [Header("Modelos del Triceratops")]
    public GameObject modeloNormal;
    public GameObject modeloEsqueleto;

    [Header("Configuración del Easter Egg")]
    public int toquesNecesarios = 3;
    public float duracionEsqueleto = 4f;

    [Header("Retroalimentación Visual (Opcional)")]
    public GameObject panelMensajeEasterEgg;
    public TMP_Text textoMensajeEasterEgg;
    public string mensajeDescubierto = "¡Easter Egg descubierto! Esqueleto de Triceratops";

    private int contadorToques = 0;
    private bool easterEggActivo = false;

    private void Start()
    {
        if (modeloNormal != null) modeloNormal.SetActive(true);
        if (modeloEsqueleto != null) modeloEsqueleto.SetActive(false);
        if (panelMensajeEasterEgg != null) panelMensajeEasterEgg.SetActive(false);
    }

    // Este método se llama cada vez que se presiona el botón de interactuar con el Triceratops
    public void RegistrarInteraccionTriceratops()
    {
        // Si ya está mostrando el esqueleto, ignoramos pulsaciones extra hasta que vuelva a la normalidad
        if (easterEggActivo) return;

        contadorToques++;

        if (contadorToques >= toquesNecesarios)
        {
            StartCoroutine(ActivarModoEsqueleto());
        }
    }

    private IEnumerator ActivarModoEsqueleto()
    {
        easterEggActivo = true;
        contadorToques = 0;

        // Cambia al esqueleto
        if (modeloNormal != null) modeloNormal.SetActive(false);
        if (modeloEsqueleto != null) modeloEsqueleto.SetActive(true);

        // Muestra retroalimentación al usuario
        if (textoMensajeEasterEgg != null)
        {
            textoMensajeEasterEgg.text = mensajeDescubierto;
        }
        if (panelMensajeEasterEgg != null)
        {
            panelMensajeEasterEgg.SetActive(true);
        }

        yield return new WaitForSeconds(duracionEsqueleto);

        // Regresa al modelo original
        if (modeloEsqueleto != null) modeloEsqueleto.SetActive(false);
        if (modeloNormal != null) modeloNormal.SetActive(true);

        if (panelMensajeEasterEgg != null)
        {
            panelMensajeEasterEgg.SetActive(false);
        }

        easterEggActivo = false;
    }

    // Útil si el usuario pierde el ImageTarget y vuelve a escanearlo
    public void ReiniciarContador()
    {
        if (!easterEggActivo)
        {
            contadorToques = 0;
        }
    }
}