using System;
using System.Collections;
using System.Collections.Generic;
using BNG;
using TMPro;
using TwoWheeledMobileRobot.Controllers;
using UnityEngine;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

namespace TwoWheeledMobileRobot.UI
{
    public class UIController : MonoBehaviour
    {
        public Modes currentMode;
        [SerializeField] private List<GameObject> mainTopics = new List<GameObject>();

        [Header("Text UI")] [SerializeField] private TextMeshProUGUI _lessonText;
        [SerializeField] private TextMeshProUGUI _instructionText;
        [SerializeField] private TextMeshProUGUI _breadCrumbHeading;
        [SerializeField] private GameObject _interactionTextPanel;

        [Header("Buttons Props")]
        [SerializeField] private List<GameObject> allSessions = new List<GameObject>();
        [SerializeField] private int index = -1;
        [SerializeField] private Color _highlightedColor;
        [SerializeField] private Color _normalColor;

        [Header("Vibration Props")]
        public float vibrateAmplitude = 0.1f;
        public float grabFrequency = 0.4f;
        public float grabDuration = 0.1f;

        [Header("Audio Props")]
        public AudioSource sfxAudioSource;
        public AudioClip audioLearningObj;
        public AudioClip audioClicker;
        public AudioSource ttsSource;

        [Header("Buttons & panels GO")] 
        public GameObject leftArrowButton;
        public GameObject rightArrowButton;
        public GameObject learningObjectivesPanel;
        public GameObject theoryPanel;
        public GameObject scrollViewTheory;
        public GameObject extenderButton;
        
        [Header("Voice Controller")] [SerializeField]
        private VoiceController1 _voice;
        private bool generateButtons = false;

        [Header("Animation panel")] [SerializeField] private Animator _panelAnimator;
        public bool isLeftPanelOpened = false;

        [Header("Prefabs Controller")]
        public PrefabsController prefabsController;

        [Header("SVA Controller")] public SVAController svaController;

        public enum Modes
        {
            Learning,
            Theory,
            Practice,
        }

        #region Monobehaviour functions
        private void Start()
        {
            OnClickUI(audioLearningObj);
            index = 0;
            _panelAnimator.speed = 0;
            currentMode = Modes.Learning;
        }

        #region Props
        public int Index
        {
            get => index;
            set => index = value;
        }
        #endregion

        #region UI Event Changes
        private void SwitchBetweenModes(Modes modeName)
        {
            switch (modeName)
            {
                case Modes.Theory:
                    DefaultChanges();
                    theoryPanel.SetActive(true);
                    learningObjectivesPanel.SetActive(false);
                    leftArrowButton.SetActive(true);
                    rightArrowButton.SetActive(true);
                    _breadCrumbHeading.gameObject.SetActive(true);
                    extenderButton.GetComponent<Button>().enabled = true;                     
                    break;
                case Modes.Learning:
                    DefaultChanges();
                    theoryPanel.SetActive(false);
                    learningObjectivesPanel.SetActive(true);
                    leftArrowButton.SetActive(false);
                    rightArrowButton.SetActive(false);
                    _breadCrumbHeading.gameObject.SetActive(false);
                    extenderButton.GetComponent<Button>().enabled = false;
                    break;
                default:
                    print("default default default");
                    break;
            }
        }

        private void DefaultChanges()
        {
            _voice.StopSpeaking();
            prefabsController.ActivateCurrentPrefab(-1); //, -1, false);
        }
        
        public void ChangeBreadCrumbText(string breadCrumbHeading)
        {
            this._breadCrumbHeading.text = breadCrumbHeading;
        }

        public void ToggleInteractiveTextPanel(bool value)
        {
            _interactionTextPanel.SetActive(value);
        }

        public void ChangeLessonText(string lessonText)
        {
            this._lessonText.text = lessonText;
        }

        public void ChangeInteractionText(string instructionText)
        {
            this._instructionText.text = instructionText;
        }

        public void StartTextToSpeak(string textToSpeak)
        {
            _voice.StartSpeaking(textToSpeak);
        }

