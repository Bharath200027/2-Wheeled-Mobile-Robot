using System.Collections.Generic;
using TMPro;
using TwoWheeledMobileRobot.Classes;
using TwoWheeledMobileRobot.Controllers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TwoWheeledMobileRobot.UI
{
    public class ExcelSheetExpoter : MonoBehaviour
    {
        [Header("Raw Data")] public TextAsset csvFile;
        [Header("UI Prefabs")] public RectTransform content;
        public GameObject mainHeading;
        public GameObject individualButton;
        public GameObject subTopic;
        public GameObject subPanel;
        public ToggleGroup toggleGroup;

        [Header("Sprite")]
        public Sprite nonInteractive;
        public string[] rawData;
        [Header("Lists")] private List<GameObject> _listOfSubPanel = new List<GameObject>();

        public string singleRecord; 
        public List<string> headings = new List<string>();
        private Dictionary<string, List<int>> _headingsDict = new Dictionary<string, List<int>>();
        
        public List<ContentHandler> contentHandler = new List<ContentHandler>();
        public List<GameObject> allIndividualButtons = new List<GameObject>();

        public List<GameObject> AllIndividualButtons => allIndividualButtons;
        public static int allButtonsCount = -1;
        public GameObject mainHeadingButton;
        private void Awake()
        {
            mainHeadingButton = Instantiate(mainHeading, content);
            mainHeadingButton.transform.name =
                mainHeadingButton.GetComponentInChildren<TMP_Text>().text = gameObject.transform.name;
            ReadData();
        }

        /*
            This function will read the data from Excel sheet and 
            it will assign to rawData array of strings.
        */
        private void ReadData()
        {
            rawData = csvFile.text.Split('\n');
            for (int i = 1; i < rawData.Length; i++)
            {
                TakeList(i);
            }

            foreach (var t in headings)
            {
                CreateButton(t);
            }

            AssignData();
        }

        /*
        This function will take no.of headings present in list and
        stores the index values in dictionary of lists 
        */
        public void AssignValues(int index, string firstString)
        {
            singleRecord = firstString; 
            if (!headings.Contains(singleRecord))
            {
                headings.Add(singleRecord);
            }

            if (!_headingsDict.ContainsKey(singleRecord))
            {
                _headingsDict.Add(singleRecord, new List<int> { index });
            }
            else
            {
                _headingsDict[singleRecord].Add(index);
            }
        }

        /*
        This function will create Main Heading button 
        sub section button and each individual button
        under content RectTransform
        */
        private void CreateButton(string topicName)
        {
            Button btn = Instantiate(subTopic, content).GetComponent<Button>();
            btn.onClick.AddListener(() => OnHeadingButtonClicked(headings.IndexOf(topicName), btn));
            btn.GetComponentInChildren<TMP_Text>().text = topicName;
            btn.gameObject.name = topicName;
            GameObject sub = Instantiate(subPanel, content);
            _listOfSubPanel.Add(sub);
            for (int i = 0; i < _headingsDict[topicName].Count; i++)
            {
                GameObject sessionButton = Instantiate(individualButton, sub.transform);
                sessionButton.GetComponent<Toggle>().group = content.GetComponent<ToggleGroup>();
                allIndividualButtons.Add(sessionButton);
            }
        }

        private void OnHeadingButtonClicked(int index, Button btn)
        {
            Debug.Log("Button pressed : " + index);
            _listOfSubPanel[index].SetActive(!_listOfSubPanel[index].activeInHierarchy);
            btn.gameObject.GetComponent<ArrowImage>().ButtonClicked();
        }

        private void TakeList(int index)
        {
            List<string> oneRecord = new List<string>();
            oneRecord.AddRange(rawData[index].Split('^'));
            AssignValues(index, oneRecord[0]); 
            ContentHandler contentHandlerTemp = new ContentHandler();
            for (int i = 0; i < oneRecord.Count; i++)
            {
                switch (i)
                {
                    case 0:
                        contentHandlerTemp.Heading = oneRecord[i];
                        break;
                    case 1:
                        contentHandlerTemp.InteractiveSession = oneRecord[i].Equals("TRUE");
                        break;
                    case 2:
                        contentHandlerTemp.PrefaxIndex = oneRecord[i];
                        break;
                    case 3:
                        contentHandlerTemp.StateOfAnimation = oneRecord[i];
                        break;
                    case 4:
                        contentHandlerTemp.MainTopic = oneRecord[i];
                        break;
                    case 5:
                        contentHandlerTemp.SessionName = oneRecord[i];
                        break;
                    case 6:
                        contentHandlerTemp.InteractionText = oneRecord[i].Equals("NULL") ? "" : oneRecord[i];
                        break;
                    case 7:
                        contentHandlerTemp.LearningText = oneRecord[i].Equals("NULL") ? "" : oneRecord[i];
                        break;
                    case 8:
                        contentHandlerTemp.TextToSpeak = oneRecord[i].Equals("NULL") ? "" : oneRecord[i];
                        break;
                    
                    default:
                        break;
                }
            }

            contentHandler.Add(contentHandlerTemp);
        }

        /*
        This function is for mapping each content handler class to each individual button
        */
        private void AssignData()
        {
            if (contentHandler.Count != allIndividualButtons.Count)
            {
                Debug.LogError("Every thing is wrong");
                return;
            }
            Debug.Log("Assign Data entered");
            for (int i = 0; i < contentHandler.Count; i++)
            {
                #region Adding Image and Button name for individual button
                allIndividualButtons[i].transform.name =
                    allIndividualButtons[i].GetComponentInChildren<TMP_Text>().text = contentHandler[i].SessionName;
                if (!contentHandler[i].InteractiveSession)
                {
                    RectTransform rectImage = allIndividualButtons[i].GetComponentsInChildren<Image>()[1].rectTransform;
                    rectImage.sizeDelta = new Vector2(6, 6);
                    rectImage.gameObject.GetComponent<Image>().sprite = nonInteractive;
                }
                #endregion
                
                #region Adding Content Controllers

                allButtonsCount++;
                ContentController tempContentController = allIndividualButtons[i].AddComponent<ContentController>();
                tempContentController.Index = allButtonsCount;
                tempContentController.LearningText = contentHandler[i].LearningText;
                tempContentController.InteractiveSession = contentHandler[i].InteractiveSession;
                tempContentController.PrefabIndex = int.Parse(contentHandler[i].PrefaxIndex);
                tempContentController.StateOfAnimation = int.Parse(contentHandler[i].StateOfAnimation);
                tempContentController.MainTopic = contentHandler[i].MainTopic;
                tempContentController.SessionName = contentHandler[i].SessionName;
                tempContentController.InteractionText = contentHandler[i].InteractionText;
                tempContentController.Heading = contentHandler[i].Heading;
                tempContentController.TextToSpeak = contentHandler[i].TextToSpeak;

                allIndividualButtons[i].GetComponent<Toggle>().onValueChanged.AddListener(delegate { tempContentController.ButtonClicked(); }); 
                #endregion
            }
        }
    }
}