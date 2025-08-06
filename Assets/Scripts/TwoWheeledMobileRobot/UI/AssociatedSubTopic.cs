using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AssociatedSubTopic : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject subTopic, topic;

    private void OnEnable()
    {
        topic.GetComponentInChildren<ExpandOrShirnkUI>();
    }
}
