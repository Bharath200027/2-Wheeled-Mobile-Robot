using BNG;
using UnityEngine;

namespace TwoWheeledMobileRobot.Controllers
{
    public class HapticsController : MonoBehaviour
    {
        public VibrationScriptable scriptableData;

        public void Vibrate()
        {
            InputBridge.Instance.GetRightController().SendHapticImpulse(1, scriptableData.intensity, scriptableData.duration);
            InputBridge.Instance.GetLeftController().SendHapticImpulse(1, scriptableData.intensity, scriptableData.duration);
        }
    }
}
