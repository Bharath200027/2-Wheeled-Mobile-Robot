using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BNG;
using System;

public class SpawnBack : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<SpawnObjectsBack>(out SpawnObjectsBack sb) && sb.enabled)
        {
            Debug.Log(other.gameObject.name);
            sb.isColliderHitGround = true;
            StartCoroutine(sb.SpawnBack());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<SpawnObjectsBack>(out SpawnObjectsBack sb) && sb.enabled)
        {
            sb.isColliderHitGround = false;
        }
    }

}
