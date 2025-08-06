using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class SVAController : MonoBehaviour
{
    [SerializeField] private Animator svaAnimation;
    [SerializeField] GameObject svaMouth;
    [SerializeField] GameObject svaRightEye;
    [SerializeField] GameObject svaLeftEye;

    bool _isHappy1 = false;
    bool _isHappy2 = false;
    bool _isUnHappy1 = false;
    bool _isUnHappy2 = false;
    bool _isShocked1 = false;
    bool _isShocked2 = false;
    bool _isDefault = false;
    public bool isSvaTalking;

    float timeElapsed;
    float lerpDuration = 1f;
    float startValue = 0;
    float endValue = 90;
    float valueToLerp;
    [SerializeField] VoiceController1 voiceController;
    // [SerializeField]
    // PlayableDirector animationTimeline;


    // Start is called before the first frame update
    void Start()
    {
        voiceController = GameObject.Find("VoiceController").GetComponent<VoiceController1>();
        DefaultStateValues();
        isSvaTalking = false;
        //animationTimeline.stopped += OnPlayableDirectorStopped;
    }

    // Update is called once per frame
    void Update()
    {
        isSvaTalking = voiceController.allowToSpeak;
        if (_isDefault)
        {
            if(timeElapsed < lerpDuration)
            {
                float mouth1 = svaMouth.GetComponent<SkinnedMeshRenderer>().GetBlendShapeWeight(0);
                float mouth2 = svaMouth.GetComponent<SkinnedMeshRenderer>().GetBlendShapeWeight(1);
                float lefteyeval = svaLeftEye.GetComponent<SkinnedMeshRenderer>().GetBlendShapeWeight(0);
                float righteyeval = svaRightEye.GetComponent<SkinnedMeshRenderer>().GetBlendShapeWeight(0);

                svaMouth.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(1, Mathf.Lerp(mouth2, 0, timeElapsed / lerpDuration));
                svaMouth.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, Mathf.Lerp(mouth1, 100, timeElapsed / lerpDuration));
                svaLeftEye.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, Mathf.Lerp(lefteyeval, 0, timeElapsed / lerpDuration));
                svaRightEye.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, Mathf.Lerp(righteyeval, 0, timeElapsed / lerpDuration));
                timeElapsed += Time.deltaTime;
                //Debug.Log(timeElapsed + " " + lerpDuration);
            }
            else
            {
                timeElapsed = 0;
                _isDefault = false;
            }
        }
        if (_isHappy1)
        {
            svaLeftEye.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, 0);
            svaRightEye.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, 0);
            if (timeElapsed < lerpDuration)
            {
                startValue = 0;
                endValue = 100;
                float valueToLerp1 = Mathf.Lerp(svaMouth.GetComponent<SkinnedMeshRenderer>().GetBlendShapeWeight(0), endValue, timeElapsed / lerpDuration);
                float valueToLerp2 = Mathf.Lerp(svaMouth.GetComponent<SkinnedMeshRenderer>().GetBlendShapeWeight(1), startValue, timeElapsed / lerpDuration);
                svaMouth.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, valueToLerp1);
                svaMouth.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(1, valueToLerp2);
                svaMouth.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, valueToLerp);
                timeElapsed += Time.deltaTime;
            }
            else
            {
                timeElapsed = 0;
                _isHappy1 = false;
            }
        }
        if (_isHappy2)
        {
            if(timeElapsed < lerpDuration)
            {
                startValue = 0;
                endValue = 100;
                valueToLerp = Mathf.Lerp(startValue, endValue, timeElapsed / lerpDuration);
                svaLeftEye.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, valueToLerp);
                svaRightEye.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, valueToLerp);
                timeElapsed += Time.deltaTime;
            }
            else
            {
                timeElapsed = 0;
                _isHappy2 = false;
                _isHappy1 = false;
                ChangeToDefault();
            }
        }
        if (_isUnHappy1)
        {
            if (timeElapsed < lerpDuration)
            {
                startValue = 100;
                endValue = 0;
                float lefteyeval = svaLeftEye.GetComponent<SkinnedMeshRenderer>().GetBlendShapeWeight(0);
                float righteyeval = svaRightEye.GetComponent<SkinnedMeshRenderer>().GetBlendShapeWeight(0);

                valueToLerp = Mathf.Lerp(startValue, endValue, timeElapsed / lerpDuration);
                svaMouth.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, valueToLerp);
                svaLeftEye.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, Mathf.Lerp(lefteyeval, 0, timeElapsed / lerpDuration));
                svaRightEye.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, Mathf.Lerp(righteyeval, 0, timeElapsed / lerpDuration));
                timeElapsed += Time.deltaTime;
            }
            else
            {
                timeElapsed = 0;
                _isUnHappy1 = false;
                _isHappy1 = false;
                ChangeToDefault();
            }
        }
        if (_isUnHappy2)
        {
            if (timeElapsed < lerpDuration)
            {
                startValue = 100;
                endValue = 0;
                valueToLerp = Mathf.Lerp(startValue, endValue, timeElapsed / lerpDuration);
                svaMouth.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, valueToLerp);
                svaLeftEye.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, Mathf.Lerp(0, 100, timeElapsed / lerpDuration));
                svaRightEye.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, Mathf.Lerp(0, 100, timeElapsed / lerpDuration));
                timeElapsed += Time.deltaTime;
            }
            else
            {
                timeElapsed = 0;
                _isUnHappy2 = false;
                _isHappy1 = false;
                ChangeToDefault();
            }
        }

        if (_isShocked1)
        {
            if (timeElapsed < lerpDuration)
            {
                startValue = 0;
                endValue = 100;
                float lefteyeval = svaLeftEye.GetComponent<SkinnedMeshRenderer>().GetBlendShapeWeight(0);
                float righteyeval = svaRightEye.GetComponent<SkinnedMeshRenderer>().GetBlendShapeWeight(0);

                float valueToLerp1 = Mathf.Lerp(startValue, endValue, timeElapsed / lerpDuration);
                float valueToLerp2 = Mathf.Lerp(endValue, startValue, timeElapsed / lerpDuration);
                svaMouth.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(1, valueToLerp1);
                svaMouth.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, valueToLerp2);
                svaLeftEye.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, Mathf.Lerp(lefteyeval, 0, timeElapsed / lerpDuration));
                svaRightEye.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, Mathf.Lerp(righteyeval, 0, timeElapsed / lerpDuration));
                timeElapsed += Time.deltaTime;
            }
            else
            {
                timeElapsed = 0;
                _isShocked1 = false;
                _isHappy1 = false;
                ChangeToDefault();
            }
        }

        if (_isShocked2)
        {
            if (timeElapsed < lerpDuration)
            {
                startValue = 0;
                endValue = 100;
                valueToLerp = Mathf.Lerp(startValue, endValue, timeElapsed / lerpDuration);
                float valueToLerp1 = Mathf.Lerp(startValue, endValue, timeElapsed / lerpDuration);
                float valueToLerp2 = Mathf.Lerp(endValue, startValue, timeElapsed / lerpDuration);

                svaMouth.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(1, valueToLerp1);
                svaMouth.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, valueToLerp2);
                svaLeftEye.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, valueToLerp);
                svaRightEye.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, valueToLerp);
                timeElapsed += Time.deltaTime;
            }
            else
            {
                timeElapsed = 0;
                _isShocked2 = false;
                _isHappy1 = false;
                ChangeToDefault();
            }
        }

        if(isSvaTalking)
        {
           // if (animationTimeline != null)
            {
                if (timeElapsed < lerpDuration)
                {
                    startValue = 0;
                    endValue = 100;
                    float lefteyeval = svaLeftEye.GetComponent<SkinnedMeshRenderer>().GetBlendShapeWeight(0);
                    float righteyeval = svaRightEye.GetComponent<SkinnedMeshRenderer>().GetBlendShapeWeight(0);


                    float valueToLerp1 = Mathf.Lerp(10, Random.Range(40, 50), timeElapsed / lerpDuration);
                    float valueToLerp2 = Mathf.Lerp(40, Random.Range(10, 40), timeElapsed / lerpDuration);
                    float valueToLerp3 = Mathf.Lerp(70, Random.Range(70, 100), timeElapsed / 1);


                    svaMouth.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(1, valueToLerp1);
                    svaMouth.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, valueToLerp2);
                    svaLeftEye.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, valueToLerp3);
                    svaRightEye.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, valueToLerp3);
                    timeElapsed += Time.deltaTime;
                }
                else
                {
                    timeElapsed = 0;
                    _isShocked1 = false;
                    _isHappy1 = false;
                    ChangeToDefault();
                }
            }
        }
    }
    
    public void FaceExpressionofSva()
    {
      //  if ( == )
      {
          Debug.Log("TimeLineCompleted ");

          isSvaTalking = false;
          DefaultStateValues();
      }
    }
    //void OnPlayableDirectorStopped(PlayableDirector aDirector)
    //{
    //    if (animationTimeline == aDirector)
    //    {
    //        Debug.Log("TimeLineCompleted ");

    //        isSvaTalking = false;
    //        DefaultStateValues();
    //    }

    //}

    private void DefaultStateValues()
    {
        svaMouth.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, 100);
        svaLeftEye.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, 0);
        svaRightEye.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(0, 0);
    }

    IEnumerator waitingTime()
    {
        timeElapsed = 0;
        _isHappy1 = false;
        yield return new WaitForSeconds(0.2f);
        _isDefault = true;
    }

    public void HappySva1()
    {
        DefaultStateValues();
        timeElapsed = 0;
        _isHappy1 = true;
    }

    public void HappySva2()
    {
        DefaultStateValues();
        timeElapsed = 0;
        _isHappy2 = true;
        
    }

    public void UnHappySva1()
    {
        DefaultStateValues();
        timeElapsed = 0;
        _isUnHappy1 = true;
    }

    public void UnHappySva2()
    {
        DefaultStateValues();
        timeElapsed = 0;
        _isUnHappy2 = true;
    }

    public void ShockedSva1()
    {
        DefaultStateValues();
        timeElapsed = 0;
        _isShocked1 = true;
    }

    public void ShockedSva2()
    {
        DefaultStateValues();
        timeElapsed = 0;
        _isShocked2 = true;
    }
    
    public void ChangeToDefault()
    {
        StartCoroutine(waitingTime());
    }

    public void MoveLeftHand()
    {
        // svaAnimation.SetBool("moveLeftHand", true);
        svaAnimation.Play("SVA_animation_With_Blendshapes__Final_Pointing_with_left_hand_animation");
    }

    public void MoveRightHand()
    {
        //svaAnimation.SetBool("moveRightHand", true);
        svaAnimation.Play("SVA_animation_With_Blendshapes__Final_Pointing_with_right_hand__animation");
    }
}
