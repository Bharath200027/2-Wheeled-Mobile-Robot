using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BNG;

public class AlertUser : MonoBehaviour
{
    public enum Type { outerBoundary, table}
    public Type selectType; 

    public float vibrateAmplitude = 0.3f;
    public float grabFrequency = 0.5f;
    public float grabDuration = 1f;

    static bool grabberRight, grabberLeft;

    public GameObject outerBoundarySphere; 

    private void OnTriggerEnter(Collider other)
    {
        if (selectType == Type.table)
        {
            if (other.gameObject.tag == "GrabberLeft")
            {
                grabberLeft = true;
                if(!grabberRight)
                {
                    InvokeRepeating("VibrateControllers", 2f, 4f);
                }
            }
            if (other.gameObject.tag == "GrabberRight")
            {
                grabberRight = true;
                if (!grabberLeft)
                {
                    InvokeRepeating("VibrateControllers", 2f, 4f);
                }
            }
        }
        if(selectType == Type.outerBoundary)
        {
            if(other.gameObject.tag == "GrabberLeft")
            {
                Debug.Log("Hands are in");
                grabberLeft = true;
                SetGameObject(); 
            }
            if (other.gameObject.tag == "GrabberRight")
            {
                Debug.Log("Hands are in");
                grabberRight = true;
                SetGameObject(); 
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (selectType == Type.table)
        {
            if (other.gameObject.tag == "GrabberLeft")
            {
                grabberLeft = false;
            }
            if (other.gameObject.tag == "GrabberRight")
            {
                grabberRight = false;
            }
        }
        if(selectType == Type.outerBoundary)
        {
            if (other.gameObject.tag == "GrabberLeft")
            {
                Debug.Log("Hands are out");
                grabberLeft = false;
                SetGameObject(); 
            }
            if (other.gameObject.tag == "GrabberRight")
            {
                Debug.Log("Hands are out");
                grabberRight = false;
                SetGameObject(); 
            }
        }
    }

    public void VibrateControllers()
    {
        if (!grabberRight && !grabberLeft)
        {
            CancelInvoke("VibrateControllers"); 
        }
        InputBridge.Instance.VibrateController(grabFrequency, vibrateAmplitude, grabDuration, ControllerHand.Right);
        InputBridge.Instance.VibrateController(grabFrequency, vibrateAmplitude, grabDuration, ControllerHand.Left);
    }
    public void SetGameObject()
    {
        if(grabberLeft && grabberRight)
        {
            outerBoundarySphere.SetActive(false);
        }
        else if(!grabberLeft || !grabberRight)
        {
            outerBoundarySphere.SetActive(true); 
        }
    }
}
