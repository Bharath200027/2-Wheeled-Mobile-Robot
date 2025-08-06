using System;
using UnityEngine;

namespace TwoWheeledMobileRobot.Classes
{
    [Serializable]
    public class ContentHandler
    {
        #region Variables
        [SerializeField] private string heading;
        [SerializeField] private bool interactiveSession;
        [SerializeField] private string prefaxIndex;
        [SerializeField] private string stateOfAnimation;
        [SerializeField] private string mainTopic;
        [SerializeField] private string interactionText;
        [SerializeField] private string sessionName;
        [SerializeField] private string learningText;
        [SerializeField] private string textToSpeak;
        #endregion

        #region Props
        public string Heading { get => heading; set => heading = value; }

        public bool InteractiveSession { get => interactiveSession; set => interactiveSession = value; }

        public string MainTopic { get => mainTopic; set => mainTopic = value; }

        public string InteractionText { get => interactionText; set => interactionText = value; }

        public string SessionName { get => sessionName; set => sessionName = value; }

        public string LearningText { get => learningText; set => learningText = value; }

        public string TextToSpeak { get => textToSpeak; set => textToSpeak = value; }

        public string PrefaxIndex { get => prefaxIndex; set => prefaxIndex = value; }

        public string StateOfAnimation { get => stateOfAnimation; set => stateOfAnimation = value; }
        #endregion
    }
}