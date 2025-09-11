using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Com.Hapiga.CoffeeMoe.SpoolSlot;

namespace Com.Hapiga.CoffeeMoe.Manager
{
    public class TurnManager : MonoBehaviour
    {
        public static event Action OnTurnTaken; // Sự kiện gọi khi một lượt kết thúc

        private readonly HashSet<Spool> movedThisTurn = new HashSet<Spool>();
        private bool turnInProgress = false;

        private void OnEnable()
        {
            // Đăng ký lắng nghe sự kiện spool di chuyển
            SpoolMoveToSlot.OnSpoolMoved += HandleSpoolMoved;
            SpoolMoveToSlot.OnSpoolPairMoved += HandleSpoolPairMoved;
        }

        private void OnDisable()
        {
            // Hủy đăng ký sự kiện
            SpoolMoveToSlot.OnSpoolMoved -= HandleSpoolMoved;
            SpoolMoveToSlot.OnSpoolPairMoved -= HandleSpoolPairMoved;
        }

        private void HandleSpoolMoved(Spool moved)
        {
            // Xử lý spool đơn di chuyển trong lượt
            if (moved == null) return;
            movedThisTurn.Add(moved);

            if (!turnInProgress)
            {
                turnInProgress = true;
                StartCoroutine(EndTurnAtEndOfFrame());
            }
        }

        private void HandleSpoolPairMoved(Spool a, Spool b)
        {
            // Xử lý cặp spool di chuyển trong lượt
            if (a != null) movedThisTurn.Add(a);
            if (b != null) movedThisTurn.Add(b);

            if (!turnInProgress)
            {
                turnInProgress = true;
                StartCoroutine(EndTurnAtEndOfFrame());
            }
        }

        private IEnumerator EndTurnAtEndOfFrame()
        {
            // Kết thúc lượt vào cuối frame
            yield return new WaitForEndOfFrame();

            if (movedThisTurn.Count > 0)
            {
                OnTurnTaken?.Invoke();
                movedThisTurn.Clear();
            }

            turnInProgress = false;
        }
    }
}


