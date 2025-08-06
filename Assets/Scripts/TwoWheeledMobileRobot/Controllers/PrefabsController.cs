using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TwoWheeledMobileRobot.Controllers
{
    public class PrefabsController : MonoBehaviour
    {
        [Header("All prefabs list")]
        [SerializeField]
        private List<GameObject> allPrefabs = new List<GameObject>();
        [SerializeField]
        private List<Transform> allPrefabTransforms = new List<Transform>();
        private bool isAssetLoadedToPrefabController = false;
        
        #region MonoBehaviour functions

        private void Update()
        {
            if (CloudAssetLoader.isAssetLoaded && !isAssetLoadedToPrefabController)
            {
                AssignPrefabController();
                isAssetLoadedToPrefabController = true;
            }
        }
        #endregion
        
        #region Prefab controller functions
        public void TurnInteraction(int index)
        {
            if (allPrefabs[index].TryGetComponent<PrefabAnimController>(out PrefabAnimController animController))
            {
                animController.currentAnim.enabled = false; 
            }
        }

        public void ActivateCurrentPrefab(int index)
        {
            for (int i = 0; i < allPrefabs.Count; i++)
            {
                if (index == i)
                {
                    allPrefabs[i].SetActive(true);
                }
                else allPrefabs[i].SetActive(false);
            }
        }

        public void PlayAnimation(int index, int stateOfAnimation)
        {
            if (allPrefabs[index].TryGetComponent<PrefabAnimController>(out PrefabAnimController animController))
            {
                print(allPrefabs[index].GetComponent<Animator>().enabled);
                animController.PlayAnimation(stateOfAnimation);
            }
            else
            {
                print("Animator component is not there");
            }
        }

        public void ReplayAnimation(int index, int stateOfAnimation, bool interactionSession)
        {
            if (interactionSession)
            {
                //Reset the object position
            }
            else
            {
                if (allPrefabs[index].TryGetComponent<PrefabAnimController>(out PrefabAnimController animController))
                {
                    print(allPrefabs[index].GetComponent<Animator>().enabled);
                    animController.ReplayAnimation(stateOfAnimation);
                }
                else
                {
                    print("Animator component is not there");
                } 
            }
        }

        public void AssignPrefabController()
        {
            GameObject clonedGameObject = GameObject.Find("Theory(Clone)");
            if (clonedGameObject != null)
            {
                foreach (Transform child in clonedGameObject.transform)
                {
                    allPrefabs.Add(child.gameObject);
                    allPrefabTransforms.Add(child);
                }
                
            }
            else Debug.LogError("Game object not found");
        }
        #endregion
    }
}
