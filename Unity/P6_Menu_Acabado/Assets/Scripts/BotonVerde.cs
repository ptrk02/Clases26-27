using UnityEngine;

public class BotonVerde : MonoBehaviour
{
    public Canyon canyon;
    public ContadorClicks contador;
    public SliderPotencia barra;
    float inicio;

    void OnMouseDown()
    {
        inicio = Time.time;
        barra.Empezar();
    }

    void OnMouseUp()
    {
        barra.Parar();
        canyon.Disparar(Time.time - inicio);
        contador.SumarPulsacion();
    }
}