using UnityEngine;

public class DetectarModelo : MonoBehaviour
{
    [Header("Identificador único (0 a 9)")]
    public int indiceDinosaurio = 0;

    [Header("Modelo 3D del dinosaurio")]
    public GameObject modeloFBX; // Arrastra aquí el modelo FBX de este dinosaurio

    void Start()
    {
        // Empieza oculto hasta que se detecte el target
        if (modeloFBX != null)
        {
            modeloFBX.SetActive(false);
        }
    }

    // Conectar a "On Target Found" en el Image Target
    public void AlEncontrarTarget()
    {
        if (modeloFBX != null)
        {
            modeloFBX.SetActive(true);
        }

        if (ProgresoRevista.Instancia != null)
        {
            ProgresoRevista.Instancia.RegistrarDinosaurioEscaneado(indiceDinosaurio);
        }

        if (InteraccionDinosARController.Instancia != null)
        {
            InteraccionDinosARController.Instancia.NotificarTargetEncontrado(indiceDinosaurio);
        }
    }

    // Conectar a "On Target Lost" en el Image Target
    public void AlPerderTarget()
    {
        if (modeloFBX != null)
        {
            modeloFBX.SetActive(false);
        }

        if (InteraccionDinosARController.Instancia != null)
        {
            InteraccionDinosARController.Instancia.NotificarTargetPerdido(indiceDinosaurio);
        }
    }
}