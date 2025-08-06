using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ElectroMangetAttraction : MonoBehaviour
{
    public Transform magnetPlacement;
    [SerializeField] private float attractionForce = 10f;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Pins"))
        {
            Rigidbody paperClipRigidBody = other.GetComponent<Rigidbody>();
            if (paperClipRigidBody != null)
            {
                paperClipRigidBody.useGravity = false;
                paperClipRigidBody.velocity = Vector3.zero;
                paperClipRigidBody.angularVelocity = Vector3.zero;
                paperClipRigidBody.isKinematic = true;
                FixedJoint joint = other.gameObject.AddComponent<FixedJoint>();
                joint.connectedBody = GetComponent<Rigidbody>();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Pins"))
        {
            Rigidbody paperClipRigidBody = other.GetComponent<Rigidbody>();
            if (paperClipRigidBody != null)
            {
                paperClipRigidBody.useGravity = true;
                paperClipRigidBody.isKinematic = false;
                FixedJoint joint = other.GetComponent<FixedJoint>();
                if (joint != null) Destroy(joint);
            }
        }
    }


}
