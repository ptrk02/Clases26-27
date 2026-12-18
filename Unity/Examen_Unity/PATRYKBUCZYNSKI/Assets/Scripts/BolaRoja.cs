using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BolaRoja : MonoBehaviour
{
    private bool pausa;
    public GameObject bolaVerdeGO;

    //Guardamos scale incial para posteriormente reiniciarlo con el juego Despausado
    private Vector3 bolaVerdeScaleInicial;
    bool limiteAlcanzado = false;
    

    // Start is called before the first frame update
    void Start()
    {
        pausa = false;

        bolaVerdeScaleInicial = bolaVerdeGO.transform.localScale;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //this.transform.Translate(0.1f, 0, -0.1f);

        if(!pausa)
            this.GetComponent<Rigidbody>().AddForce(new Vector3(Random.Range(-120, 120), 0, Random.Range(-120, 120)));
    }

    public void Pausar()
    {
        pausa = true;
        this.GetComponent<Rigidbody>().isKinematic = true;
    }
    public void Despausar()
    {
        pausa = false;
        this.GetComponent<Rigidbody>().isKinematic = false;
    }
    void OnMouseDown()
    {
        //Aqui se restaura la escala
        if(limiteAlcanzado == true && pausa == false)
        {
            Debug.Log("Escala restaurada");
            this.transform.localScale = bolaVerdeScaleInicial;
        }
        if (bolaVerdeGO.transform.localScale == bolaVerdeScaleInicial / 4)
        {
            Debug.Log("Limite alcanzado");
            limiteAlcanzado = true;
            return;
        }
        if (pausa == true)
        {
            bolaVerdeGO.transform.localScale /= 2;
        }
    }
}
