using UnityEngine;

public class Control_Menu : MonoBehaviour
{
    //Bloque de variables
    public GameObject Panel;
    public bool On;

    void Start()
    {

        //apago el panel
        Panel.SetActive(false);

    }

    //funcion para encender o apagar
    public void Control_Panel()
    {
        //condicional, == es comparacion
        if(On == false)
        {
            //Accion = significa asignar
            On = true;
            //Enciendo el panel
            Panel.SetActive(true);
            //Lanzo confirmacion
            Debug.Log("Panel Abierto");
        }
        else
        {
            //Accion = significa asignar
            On = false;
            //Enciendo el panel
            Panel.SetActive(false);
            //Lanzo confirmacion
            Debug.Log("Panel Cerrado");
        }
    }
}
