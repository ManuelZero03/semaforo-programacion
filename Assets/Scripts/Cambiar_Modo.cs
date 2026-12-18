
using UnityEngine;
using System.Collections;

public class Cambiar_Modo : MonoBehaviour
{
    public ModoAutomatico SModoAuto;

    public bool flag2;

    public GameObject automatico;
    public GameObject BotonRojo;
    public GameObject BotonAmarillo;
    public GameObject BotonVerde;
    public GameObject Manual;

    public void CambiarManual()
    {
        SModoAuto.CambiarRojo();
        BotonAmarillo.SetActive(true);
        automatico.SetActive(true);
        SModoAuto.DetenerLittlenightmares();
        flag2 = false;
    }

    public void CambiarAuto()
    {
        if (flag2 == false)
        {
            SModoAuto.CambiarRojo();
            SModoAuto.flag = false;
            Manual.SetActive(true);
            BotonRojo.SetActive(false);
            BotonAmarillo.SetActive(false);
            BotonVerde.SetActive(false);
            flag2 = true;
        }
    }
}
