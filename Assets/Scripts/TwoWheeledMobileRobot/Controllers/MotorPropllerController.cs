using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MotorPropllerController : MonoBehaviour
{
    public float rotationSpeed = 30f;
    public Transform propeller;
    private void Update()
    {
        float rotationIncrement = rotationSpeed * Time.deltaTime * 5;
        propeller.Rotate(Vector3.forward, rotationIncrement);
    }
}
