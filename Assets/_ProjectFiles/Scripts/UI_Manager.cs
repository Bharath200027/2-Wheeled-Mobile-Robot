using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; 
using TMPro;
using Meta.WitAi.TTS.Utilities;
using BNG;
using System; 

public class UI_Manager : MonoBehaviour
{
    public string[] chapterName;
    public string[] semiHeader;
    public string[] header;
    [TextArea(5,5)]
    public string[] mainBody;

    public TextMeshProUGUI chapterNameOnCanvas;
    public TextMeshProUGUI semiHeaderOnCanvas;
    public TextMeshProUGUI HeaderOnCanvas;
    public TextMeshProUGUI mainBodyOnCanvas;

    public AudioSource sfxAudioSource;
    [SerializeField] private TTSSpeaker _speaker;
    public AudioClip audioLearningObj;
    public AudioClip audioClicker;
    List<string> textGroup = new List<string>();
    public AudioSource ttsAudioSource;
    int currentTextCount = 0;

    public float vibrateAmplitude = 0.5f;
    public float grabFrequency = 0.5f;
    public float grabDuration = 0.1f;

    public Animator extenderAnimator;
    public bool moveExtender;
    public CustomButton customButtonExtender;

    public bool addText; 

    private void Start()
    {
        Invoke("LearningObjective", 0.5f);  
    }

    public void LearningObjective()
    {
        OnClickUI(audioLearningObj);
        semiHeaderOnCanvas.text = semiHeader[0];
        HeaderOnCanvas.text = header[0];
        WitSpeak(mainBody[0]);
    }
    
    public void Theory()
    {
        OnClickUI(audioClicker);
        semiHeaderOnCanvas.text = semiHeader[1];
        HeaderOnCanvas.text = header[1];
        WitSpeak(mainBody[1]);
    }

    public void Practice()
    {
        OnClickUI(audioClicker);
        semiHeaderOnCanvas.text = semiHeader[2];
        HeaderOnCanvas.text = header[2]; 
        WitSpeak(mainBody[2]);
    }

    public void Challenge()
    {
        OnClickUI(audioClicker);
        semiHeaderOnCanvas.text = semiHeader[3];
        HeaderOnCanvas.text = header[3]; 
        WitSpeak(mainBody[3]);
    }
    public void Extender()
    {   
        moveExtender = !moveExtender; 
        extenderAnimator.SetBool("Move", moveExtender);
        customButtonExtender.CallExtender(); 
    }
    public void Home()
    {
        OnClickUI(audioClicker); 

    }
    public void OnHoverUI()
    {
        InputBridge.Instance.VibrateController(grabFrequency, vibrateAmplitude, grabDuration, ControllerHand.Right);
    }
    public void OnClickUI(AudioClip clipToPlay)
    {
        sfxAudioSource.clip = clipToPlay;
        sfxAudioSource.Play();
    }
    IEnumerator DisplaySpeak(string s)
    {
        mainBodyOnCanvas.text = "";
        foreach (char letter in s.ToCharArray())
        {   
            if(addText)
            {
                break; 
            }
            else
            {
                mainBodyOnCanvas.text += letter;
                yield return new WaitForSeconds(0.1f);
            }
        }
    }
    public void WitSpeak(string s)
    {   
        if(s.Length == 0)
        {
            //Debug.Log("No text provided" + s.Length.ToString());
            return; 
        }
        _speaker.Stop(); 
        textGroup.Clear();
        SplitText(s);
        SayPhrase(textGroup[0]);

        StopAllCoroutines();
        StartCoroutine(DisplaySpeak(s));
    }
    public void SplitText(string textInput)
    {
        // spliting entire sentencs into individual words
        string[] splitText = textInput.Split(" ");

        int l = 0;
        bool containsfullStop = false;

        for (int i = 0; i < splitText.Length; i++)
        {
            if (textGroup.Count == 0)
            {
                textGroup.Add(" ");
            }

            if (textGroup[l].Length <= 130 && !containsfullStop)  
            {
                if (splitText[i].Contains(".") || splitText[i].Contains("?") || splitText[i].Contains(","))
                {
                    containsfullStop = true;
                }
                textGroup[l] = textGroup[l] + splitText[i] + " ";
            }
            else
            {
                containsfullStop = false;
                textGroup.Add(" ");
                l++;
                textGroup[l] = splitText[i] + " ";
            }
        }
    }
    public void SayPhrase(string text)
    {
        currentTextCount = 0;
        if (_speaker.IsLoading || _speaker.IsSpeaking)
        {
            _speaker.Stop();
        }
        else
        {
            _speaker.Speak(text);
        }
    }
    public void OnFinishSpeaking()
    {
        addText = true; 
        //Debug.Log("speakcompleted");
        if (textGroup.Count - 1 > currentTextCount)
        {
            currentTextCount++;
            _speaker.Speak(textGroup[currentTextCount]);
        }
    }
}
    