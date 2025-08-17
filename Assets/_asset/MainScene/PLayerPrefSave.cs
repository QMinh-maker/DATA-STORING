using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PLayerPrefSave : MonoBehaviour
{
    private void Start()
    {
        // Dữ liệu người chơi
        int score = 500;
        float speed = 3.5f;
        string playerName = "Allison";
        bool isAlive = true;

        Debug.Log("Score: " + score);
        Debug.Log("Float: " + speed);     
        Debug.Log("Bool: " + isAlive);    
        Debug.Log("String: " + playerName);

        // Lưu vào PlayerPrefs
        PlayerPrefs.SetInt("Score", score);
        PlayerPrefs.SetFloat("Speed", speed);
        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.SetInt("IsAlive", isAlive ? 1 : 0);

        PlayerPrefs.Save(); // đảm bảo lưu 

        Debug.Log(" Dữ liệu đã được lưu bằng PlayerPrefs!");

       
    }
}
