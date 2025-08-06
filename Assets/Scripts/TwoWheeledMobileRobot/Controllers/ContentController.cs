using System;
using System.Collections;
using BNG;
using TwoWheeledMobileRobot.UI;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace TwoWheeledMobileRobot.Controllers
{
    public class ContentController : MonoBehaviour, IPointerEnterHandler
    {
        [SerializeField] private int index = -1;
        [SerializeField] private string heading;
        [SerializeField] private bool interactiveSession;
        [SerializeField] private int prefabIndex;
        [SerializeField] private int stateOfAnimation;
        [SerializeField] private string mainTopic;
        [SerializeField] private string sessionName;
        [SerializeField] private string interactionText;
        [SerializeField] private string learningText;
        [SerializeField] private string textToSpeak;
        [SerializeField] private string breadCrumbText;
        [SerializeField] private UIController _uiController;
        [SerializeField] private bool isSpeaked = false;
        
        #region Unity Events

        private void Start()
        {
            _uiController = GameObject.Find("UI Controller").GetComponent<UIController>();
            // breadCrumbText = "DC Motor / Introduction / The Why?";
            breadCrumbText = MainTopic + " / " + heading + " / <b>" + sessionName + "</b>";
        }

        #endregion

        #region Props
        public int Index { get => index; set => index = value; }

        public string Heading { get => heading; set => heading = value; }

        public bool IsSpeaked { get => isSpeaked; set => isSpeaked = value; }

        public bool InteractiveSession { get => interactiveSession; set => interactiveSession = value; }

        public int PrefabIndex { get => prefabIndex; set => prefabIndex = value; }
        public int StateOfAnimation { get => stateOfAnimation; set => stateOfAnimation = value; }

        public string MainTopic { get => mainTopic; set => mainTopic = value; }

        public string SessionName { get => sessionName; set => sessionName = value; }

        public string InteractionText { get => interactionText; set => interactionText = value; }

        public string LearningText { get => learningText; set => learningText = value; }

        public string TextToSpeak { get => textToSpeak; set => textToSpeak = value; }
        #endregion

        #region Calling Functions
        public void ButtonClicked()
        {   
            Debug.Log("Called button");
            Debug.Log(Heading + " " + InteractiveSession + " " + SessionName + " " + LearningText + " " + TextToSpeak);
            _uiController.StopSpeaking();
            _uiController.ChangeBreadCrumbText(breadCrumbText);
            _uiController.ToggleInteractiveTextPanel(interactiveSession);
            _uiController.ChangeLessonText(learningText);
            _uiController.ChangeInteractionText(InteractionText);
            _uiController.HighlightButton(Index);
            _uiController.ChangePrefabInstance(PrefabIndex, StateOfAnimation, InteractiveSession);
            if (!IsSpeaked)
            {
                _uiController.StartTextToSpeak(TextToSpeak);
            }
        }
        public void OnPointerEnter(PointerEventData eventData)
        {
            InputBridge.Instance.VibrateController(0.1f, 0.4f, 0.1f, ControllerHand.Right);
        }
        public (int, int, bool) ReplayAnimation()
        {
            int rPrefabIndex = PrefabIndex; 
            int rStateOfAnimation = StateOfAnimation;
            bool rInteractiveSession = InteractiveSession;
            return (rPrefabIndex, rStateOfAnimation, rInteractiveSession); 
        }
        public void OnArrowChanged()
        {
            StartCoroutine(DelayCallingButton());
        }

        IEnumerator DelayCallingButton()
        {
            yield return new WaitForSeconds(0.1f);
            GameObject.Find(Heading).GetComponent<ArrowImage>().ButtonClicked();
        }
        #endregion
    }
}
