using UnityEngine;
using Com.Hapiga.CoffeeMoe.SpoolSlot;
using Com.Hapiga.CoffeeMoe.Renderers;
using System.Collections.Generic;

namespace Com.Hapiga.CoffeeMoe.Manager
{
    public class BoosterController : MonoBehaviour
    {
        private bool boosterActive = false;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                boosterActive = !boosterActive;
                UpdateSpoolTicks();
            }
        }

        private void UpdateSpoolTicks()
        {
            var renderer = FindObjectOfType<GridObjectRenderer>();
            if (renderer == null) return;

            var spools = renderer.GetAllSpools();

            foreach (var spool in spools)
            {
                if (boosterActive && !spool.IsIce && (spool.IsDown || spool.IsHidden))
                    spool.SetTick(true);
                else
                    spool.SetTick(false);
            }


        }

        public void Deactivate()
        {
            boosterActive = false;
            UpdateSpoolTicks();
        }

        public bool IsActive => boosterActive;
    }
}