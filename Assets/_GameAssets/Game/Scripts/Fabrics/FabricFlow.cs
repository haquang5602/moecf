using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class FabricFlow
{
    public int flowId;
    public Transform lineParent;
    //public float moveSpeed;
    [HideInInspector]
    public float firstRollAppearTime;


    [HideInInspector] public List<FabricRoll> rolls = new();
    [HideInInspector] public bool isRemoving = false;
}
