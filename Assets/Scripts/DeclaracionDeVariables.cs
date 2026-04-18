using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{
   public string stingy = "marteeeen gool";
   public float floaty = 3.12f;
   public int inty = 67;
   public bool booly = true;
   
    // Start is called before the first frame update
    void Start()
    {

    
    Debug.Log("String: " + stingy);
    Debug.Log("Float: " + floaty);
    Debug.Log("Int: " + inty);
    Debug.Log("Bool: " + booly);
    
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
