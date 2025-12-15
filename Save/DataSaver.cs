using System.IO;
using UnityEngine;

public static class DataSaver
{
    public static void SaveData<T>(string path, ISaveable<T> data)
    {
        string json = JsonUtility.ToJson(data, prettyPrint: true);
        Debug.Log(Application.persistentDataPath);
        File.WriteAllText(Application.persistentDataPath + "/" + path + ".json", json);
    }
    public static T LoadData<T>(string path) 
    {
        string location = Application.persistentDataPath + "/" + path + ".json";

        if (!File.Exists(location))
            return default;

        string json = File.ReadAllText(path);
        return JsonUtility.FromJson<T>(json);
    }

    public static void SaveData<T>(string path, T data)
    {
        string json = JsonUtility.ToJson(data, prettyPrint: true);
        Debug.Log(Application.persistentDataPath);

        File.WriteAllText(Application.persistentDataPath + "/" + path + ".json", json);
    }

}