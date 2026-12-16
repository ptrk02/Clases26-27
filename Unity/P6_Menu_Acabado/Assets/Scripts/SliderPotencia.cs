using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SliderPotencia : MonoBehaviour
{
    public Slider slider;
    public TMP_Text texto;
    float inicio;
    bool cargando;

    public void Empezar()
    {
        inicio = Time.time;
        cargando = true;
    }

    public void Parar()
    {
        cargando = false;
    }

    void Update()
    {
        if (cargando)
        {
            slider.value = Mathf.Min((Time.time - inicio) * 50f, 100f);
            texto.text = "Potencia: " + Mathf.RoundToInt(slider.value);
        }
    }
}