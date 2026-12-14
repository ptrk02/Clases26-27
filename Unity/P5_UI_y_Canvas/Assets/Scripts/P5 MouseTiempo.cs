using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MouseTiempo : MonoBehaviour
{
    TextMeshProUGUI canvasText;

    // Start is called before the first frame update
    void Start()
    {
        canvasText = GameObject.Find("textoCanvas").GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnMouseDown()
    {
        this.GetComponent<Renderer>().material.color = Color.red;

        float tiempoInicio = Time.time;
        canvasText.text = "INICIO: " + tiempoInicio;
        Debug.Log("1 - " + tiempoInicio);
    }

    private void OnMouseUp()
    {
        this.GetComponent<Renderer>().material.color = Color.white;

        float tiempoFinal = Time.time;
        canvasText.text += "\nFINAL: " + tiempoFinal;
        Debug.Log("2 - " + tiempoFinal);
    }
}
