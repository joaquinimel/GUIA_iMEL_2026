using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DatosDelUsuario : MonoBehaviour
{
   public string nombre = "Martin Dan Schuazberg";
   public float estatura = 1.67f;
   public int edad = 16;
   public bool esdonantedeorganos = false;




    // Start is called before the first frame update
    void Start()
    {
     Debug.Log("mi nimbre es "+ nombre + " tengo " + edad + " mido " + estatura + " y es "+ esdonantedeorganos + " que soy donante de organos ");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
