using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TwoWheeledMobileRobot.UI;

namespace TwoWheeledMobileRobot.Controllers
{
    [RequireComponent(typeof(Animator))]
    public class PrefabAnimController : MonoBehaviour
    {
        public Animator currentAnim;
        public UIController uiScript;
        public AnimationClip[] animationClips;
        public bool isAnimDone = false;

        #region MonoBehaviour Functions
        private void OnEnable()
        {
            currentAnim = GetComponent<Animator>();
            animationClips = currentAnim.runtimeAnimatorController.animationClips;
            isAnimDone = false;
        }
        private void FixedUpdate()
        {
            AnimatorStateInfo stateInfo = currentAnim.GetCurrentAnimatorStateInfo(0);
            if (!isAnimDone && stateInfo.IsName(animationClips[0].name) && stateInfo.normalizedTime >= 1.0f)
            {
                print("Animation is completed");
                isAnimDone = true;
            }
        }
        #endregion

        #region AnimationFunctions
        public void PlayAnimation(int animationIndex)
        {               
            if (!isAnimDone && animationClips.Length > 0)
            {   
                if(!currentAnim.enabled)
                {
                    currentAnim.enabled = true;
                }
                Debug.Log("Animation Index " + animationIndex);
                Debug.Log("Animation Clips " + animationClips[animationIndex].name);
                currentAnim.Play(animationClips[animationIndex].name);
            }
        }

        /*this function will stop playing the current animation 
         and it will play the same animation again*/
        public void ReplayAnimation(int stateOfAnimation)
        {
            currentAnim.enabled = true;
            currentAnim.speed = 0;
            currentAnim.CrossFade(animationClips[stateOfAnimation].name, 0f, 0, 0f);
            currentAnim.speed = 1;
        }
        #endregion
    }
}