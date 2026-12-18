using UnityEngine;
using UnityEngine.SceneManagement;

public class Return : MonoBehaviour
{
    //Funcion para ir a la escena de gameplay
    public void regresar_menu()
    {
        //Llamar una escena
        SceneManager.LoadScene("Menu");
        //Enviar un mensaje por consola
        Debug.Log("CAMBIO DE ESCENA REALIZADO");
        //Enviar una advertencia por consola
        Debug.LogWarning("CAMBIO DE ESCENA REALIZADO");
    }
}
