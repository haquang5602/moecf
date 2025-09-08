//using System.IO;
//using UnityEngine;

//public static class SaveManager
//{
//    private static readonly string fileName = "saveData.json";
//    private static readonly string filePath = Path.Combine(Application.persistentDataPath, fileName);

//    public static void Save(SaveData data)
//    {
//        string json = JsonUtility.ToJson(data, true);
//        File.WriteAllText(filePath, json);
//    }

//    public static SaveData Load()
//    {
//        if (!File.Exists(filePath))
//            return new SaveData();

//        string json = File.ReadAllText(filePath);
//        return JsonUtility.FromJson<SaveData>(json);
//    }

//    public static void DeleteSave()
//    {
//        if (File.Exists(filePath))
//            File.Delete(filePath);
//    }
//}
