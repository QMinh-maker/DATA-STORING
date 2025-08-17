using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPrefsLoad : MonoBehaviour
{
    private void Start()
    {
        // Đọc lại dữ liệu từ PlayerPrefs
        int score = PlayerPrefs.GetInt("Score", 0);       // 0 là mặc định nếu chưa lưu
        float speed = PlayerPrefs.GetFloat("Speed", 0f);
        string playerName = PlayerPrefs.GetString("PlayerName", "NoName");
        bool isAlive = PlayerPrefs.GetInt("IsAlive", 0) == 1;

        Debug.Log("=== Dữ liệu đã load từ PlayerPrefs ===");
        Debug.Log("Score: " + score);
        Debug.Log("Speed: " + speed);
        Debug.Log("PlayerName: " + playerName);
        Debug.Log("IsAlive: " + isAlive);
    }
}
