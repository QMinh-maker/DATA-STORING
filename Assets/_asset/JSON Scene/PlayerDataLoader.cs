using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class PlayerDataLoader : MonoBehaviour
{
    private string filePath;

    void Start()
    {
        filePath = Application.persistentDataPath + "/playerdata.json";
        LoadData();
    }

    public void LoadData()
    {
        if (File.Exists(filePath))
        {
            // Đọc file JSON
            string json = File.ReadAllText(filePath);
            PlayerSaveData data = JsonUtility.FromJson<PlayerSaveData>(json);

            // Hiển thị dữ liệu
            Debug.Log("=== DỮ LIỆU ĐÃ LOAD TỪ JSON ===");
            Debug.Log("Int: " + data.myInt);
            Debug.Log("Float: " + data.myFloat);
            Debug.Log("Double: " + data.myDouble);
            Debug.Log("Bool: " + data.myBool);
            Debug.Log("Char: " + data.myChar);
            Debug.Log("String: " + data.myString);

            foreach (int num in data.Numbers)
            {
                Debug.Log("Array Numbers: " + num);
            }

            foreach (string n in data.Names)
            {
                Debug.Log("Array Names: " + n);
            }

            // Convert List -> Dictionary
            Dictionary<int, string> loadedDict = new Dictionary<int, string>();
            for (int i = 0; i < data.dictKeys.Count; i++)
            {
                loadedDict[data.dictKeys[i]] = data.dictValues[i];
            }

            foreach (var entry in loadedDict)
            {
                Debug.Log("Dict: " + entry.Key + " - " + entry.Value);
            }
        }
        else
        {
            Debug.LogWarning("⚠ Không tìm thấy file JSON để load!");
        }
    }
}
