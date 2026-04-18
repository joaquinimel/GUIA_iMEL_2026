using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class calperso : MonoBehaviour
{
    // Start is called before the first frame update
    public float valor1;
    public float valor2;
    void Start()
    {
        float suma = valor1 + valor2;
        float resta = valor1 - valor2;
        float multiplicacion = valor1 * valor2;

        Debug.Log("El resultado de la suma entre " + valor1 + " y " + valor2 + " es: " + suma);
        Debug.Log("El resultado de la resta entre " + valor1 + " y " + valor2 + " es: " + resta);
        Debug.Log("El resultado de la multiplicación entre " + valor1 + " y " + valor2 + " es: " + multiplicacion);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
