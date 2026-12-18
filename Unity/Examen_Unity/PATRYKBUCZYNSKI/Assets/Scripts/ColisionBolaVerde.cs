using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColisionBolaVerde : MonoBehaviour
{
    public GameObject bolaRojaGO;
    private bool pausa;
    public bool isPausedSelf;
    //Guardamos scale incial para posteriormente reiniciarlo con el juego Despausado
    private Vector3 bolaRojaScaleInicial;
    Vector3 distancia = new Vector3(2,2,2);
    bool limiteAlcanzado = false;
    Vector3 bolaRojaScaleInicialOriginal = new Vector3 (2,2,2);

    // Start is called before the first frame update
    void Start()
    {
        pausa = false;
        bolaRojaScaleInicial = bolaRojaGO.transform.localScale;
        isPausedSelf = false;
    }
    // Update is called once per frame
    void Update()
    {
        //3. PAUSAR Y DESPAUSAR EL JUEGO, usando las funciones Pausar() y Despausar()
        if (Input.GetKeyDown("p"))
        {
            if (isPausedSelf == false)
            {
                Pausar();
            }
            else
            {
                Despausar();
            }
        }
    }
    public void Pausar()
    {
        pausa = true;
    }
    public void Despausar()
    {
        pausa = false;
    }
    void OnMouseDown()
    {
        //Aqui se restaura la escala
        if(limiteAlcanzado == true && pausa == false)
        {
            Debug.Log("Escala restaurada");
            this.transform.localScale = bolaRojaScaleInicial;
        }
        if (bolaRojaGO.transform.localScale == bolaRojaScaleInicial * 4)
        {
            Debug.Log("Limite alcanzado");
            limiteAlcanzado = true;
            return;
        }
        if (pausa == true)
        {
            bolaRojaGO.transform.localScale = bolaRojaGO.transform.localScale + distancia;
        }

    }
}
