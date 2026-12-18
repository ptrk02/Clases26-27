using UnityEngine;

public class GameManager : MonoBehaviour
{
    private GameObject verde, roja;
    public bool isPausedSelf;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        verde = GameObject.Find("BolaVacia");
        roja  = GameObject.Find("BolaRoja");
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
                Debug.Log("Pausando");
                Pausar();
            }
            else
            {
                Debug.Log("Despausando");
                Despausar();
            }
        }
    }

    public void Pausar()
    {
        roja.GetComponent<BolaRoja>().Pausar();
        verde.GetComponent<BolaVerde>().Pausar();

        isPausedSelf = true;
    }
    public void Despausar()
    {
        roja.GetComponent<BolaRoja>().Despausar();
        verde.GetComponent<BolaVerde>().Despausar();

        isPausedSelf = false;

    }   
}
