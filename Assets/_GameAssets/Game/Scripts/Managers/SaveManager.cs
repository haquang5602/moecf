//using UnityEngine;
//using System;

//public static class SaveManager
//{
//    private const string CoinKey = "coin";
//    private const string LevelKey = "level";

//    public static event Action OnLevelChanged;

//    public static void SaveCoin(int coin)
//    {
//        ES3.Save(CoinKey, coin);
//    }

//    public static int LoadCoin()
//    {
//        return ES3.Load(CoinKey, 0);
//    }

//    public static void SaveLevel(int level)
//    {
//        ES3.Save(LevelKey, level);
//        OnLevelChanged?.Invoke();
//    }

//    public static int LoadLevel()
//    {
//        return ES3.Load(LevelKey, 1);
//    }
//    public static void ResetData()
//    {
//        ES3.DeleteFile();
//    }
//}
