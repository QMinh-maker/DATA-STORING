using System;
using System.Collections.Generic;

[Serializable]
public class PlayerSaveData
{
    public int myInt;
    public float myFloat;
    public double myDouble;
    public bool myBool;
    public char myChar;
    public string myString;

    public int[] Numbers;
    public string[] Names;

    // Dictionary không lưu trực tiếp → dùng List thay thế
    public List<int> dictKeys;
    public List<string> dictValues;
}