using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class CupEntry
{
    public int spoolID;
    public GameObject cupPrefab;
}

[CreateAssetMenu(menuName = "CoffeeMoe/Cup Database", fileName = "New Cup Database")]
public class CupDatabase : ScriptableObject
{
    public List<CupEntry> cups = new List<CupEntry>();

    public GameObject GetCupPrefab(int spoolID)
    {
        var entry = cups.Find(c => c.spoolID == spoolID);
        return entry != null ? entry.cupPrefab : null;
    }
}
