using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Android;
using Meta.WitAi.TTS.Utilities;
using UnityEngine.Windows;
using System;
using TwoWheeledMobileRobot.UI;

public class VoiceController1 : MonoBehaviour
{
    [Header("Core TTSSpeaker")]
    public TTSSpeaker _speaker;
    public string textToSpeakMain;
    [Header("Splitting Properties")]
    public List<string> textToTalk = new List<string>();
    public int currentTextCount = 0;
    public bool allowToSpeak = false;
    public UIController uiController;

  
    public void StartSpeaking(string message)
    {
        if (message.Length == 0)
        {
            Debug.LogError("No text provided " + message.Length.ToString());
            return;
        }
        /*textToTalk.Clear();
        _speaker.Stop();*/
        StopSpeaking();
        // textToTalk =  SplitText(message);
        SplitText(message);
        SayPhrase(textToTalk[0]);
    }

    // Either say the current phrase or stop talking/loading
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

    public void SplitText(string input)
    {
        string[] subString;
        allowToSpeak = true;
        char[] del = { ' ' };
        // subString.Join(subString.ToArray());
        //List<string> mainString = new List<string>();
        subString = input.Split(del, StringSplitOptions.RemoveEmptyEntries);
        //foreach (string s in subString)
        //{
        //    Debug.Log(s);
        //}
        string str = "";
        foreach (string s in subString)
        {
            
            str = str + s + " ";
            if (CheckCondition(str))
            {
                // Debug.Log("Answer");
                if (str.Length != 0)
                {
                    //Debug.Log(str);
                    textToTalk.Add(str);
                }
                str = "";
            }
            else
            {
                // Debug.Log("In else part:::::::" + str);
            }
        }
        if (str.Length != 0)
        {
            textToTalk.Add(str);
        }       
    }

    public bool CheckCondition(string input)
    {
        if (input.Length > 120 || input.Contains(".") || input.Contains(","))
        {
            return true;
        }
        return false;
    }

    public void OnFinishSpeaking()
    {
        if (textToTalk.Count - 1 > currentTextCount)
        {
            _speaker.Stop();
            currentTextCount++;
            _speaker.Speak(textToTalk[currentTextCount]);  
        }
        else
        {
            textToTalk.Clear();
            allowToSpeak = false;
            print("All texts completed");
            uiController.SpeakingTextDone();
        }
    } 

    public void StopSpeaking()
    {
        _speaker.Stop();
        textToTalk.Clear();
        allowToSpeak = false;
    }
}
   

