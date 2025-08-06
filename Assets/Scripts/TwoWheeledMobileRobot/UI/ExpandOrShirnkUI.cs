using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExpandOrShirnkUI : MonoBehaviour
{
    public List<GameObject> subSections;

    public bool shrinked;

    public Vector3 targetEuler;

    public Vector3 shrikEuler = new Vector3(0, 0, 180), expandEuler = new Vector3(0, 0, 360);

    private void Awake()
    {
        foreach (GameObject subSection in subSections)
        {
            subSection.SetActive(false);
            shrinked = true;
        }
    }

    public void ButtonHit()
    {
        // gameObject.transform.Rotate(new Vector3(0, 0, -3));
        if (shrinked)
        {
            foreach (GameObject subSection in subSections)
            {
                subSection.SetActive(true);
            }

            shrinked = !shrinked;
            targetEuler = shrikEuler;
        }
        else
        {
            foreach (GameObject subSection in subSections)
            {
                subSection.SetActive(false);
            }

            shrinked = !shrinked;
            targetEuler = expandEuler;
        }
    }

    public void Expand()
    {
        if (shrinked)
        {
            foreach (GameObject subSection in subSections)
            {
                subSection.SetActive(true);
            }

            shrinked = !shrinked;
            targetEuler = shrikEuler;
            
        }
    }
    
}
