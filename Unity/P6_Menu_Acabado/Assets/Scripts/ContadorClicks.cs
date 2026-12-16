using UnityEngine;
using TMPro;

public class ContadorClicks : MonoBehaviour
{
    public TMP_Text textoContador;
    int balas = 0;

    public void SumarPulsacion()
    {
        balas++;
        textoContador.text = "Balas: " + balas;
    }
}