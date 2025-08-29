using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Com.Hapiga.CoffeeMoe.SpoolSlot;

namespace Com.Hapiga.CoffeeMoe.Manager
{
    public class TurnManager : MonoBehaviour
    {
        public static event Action OnTurnTaken;

        private readonly HashSet<Spool> movedThisTurn = new HashSet<Spool>();
        private bool turnInProgress = false;

        private void OnEnable()
        {
            SpoolMoveToSlot.OnSpoolMoved += HandleSpoolMoved;
            SpoolMoveToSlot.OnSpoolPairMoved += HandleSpoolPairMoved;
        }

        private void OnDisable()
        {
            SpoolMoveToSlot.OnSpoolMoved -= HandleSpoolMoved;
            SpoolMoveToSlot.OnSpoolPairMoved -= HandleSpoolPairMoved;
        }

        private void HandleSpoolMoved(Spool moved)
        {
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
            yield return new WaitForEndOfFrame();

            if (movedThisTurn.Count > 0)
            {
                //Debug.Log($"[TurnManager] Turn taken, spools moved = {movedThisTurn.Count}");
                OnTurnTaken?.Invoke();
                movedThisTurn.Clear();
            }

            turnInProgress = false;
        }
    }
}
