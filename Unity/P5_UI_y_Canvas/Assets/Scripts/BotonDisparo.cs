using UnityEngine;
using UnityEngine.EventSystems;

public class BotonDisparo : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Canyon canyon;
    public ContadorClicks contador;
    public SliderPotencia barra;
    float inicio;

    public void OnPointerDown(PointerEventData e)
    {
        inicio = Time.time;
        barra.Empezar();
    }

    public void OnPointerUp(PointerEventData e)
    {
        barra.Parar();
        canyon.Disparar(Time.time - inicio);
        contador.SumarPulsacion();
    }
}