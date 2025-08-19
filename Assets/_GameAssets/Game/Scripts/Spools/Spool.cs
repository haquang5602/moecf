using UnityEngine;

[RequireComponent(typeof(SpoolVisual))]
public class Spool : MonoBehaviour
{
    [SerializeField] private int spoolID;
    public int SpoolID => spoolID;

    [SerializeField] private FabricStorage fabricStorage = new FabricStorage();
    [SerializeField] private SlotHandler slotHandler = new SlotHandler();

    private SpoolVisual visual;

    public int Row { get; private set; }
    public int Col { get; private set; }

    public bool IsProcessing { get; set; }
    public bool IsOnSlot => slotHandler.IsOnSlot;
    public Transform CurrentSlot => slotHandler.CurrentSlot;
    public bool IsFull => fabricStorage.IsFull;

    public int CurrentFabric => fabricStorage.Current;
    public int MaxFabric => fabricStorage.Max;

    private void Awake()
    {
        visual = GetComponent<SpoolVisual>();
    }

    public void AddFabric(int amount)
    {
        fabricStorage.Add(amount);
    }

    public void ResetFabric()
    {
        fabricStorage.Reset();
    }

    public void SetOnSlot(Transform slot)
    {
        slotHandler.AttachToSlot(slot);
    }

    public void ClearSlot()
    {
        slotHandler.ClearSlot();
        fabricStorage.Reset();
    }

    public void AddFabricUnits(int units)
    {
        fabricStorage.Add(units);
    }

    public void SetGridPosition(int row, int col)
    {
        Row = row;
        Col = col;
    }
}
