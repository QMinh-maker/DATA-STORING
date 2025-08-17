using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerDataSO", menuName = "Data/PlayerData")]
public class PlayerDataSO : ScriptableObject
{
    public int score;
    public float speed;
    public string playerName;
    public bool isAlive;

}
