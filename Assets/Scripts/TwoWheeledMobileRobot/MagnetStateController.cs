using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BNG;
public class MagnetStateController : MonoBehaviour
{
    public Animator animator;
    public Grabbable[] grabObjects;

    public Vector3[] pos;
    public Quaternion rot;

    public GameObject shaft;

    public Magnet north; 
    public Magnet south;

    public bool turnGrabOnce, turnAnimOnce; 

    private void OnEnable()
    {                   
        grabObjects = gameObject.GetComponentsInChildren<Grabbable>();
    }
    private void Update()
    {
        if (!animator.enabled)
        {
            TurnGrabbable(); 
        }
        else if(animator.enabled)
        {
            TurnAnimator(); 
        }
    }
    public void TurnGrabbable()
    {
        if (!turnGrabOnce)
        {
            shaft.SetActive(false);
            for (int i = 0; i < grabObjects.Length; i++)
            {
                grabObjects[i].enabled = true;
                grabObjects[i].GetComponent<Collider>().enabled = true;
                if (!grabObjects[i].GetComponent<MeshRenderer>().enabled)
                {
                    grabObjects[i].GetComponent<MeshRenderer>().enabled = true;
                }
                grabObjects[i].transform.SetLocalPositionAndRotation(pos[i], rot);
            }
            StartCoroutine(TurnInteraction(true));
            turnGrabOnce = true;
            turnAnimOnce = false; 
        }
    }

    public void TurnAnimator()
    {
        if (!turnAnimOnce)
        {
            StartCoroutine(TurnInteraction(false));
            for (int i = 0; i < grabObjects.Length; i++)
            {
                grabObjects[i].enabled = false;
                grabObjects[i].GetComponent<Collider>().enabled = false;
            }
            shaft.SetActive(true);
            turnAnimOnce = true;
            turnGrabOnce = false; 
        }
    }

    IEnumerator TurnInteraction(bool set)
    {
        yield return new WaitForSeconds(0.5f);
        north.startInteraction = set;
        south.startInteraction = set; 
    }
}
    