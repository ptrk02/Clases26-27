using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Temporizador : MonoBehaviour
{
    public float cuentaAtras;
    GameObject canvasCuenta;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cuentaAtras = 6;
        canvasCuenta = GameObject.Find("Tiempo");
    }

    // Update is called once per frame
    void Update()
    {
        if(cuentaAtras > 0)
        {
            cuentaAtras = cuentaAtras - Time.deltaTime;
            canvasCuenta.GetComponent<TextMeshProUGUI>().text = cuentaAtras + " | " + Time.deltaTime;

            float minutos = Mathf.FloorToInt(cuentaAtras / 60);
            float segundos = Mathf.FloorToInt(cuentaAtras % 60);

            // ACTUALIZAMOS EL CANVAS PARA MOSTRAR LA INFORMACIÓN CORRECTA
            canvasCuenta.GetComponent<TextMeshProUGUI>().text = string.Format("{0:00}:{1:00}", minutos, segundos);
        }
        else
        {
            canvasCuenta.GetComponent<TextMeshProUGUI>().text = "FIN";
            SceneManager.LoadScene("Escena");
        }
    }
}
