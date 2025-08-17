using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class PlayerData : MonoBehaviour
{
    [SerializeField] private int myInt = 100;
    [SerializeField] private float myFloat = 68.68f;
    [SerializeField] private double myDouble = 99.99;
    [SerializeField] private bool myBool = true;
    [SerializeField] private char myChar = 'A';
    [SerializeField] private string myString = "Hello, Handsome!";

    [SerializeField] private int[] Numbers = { 351, 651, 684, 156, 921, 9874 };
    [SerializeField] private string[] Names = { "Alice", "Beatrice", "Cindy" };

    [SerializeField]
    private Dictionary<int, string> Name = new Dictionary<int, string>()
    {
        { 1, "Phạm" },
        { 2, "Quang" },
        { 3, "Minh" }
    };

    private string filePath;

    private void Start()
    {
        filePath = Application.persistentDataPath + "/playerdata.json";

        SaveData();  // lưu thử
        LoadData();  // load thử
    }

    public void SaveData()
    {
        PlayerSaveData data = new PlayerSaveData();

        data.myInt = myInt;
        data.myFloat = myFloat;
        data.myDouble = myDouble;
        data.myBool = myBool;
        data.myChar = myChar;
        data.myString = myString;

        data.Numbers = Numbers;
        data.Names = Names;

        // Convert Dictionary thành 2 list
        data.dictKeys = new List<int>(Name.Keys);
        data.dictValues = new List<string>(Name.Values);

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(filePath, json);

        Debug.Log("Dữ liệu đã được lưu tại: " + filePath);
    }

    public void LoadData()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            PlayerSaveData data = JsonUtility.FromJson<PlayerSaveData>(json);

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

            // Convert lại thành Dictionary khi load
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
            Debug.LogWarning("Không tìm thấy file JSON để load!");
        }
    }
}
