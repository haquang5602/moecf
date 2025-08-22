using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Fabric
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class FabricRoll : MonoBehaviour
    {
        [SerializeField] private int fabricID;
        public int FabricID => fabricID;

        [SerializeField] private int unitAmount = 1;
        public int UnitAmount => unitAmount;
        public bool IsEmpty => unitAmount <= 0;

        [HideInInspector] public bool IsMoving = false;
        [HideInInspector] public bool IsRemoving = false;

        public int RemoveUnits(int amount)
        {
            int removed = Mathf.Min(unitAmount, amount);
            unitAmount -= removed;
            return removed;
        }

        public void AddUnits(int amount)
        {
            unitAmount += amount;
        }

        public void SetUnits(int amount)
        {
            unitAmount = amount;
        }
    }
}