using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public Transform cruceta;
    public float velocidad = 5f;
    public float limiteX = 5f;
    public float limiteY = 3f;
    private int ultimaPosicion = -1;

    public GameObject prefabDiana;
    public Transform[] posicionesDianas = new Transform[5];

    // Texto de la UI donde se muestra el contador.
    public TMP_Text textoContador;

    // Veces que se ha instanciado una diana. Se puede leer desde otros scripts.
    public int DianasGeneradas { get; private set; }

    Vector3 posicionInicial;

    void Start()
    {
        // Guardamos la posicion inicial de la cruceta.
        posicionInicial = cruceta.position;
        ActualizarContador();
        GenerarDiana();
    }

    void Update()
    {
        Vector3 posicion = cruceta.position;
        float posicionX = posicion.x;
        float posicionY = posicion.y;
        float posicionZ = posicionInicial.z;

        // Movemos la cruceta con WASD.
        if (Input.GetKey(KeyCode.A)) posicionX -= velocidad * Time.deltaTime;
        if (Input.GetKey(KeyCode.D)) posicionX += velocidad * Time.deltaTime;
        if (Input.GetKey(KeyCode.W)) posicionY += velocidad * Time.deltaTime;
        if (Input.GetKey(KeyCode.S)) posicionY -= velocidad * Time.deltaTime;

        // Limitamos el movimiento en X e Y.
        posicionX = Mathf.Clamp(posicionX, posicionInicial.x - limiteX, posicionInicial.x + limiteX);
        posicionY = Mathf.Clamp(posicionY, posicionInicial.y - limiteY, posicionInicial.y + limiteY);

        Vector3 nuevaPosicion = new Vector3(posicionX, posicionY, posicionZ);
        cruceta.position = nuevaPosicion;
    }

    public void GenerarDiana()
    {
        int numero;

        // Repetimos el sorteo hasta que salga una posición distinta a la anterior.
        do
        {
            // Elegimos una de las cinco posiciones al azar.
            numero = Random.Range(0, posicionesDianas.Length);
        } while (numero == ultimaPosicion && posicionesDianas.Length > 1);

        ultimaPosicion = numero;
        Transform posicion = posicionesDianas[numero];

        GameObject diana = Instantiate(prefabDiana, posicion.position, posicion.rotation);
        diana.GetComponent<Diana>().gameManager = this;

        // Sumamos una diana y refrescamos la UI.
        DianasGeneradas++;
        ActualizarContador();
    }

    void ActualizarContador()
    {
        textoContador.text = "Dianas: " + DianasGeneradas;
    }
}