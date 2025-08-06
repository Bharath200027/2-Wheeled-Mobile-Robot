using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElectroMagnet : MonoBehaviour
{
    public float magnetStrength = 10f;

    public Vector3 addForce;
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponentInParent<Rigidbody>(); 
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Pins"))
        {          
            addForce =- (CalculateForce(other.transform.position)); 
            
            other.GetComponent<Rigidbody>().AddForce(addForce);              
        }
    }
    private Vector3 CalculateForce(Vector3 otherMagnetPosition)
    {
        Vector3 direction = otherMagnetPosition - transform.position;
        float distance = direction.magnitude;
        direction.Normalize();

        float magneticForce = magnetStrength / (distance * distance);

        Vector3 force = Vector3.zero;

        force = direction * magneticForce;

        return force;
    }
}
