using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadData : MonoBehaviour
{
    public PlayerDataSO playerData; // lấy Player Data từ file ScriptableObject 

    private void Start()
    {
        // Đọc dữ liệu từ ScriptableObject
        Debug.Log("=== DỮ LIỆU LOAD TỪ SCRIPTABLE OBJECT ===");
        Debug.Log("Score: " + playerData.score);
        Debug.Log("Speed: " + playerData.speed);
        Debug.Log("PlayerName: " + playerData.playerName);
        Debug.Log("IsAlive: " + playerData.isAlive);
    }
}
