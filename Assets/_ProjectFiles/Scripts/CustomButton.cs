using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using BNG; 

public class CustomButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image imageParameter;
    public SpriteRenderer gifRenderer;
    public bool turnIconAround;
    bool getMove; 
    Vector3 currentRot;

    public float vibrateAmplitude = 0.5f;
    public float grabFrequency = 0.5f;
    public float grabDuration = 0.1f;

    private void Start()
    {
        gifRenderer.enabled = false;
        if(turnIconAround)
        {
            currentRot = gifRenderer.transform.rotation.eulerAngles;
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        InputBridge.Instance.VibrateController(grabFrequency, vibrateAmplitude, grabDuration, ControllerHand.Right);

        if (turnIconAround)
        {
            if (!getMove)
            {
                Debug.Log("turning out"); 
                gifRenderer.transform.rotation = Quaternion.Euler(currentRot.x, currentRot.y + 180, currentRot.z);
            }
            else if(getMove)
            {
                Debug.Log("turning in"); 
                gifRenderer.transform.rotation = Quaternion.Euler(currentRot.x, currentRot.y, currentRot.z);
            }
        }

        imageParameter.enabled = false;
        gifRenderer.enabled = true; 
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        gifRenderer.enabled = false;
        imageParameter.enabled = true;
    }

    public void CallExtender()
    {
        getMove = !getMove; 
    }
}
