using UnityEngine;

public class VerJugador : MonoBehaviour
{
    public float velocidad = 5;
    public Transform objetivo;
    public float rangoVision = 50;
    public float rangoFOV = 30;

    public float distanciaJugador = 0;
    public float angulo = 0;
    private Vector3 JugadorDesdeIA;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bool visto = false;
        distanciaJugador = Vector3.SqrMagnitude(transform.position - objetivo.position);
        if (distanciaJugador <= (rangoVision * rangoVision))
        {
            JugadorDesdeIA = objetivo.position - transform.position;
            angulo = Vector3.Angle(transform.forward, JugadorDesdeIA);
            if (angulo <= rangoFOV)
            {
                visto = true;
            }
        }

        if (visto)
        {
            Debug.Log("Veo al jugador :D");
        }
        else
        {
            Debug.Log("No veo al jugador :( ");
        }
    }
}
