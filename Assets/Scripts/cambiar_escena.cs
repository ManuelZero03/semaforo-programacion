using UnityEngine;
using UnityEngine.SceneManagement;

public class cambiar_escena : MonoBehaviour
{

    //Funcion para ir a la escena de gameplay
    public void ir_gameplay()
    {
        //Llamar una escena
        SceneManager.LoadScene("Gameplay");
        //Enviar un mensaje por consola
        Debug.Log("CAMBIO DE ESCENA REALIZADO");
        //Enviar una advertencia por consola
        Debug.LogWarning("CAMBIO DE ESCENA REALIZADO");
    }
   
}
