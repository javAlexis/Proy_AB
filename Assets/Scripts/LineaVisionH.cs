using System.Security.Cryptography;
using System.Threading;
using UnityEngine;

public class LineaVisionH: MonoBehaviour
{
    public float velocidad = 5;
    public Transform objetivo;

    void Start()
    {

    }

    void Update()
    {
        Vector3 punto = objetivo.position-transform.position;
        Vector3 vision = transform.position - punto;
        vision.y = objetivo.position.y;

        transform.LookAt(vision);
        transform.Translate(Vector3.forward * velocidad * Time.deltaTime);
    }
}

