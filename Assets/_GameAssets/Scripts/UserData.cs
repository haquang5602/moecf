using System;
using UnityEngine;

[Serializable]
public class UserData
{
    public string AppVersion;
    public int Level;
    public int Coin;

    private const string SaveKey = "userData";

    public static event Action<int> OnLevelChanged;
    public static event Action<int> OnCoinChanged;

    public static UserData LoadData()
    {
        if (ES3.KeyExists(SaveKey))
        {
            return ES3.Load<UserData>(SaveKey);
        }
        else
        {
            return new UserData
            {
                AppVersion = Application.version,
                Level = 1,
                Coin = 0
            };
        }
    }

    public static void SaveData(UserData userData)
    {
        ES3.Save(SaveKey, userData);
    }

    public static void ResetData()
    {
        ES3.DeleteKey(SaveKey);
    }

    public void SetLevel(int level)
    {
        if (Level != level)
        {
            Level = level;
            SaveData(this);
            OnLevelChanged?.Invoke(Level);
        }
    }

    public void SetCoin(int coin)
    {
        if (Coin != coin)
        {
            Coin = coin;
            SaveData(this);
            OnCoinChanged?.Invoke(Coin);
        }
    }
}
