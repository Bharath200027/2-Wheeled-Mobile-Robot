using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BNG;

public class SpawnObjectsBack : GrabbableEvents
{
    public bool isColliderHitGround;
    bool isCalled;
    Grabbable objectToSpawn;
    Vector3 pos;
    Quaternion rot;

    private void OnEnable()
    {
        objectToSpawn = gameObject.GetComponent<Grabbable>();
        pos = gameObject.transform.position;
        rot = gameObject.transform.rotation;
    }

    public override void OnRelease()
    {
        if (isColliderHitGround)
        {
            StartCoroutine(SpawnBack());
        }
    }

    public IEnumerator SpawnBack()
    {
        if (!isCalled)
        {
            isCalled = true;
            yield return new WaitForSeconds(2.0f);
            if (!objectToSpawn.BeingHeld)
            {
                transform.SetPositionAndRotation(pos, rot);
            }
            isCalled = false;
        }
    }
}
