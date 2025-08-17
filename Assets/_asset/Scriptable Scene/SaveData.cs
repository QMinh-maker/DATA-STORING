using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveData : MonoBehaviour
{
    public PlayerDataSO playerData; // kéo thả file ScriptableObject vào

    private void Start()
    {
        // Ghi dữ liệu vào ScriptableObject
        playerData.score = 500;
        playerData.speed = 3.5f;
        playerData.playerName = "Alice";
        playerData.isAlive = true;

        Debug.Log("Dữ liệu đã được lưu vào ScriptableObject!");

    }
}
