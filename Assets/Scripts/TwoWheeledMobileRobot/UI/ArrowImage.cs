using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ArrowImage : MonoBehaviour
{
    public RectTransform arrowImage;
    public bool opened = true;
    public void ButtonClicked()
    {
        print("button clicked from " + transform.name);
        
        if (opened)
        {
            arrowImage.rotation = Quaternion.Euler(0f, 0f, 0f);
            opened = !opened;
        }
        else
        {
            arrowImage.rotation = Quaternion.Euler(0f, 0f, 180f);
            opened = !opened;
        }
    }
}
