using UnityEngine;
// Poner Syste.collections para llamar a las corrutinas 
using System.Collections;

public class ModoAutomatico : MonoBehaviour
{
    public GameObject[] BloquesColores;
    public bool flag;
    private Coroutine Littlenightmares;
    
    //Corrutina Rotar automatico 
    private IEnumerator CorrutinaLittlenightmaresRotarAutomatico()
    {
        CambiarRojo();
        // poner lo de yield return en los decimales poner f por el siema ej: 1.3f
        yield return new WaitForSeconds(2.5f);
        CambiarAmarillo();
        yield return new WaitForSeconds(2.5f);
        CambiarVerde();
        yield return new WaitForSeconds(2.5f);
        
        flag = false;
        FuncionLittlenightmaresRotarAutomatico();
    }
        public void FuncionLittlenightmaresRotarAutomatico()
    {
        if (flag == false) 
        { 
           Littlenightmares = StartCoroutine(CorrutinaLittlenightmaresRotarAutomatico());
            flag = true;
        } 


        
    }
    public void DetenerLittlenightmares()
    {
        //Detiene todas las corrutinas que esten activas en la escena
        StopAllCoroutines();
    }
    

    public void DetenerunaLittlenightmares()
    { StopCoroutine(Littlenightmares); 
    
    }       


        public void CambiarRojo()
    {
        //Enciende el indice 0 del array de bloques

        BloquesColores[0].SetActive(true);
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(false);
    }
    public void CambiarVerde()
    {
        //Enciende el indice 1 del array de bloques

        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(true);
    }
    public void CambiarAmarillo()
    {
        //Enciende el indice 2 del array de bloques

        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(true);
        BloquesColores[2].SetActive(false);
    }
}
