using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TwoWheeledMobileRobot.Controllers
{
    public class ElectronsFlowHandler : MonoBehaviour
    {
        [Header("Flowing current GameObjects")]
        public List<Transform> _currentFlow = new List<Transform>();
        [SerializeField]
        private float _seconds = 0.05f;
        public Transform startingPosTransform;
        public Transform Followers;

        #region Monobehaviour Functions
        private void Start()
        {
            if (Followers.gameObject.activeInHierarchy)
            {
                StartCoroutine(StartCurrentFlow());
            }
            else Followers.gameObject.SetActive(true);
        }

        IEnumerator StartCurrentFlow()
        {
            foreach (Transform electrons in _currentFlow)
            {
                electrons.gameObject.SetActive(true);
                yield return new WaitForSeconds(_seconds);
            }
        }

        private void OnDisable()
        {
            StopCurrentFlow();
        }
        #endregion

        #region Electrons Flow Operations
        public void StopCurrentFlow()
        {
            /*foreach (Transform VARIABLE in _currentFlow)
            {
                // VARIABLE.gameObject.GetComponent<PathFollower>().enabled = true;
                VARIABLE.position = startingPosTransform.position;
                VARIABLE.gameObject.SetActive(false);
            }*/
            Followers.gameObject.SetActive(false);
        }

        public void ResumeCurrentFlow()
        {
            Followers.gameObject.SetActive(true);
        }
        #endregion
    }
}