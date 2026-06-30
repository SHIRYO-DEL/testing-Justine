using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "RPG/Item")]
public class ItemData : ScriptableObject
{
    public int itemID;
    public string itemName;
    [TextArea]
    public string description;

    public Sprite icon;
    public int price;
    public bool stackable = true;
    public int maxStack = 99;
}