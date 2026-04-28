using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_WallPaper", menuName = "MahjongSort2D/Wall Paper SO")]
public class WallPaperSO : ScriptableObject
{
    [Header("»ù´¡ÐÅÏ¢")]
    public bool isDefualt;
    public string itemName;
    public int index;
    public Sprite previewImage;
    public Sprite wallPaper;
    public ItemGetType itemGetType;
   
    public int value;
}


public enum ItemGetType
{
    Defualt,
    Money,
    Level,
}
