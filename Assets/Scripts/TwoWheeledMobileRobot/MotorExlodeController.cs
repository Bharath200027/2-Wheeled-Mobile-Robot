using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BNG;
using TwoWheeledMobileRobot.Controllers;

public class MotorExlodeController : MonoBehaviour
{
    public Animator animator;
    public Grabbable[] grabObjects;
    
    public Vector3[] pos;
    public Quaternion[] rot;

    public bool turnGrabOnce, turnAnimOnce;

    private void Awake()
    {
        grabObjects = gameObject.GetComponentsInChildren<Grabbable>();
        pos = new Vector3[grabObjects.Length]; 
        rot = new Quaternion[grabObjects.Length];

        for (int i= 0; i<grabObjects.Length; i++ )
        {
            pos[i] = grabObjects[i].transform.localPosition;
            rot[i] = grabObjects[i].transform.localRotation; 
        }
    }


    public void Update()
    {
        if (!animator.enabled)
        {
            TurnGrabbable();
        }
        else if (animator.enabled)
        {
            TurnAnimator();
        }
    }
    public void TurnGrabbable()
    {
        if (!turnGrabOnce)
        {
            foreach (Grabbable grab in grabObjects)
            {
                grab.enabled = true;
                grab.GetComponent<Collider>().enabled = true;
            }
            turnGrabOnce = true;
            turnAnimOnce = false; 
        }
    }

    public void TurnAnimator()
    {
        if (!turnAnimOnce)
        {
            for (int i = 0; i < grabObjects.Length; i++)
            {
                grabObjects[i].enabled = false;
                grabObjects[i].transform.SetLocalPositionAndRotation(pos[i], rot[i]);
                grabObjects[i].GetComponent<Collider>().enabled = false;
            }
            turnAnimOnce = true;
            turnGrabOnce = false;
        }
    }
}
