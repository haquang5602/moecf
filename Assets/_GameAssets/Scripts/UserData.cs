using System;

[Serializable]
public class UserData
{
    public string AppVersion;
    public int Level;
    public int Coin;

    public static UserData LoadData()
    {
        var userData = new UserData();


        return userData;
    }
    public static void SaveData(UserData userData)
    {
        //ES3.Save("userData",userData)
    }
}