        public void ChangePrefabInstance(int i, int stateOfAnimation, bool turnInteraction)
        {
            Debug.Log("Entered into the change prefab instane"); 
            _voice.StopSpeaking();
            if (!isLeftPanelOpened)
            {
                ExtenderOpenClose();
            }
            prefabsController.ActivateCurrentPrefab(i);
            if (turnInteraction)
            {
                //Turn Interaction Script 
                prefabsController.TurnInteraction(i);
            }
            else
            {
                //Debug.Log(" state of animation " + stateOfAnimation);
                prefabsController.PlayAnimation(i, stateOfAnimation);
            }
        }
        public void HighlightButton(int index)
        {
            this.index = index; 
            UnHighLightAllButtons();
            //Debug.Log("Index is " + index);
            //Debug.Log("All sessions is Index is " + allSessions.Count);
            Toggle buttonToHighlight = allSessions[index].GetComponent<Toggle>();
            ColorBlock colors = buttonToHighlight.colors;
            colors.normalColor = _highlightedColor;
            buttonToHighlight.colors = colors;
            if (!allSessions[index].transform.parent.gameObject.activeInHierarchy)
            {
                allSessions[index].transform.parent.gameObject.SetActive(true);
                StartCoroutine(DelayCallingButton());
            }
        }
        public void UnHighLightAllButtons()
        {
            foreach (var se in allSessions)
            {
                // Button button = se.GetComponent<Button>();
                Toggle button = se.GetComponent<Toggle>();
                ColorBlock colors = button.colors;
                colors.normalColor = _normalColor;
                button.colors = colors;
            }
        }

        IEnumerator DelayCallingButton()
        {
            yield return new WaitForSeconds(0.3f);
            allSessions[index].GetComponent<ContentController>().OnArrowChanged();
        }

       
        #endregion

        #region ButtonClicks
        public void OnHoverUI()
        {
            InputBridge.Instance.VibrateController(grabFrequency, vibrateAmplitude, grabDuration, ControllerHand.Right);
        }
        public void ExtenderOpenClose()
        {
            if (!isLeftPanelOpened)
            {
                _panelAnimator.Play("LeftPanelView");
                _panelAnimator.speed = 2;
                isLeftPanelOpened = !isLeftPanelOpened;
            }
            else
            {
                _panelAnimator.Play("LeftPanelView 1");
                isLeftPanelOpened = !isLeftPanelOpened;
                _panelAnimator.speed = 1;
            }
        }
        
        public void LeftArrowClicked()
        {
            if (index >= 1)
            {
                index--;
                allSessions[index].GetComponent<ContentController>().ButtonClicked(); 
                Debug.Log("Index on left Arrow clicked  " + index); 
            }
        }

        public void RightArrowClicked()
        {
            if (index < allSessions.Count - 1)
            {
                index++;
                allSessions[index].GetComponent<ContentController>().ButtonClicked(); 
                Debug.Log("Index on right Arrow clicked  " + index); 
            }
        }

        public void TheoryButtonClicked()
        {
            OnClickUI(audioClicker);
            if (!generateButtons)
            {                
                GenerateUIButtons();
            }
            // SwitchBetweenLearningTheory(true);
            currentMode = Modes.Theory;
            SwitchBetweenModes(currentMode);
            if (!isLeftPanelOpened)
            {
                ExtenderOpenClose();
            }

        }

        public void LearningObjectClicked()
        {
            OnClickUI(audioLearningObj);
            // SwitchBetweenLearningTheory(false);
            currentMode = Modes.Learning;
            SwitchBetweenModes(currentMode);
            if (isLeftPanelOpened)
            {
                ExtenderOpenClose();
            }
        }

        public void RefreshButtonClicked()
        {
            if (currentMode == Modes.Theory)
            {
                StartTextToSpeak(allSessions[index].GetComponent<ContentController>().TextToSpeak); 
                (int rIndex, int rStateOfAnimation, bool rInteractiveSession) = allSessions[index].GetComponent<ContentController>().ReplayAnimation();
                prefabsController.ReplayAnimation(rIndex, rStateOfAnimation, rInteractiveSession); 
            }
        }
        
        #endregion
        
        #region Spawning Buttons
        private void GenerateUIButtons()
        {
            foreach (var mainTopic in mainTopics)
            {
                StartCoroutine(WaitForActivate(mainTopic));
            }
        }

        IEnumerator WaitForActivate(GameObject go)
        {
            yield return new WaitForSeconds(0.5f);
            go.SetActive(true);
            //Debug.Log(go.transform.name);
            yield return new WaitForSeconds(0.1f);
            List<GameObject> o = go.GetComponent<ExcelSheetExpoter>().AllIndividualButtons;
            foreach (GameObject o1 in o)
            {
                allSessions.Add(o1);
            }
            generateButtons = true;
            index = 0;
            //prefabsController.ActivateCurrentPrefab(index);
            //HighlightButton(index); 
            allSessions[index].GetComponent<ContentController>().ButtonClicked();

        }
        #endregion

        #region Audio Related Functions
        public void OnClickUI(AudioClip clipToPlay)
        {
            sfxAudioSource.clip = clipToPlay;
            sfxAudioSource.Play();
        }
        
        // To make isSpeaked true for not repeating the voice
        public void SpeakingTextDone()
        {
            allSessions[index].GetComponent<ContentController>().IsSpeaked = true;
        }

        public void StopSpeaking()
        {
            _voice.StopSpeaking();
        }
        #endregion
        #endregion
    }
}
