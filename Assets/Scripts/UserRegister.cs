using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UserRegister : MonoBehaviour
{
    public TMP_InputField inputNombre;

    public void GuardarNombreYComenzar()
    {
        if (inputNombre != null)
        {
            string nombreIngresado = inputNombre.text.Trim();

            if (!string.IsNullOrEmpty(nombreIngresado))
            {
                // Mantiene compatibilidad con otros scripts que lean "NombreUsuario"
                PlayerPrefs.SetString("NombreUsuario", nombreIngresado);

                // Clave normalizada para separar el progreso de cada usuario en PlayerPrefs
                string claveUsuario = nombreIngresado.ToLower();
                PlayerPrefs.SetString("UsuarioActual", claveUsuario);

                PlayerPrefs.Save();

                SceneManager.LoadScene("Historia");
            }
        }
    }
}