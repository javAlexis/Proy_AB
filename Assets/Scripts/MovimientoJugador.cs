using UnityEngine;
using UnityEngine.InputSystem; // Importar el nuevo sistema de entrada

public class MovimientoJugador : MonoBehaviour
{
    public float velocidad = 15f;
    public float velAngular = 60f;

    void Update()
    {
        var teclado = Keyboard.current;

        if (teclado == null) return;

        if (teclado.aKey.isPressed)
        {
            transform.Rotate(Vector3.up, -velAngular * Time.deltaTime);
        }

        if (teclado.dKey.isPressed)
        {
            transform.Rotate(Vector3.up, velAngular * Time.deltaTime);
        }

        if (teclado.wKey.isPressed)
        {
            transform.Translate(Vector3.forward * velocidad * Time.deltaTime);
        }

        if (teclado.sKey.isPressed)
        {
            transform.Translate(Vector3.back * velocidad * Time.deltaTime);
        }
    }
}
