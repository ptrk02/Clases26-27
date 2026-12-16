using UnityEngine;

public class Canyon : MonoBehaviour
{
    public Transform cruceta;
    public Transform salidaBala;
    public GameObject prefabBala;
    public float velocidadBala = 30f;

    void LateUpdate()
    {
        // El cañon siempre apunta a la cruceta.
        transform.LookAt(cruceta);
    }

    // Tiempo pulsado = variable pasada de scripts donde se pulsa
    public void Disparar(float tiempoPulsado)
    {
        float potencia = tiempoPulsado * 100f;

        transform.LookAt(cruceta);

        Vector3 direccion = (cruceta.position - salidaBala.position).normalized;
        GameObject bala = Instantiate(prefabBala, salidaBala.position, Quaternion.LookRotation(direccion));

        // Añadimos velocidades a la bala
        Rigidbody rb = bala.GetComponent<Rigidbody>();
        rb.AddForce(direccion * velocidadBala * potencia / 100f, ForceMode.VelocityChange);

        Destroy(bala, 3f);
    }
}