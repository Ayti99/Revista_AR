using UnityEngine;
using UnityEngine.SceneManagement;

public class FormulariosLoad : MonoBehaviour
{
    // 1 FORMULARIO T-REX
    public void AbrirFormularioTRex()
    {
        SceneManager.LoadScene("Forum_TRex");
    }

    // 2 FORMULARIO TRICERATOPS
    public void AbrirFormularioTriceratops()
    {
        SceneManager.LoadScene("Forum_Triceratops");
    }

    // 3 FORMULARIO VELOCIRAPTOR
    public void AbrirFormularioVelociraptor()
    {
        SceneManager.LoadScene("Forum_Velociraptor");
    }

    // 4 FORMULARIO SPINOSAURUS
    public void AbrirFormularioSpinosaurus()
    {
        SceneManager.LoadScene("Forum_Spino");
    }

    // 5 FORMULARIO MOSASAURUS
    public void AbrirFormularioMosasaurus()
    {
        SceneManager.LoadScene("Forum_Mosa");
    }

    // 6 FORMULARIO ARCHAEOPTERYX 
    public void AbrirFormularioArchaeopteryx()
    {
        SceneManager.LoadScene("Forum_Archaeopteryx");
    }

    // 7 FORMULARIO STEGOSAURUS Stegosaurus
    public void AbrirFormularioStegosaurus()
    {
        SceneManager.LoadScene("Forum_Stegosaurus");
    }

    // 8 FORMULARIO PACHYCEPHALOSAURUS
    public void AbrirFormularioPachycephalosaurus()
    {
        SceneManager.LoadScene("Forum_Pachy");
    }

    // 9 FORMULARIO PTERODACTYLUS 
    public void AbrirFormularioPterodactylus()
    {
        SceneManager.LoadScene("Forum_Pterodactylus");
    }

    // 10 FORMULARIO ANKYLOSAURUS 
    public void AbrirFormularioAnkylosaurus()
    {
        SceneManager.LoadScene("Forum_Ankylosaurus");
    }


    

    // SALIR DE LA APLICACIÓN 
    public void SalirDeAplicacion()
    {
        Application.Quit();
    }
}