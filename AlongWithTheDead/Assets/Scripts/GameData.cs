using UnityEngine;

[CreateAssetMenu(fileName = "data", menuName = "ScriptableObject/TempSave", order = 1)]
public class GameData : ScriptableObject
{
    public int health;
    [Header("Primary")]
    public int primaryID;
    public int primaryClip;
    public int primaryMag;
    public int primaryAmount;
    public int primaryMax;
    [Header("Secondary")]
    public int secondaryID;
    public int secondaryClip;
    public int secondaryMag;
    public int secondaryAmount;
    public int secondaryMax;
    [Header("Inventory")]
    public Sprite[] itemSprite;
    public int[] itemID;
}
