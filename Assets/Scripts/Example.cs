using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Example : MonoBehaviour
{


    public GameObject Sphere;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            Instantiate(Sphere, transform.position, Quaternion.identity);
        }
        
    }
}
