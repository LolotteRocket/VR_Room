using UnityEngine;
using System;

public class HeuresAiguilles : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   

    // Update is called once per frame
    void Update()
    {
     int minutes = DateTime.Now.Minute;
        float angle = (minutes * 0.5f); 
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);   
    }
}
