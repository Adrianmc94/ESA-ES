using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Fuerza de movimiento que verás en el Inspector
    public float speed = 15f; 

    private Rigidbody rb;

    void Start()
    {
        // Obtenemos el Rigidbody al arrancar
        rb = GetComponent<Rigidbody>();
    }

    // FixedUpdate es el lugar correcto para aplicar fuerzas físicas
    void FixedUpdate()
    {
        // Movimiento clásico de Unity 2022 (Flechas o WASD)
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        // Creamos el vector de movimiento (X, Y, Z)
        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);

        // APLICACIÓN DE FUERZA (Requisito del examen)
        rb.AddForce(movement * speed);
    }

    // DETECCIÓN DE MONEDAS (Variante de contacto: Trigger)
    private void OnTriggerEnter(Collider other) 
    {
        // Si la bola atraviesa un objeto con el Tag "Moneda"
        if (other.gameObject.CompareTag("Moneda")) 
        {
            // Desactiva el objeto (lo recolecta)
            other.gameObject.SetActive(false);
            
            // Mensaje en consola para el punto de Debug
            Debug.Log("¡Moneda recogida correctamente!");
        }
    }
}