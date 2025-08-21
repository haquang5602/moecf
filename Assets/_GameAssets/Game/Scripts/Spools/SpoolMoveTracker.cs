//using UnityEngine;
//using System;

//public class SpoolMoveTracker : MonoBehaviour
//{
//    public static event Action<Spool> OnSpoolMoved;

//    private SpoolMoveToSlot moveScript;

//    private void Awake()
//    {
//        moveScript = GetComponent<SpoolMoveToSlot>();
//        if (moveScript == null)
//            Debug.LogError("SpoolMoveTracker requires SpoolMoveToSlot on same object");
//    }

//    public void NotifyMoved()
//    {
//        if (moveScript != null && moveScript.enabled)
//        {
//            OnSpoolMoved?.Invoke(GetComponent<Spool>());
//        }
//    }
//}
