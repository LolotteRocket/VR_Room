using UnityEngine;
using System;

public class SecondesAiguilles : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
 

    // Update is called once per frame
    void Update()
    {
        int secondes = DateTime.Now.Second;
        float angle = secondes * 6f;
        transform.localRotation = Quaternion.Euler(angle, 0f, 0f );
    }
}
