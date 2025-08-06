using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TwoWheeledMobileRobot.Controllers
{
    public class ElectronsGroupHandler : MonoBehaviour
    {
        [Header("Position changing Vectors")]
        public Vector3 destinationPosition;
        public Quaternion destinationRotation;
        [Header("All Electrons Flow Handlers Scripts")]
        public ElectronsFlowHandler normalElecFlow;
        public ElectronsFlowHandler reverseElecFlow;
        public ElectronsFlowHandler batteryToBrush;
        public ElectronsFlowHandler brushToBattery;
        public Animator animator;

        #region Animation Events
        public void ChangeTransforms()
        {
            gameObject.transform.position = new Vector3(0, 0, -13);
            StartCoroutine(ChangePOV());
        }

        public void StartElectronFlow(int forward)
        {
            if (forward == 1)
            {
                normalElecFlow.ResumeCurrentFlow();
            }
            else reverseElecFlow.ResumeCurrentFlow();
            batteryToBrush.ResumeCurrentFlow();
            brushToBattery.ResumeCurrentFlow();
            animator.speed = 0;
            StartCoroutine(ResumeAnimation());
        }
        
        public void StopElectronFlow()
        {
            normalElecFlow.StopCurrentFlow();
            reverseElecFlow.StopCurrentFlow();
            batteryToBrush.StopCurrentFlow();
            brushToBattery.StopCurrentFlow();
        }
        #endregion

        #region IEnumerators
        IEnumerator ResumeAnimation()
        {
            yield return new WaitForSeconds(3f);
            StopElectronFlow();
            animator.speed = 1;
        }

        IEnumerator ChangePOV()
        {
            yield return new WaitForSeconds(2.0f);
            gameObject.transform.SetPositionAndRotation(destinationPosition, destinationRotation);
            StopElectronFlow();
        }
        #endregion
    }
}
