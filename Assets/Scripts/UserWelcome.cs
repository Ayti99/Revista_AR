using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UserWelcome : MonoBehaviour
{
    public TextMeshProUGUI textoBienvenida; 

    void Start()
    {
        if (textoBienvenida != null)
        {
            string nombreGuardado = PlayerPrefs.GetString("NombreUsuario", "Explorador");
            textoBienvenida.text = "¡Bienvenid@, " + nombreGuardado + "!";
        }
    }

    public void BorrarProgresoYReiniciar()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("Inicio");
    }
}