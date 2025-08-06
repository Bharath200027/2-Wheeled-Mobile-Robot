using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BNG;
using Unity.VisualScripting;

public class Magnet : MonoBehaviour
{
    public float magnetStrength = 10f;
    public bool isNorthPole;

    public Vector3 addForce;
    public Rigidbody rb;

    public bool startInteraction;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Magnet") && startInteraction)
        {
            if (isNorthPole && other.GetComponent<OtherMagnet>().isNorthPole || !isNorthPole && !other.GetComponent<OtherMagnet>().isNorthPole)
            {
                Debug.Log("Calculating the Add Force");
                addForce = -(CalculateMagneticForce(other.transform.position));
            }
            else
            {
                addForce = (CalculateMagneticForce(other.transform.position)) / 6f;
            }
            if (rb.mass >= other.GetComponent<OtherMagnet>().rb.mass)
            {
                other.GetComponent<OtherMagnet>().rb.AddForce(-addForce);
                rb.mass = 10;
            }
            else
            {
                rb.AddForce(addForce);
                other.GetComponent<OtherMagnet>().rb.mass = 10;
            }

        }
    }


    private Vector3 CalculateMagneticForce(Vector3 otherMagnetPosition)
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
