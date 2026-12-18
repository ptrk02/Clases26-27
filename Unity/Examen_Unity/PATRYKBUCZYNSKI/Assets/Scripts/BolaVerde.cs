using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BolaVerde : MonoBehaviour
{
    private bool pausa;
    // Start is called before the first frame update
    void Start()
    {
        pausa = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(!pausa)
            transform.Rotate(new Vector3(0, 1f, 0));
    }
    public void Pausar()
    {
        pausa = true;
    }
    public void Despausar()
    {
        pausa = false;
    }
}
