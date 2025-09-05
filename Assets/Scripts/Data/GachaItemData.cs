using UnityEngine;

public enum Rarity
{
    A,B,C,D,E
}
[CreateAssetMenu(fileName = "ItemData", menuName = "ScriptableObjects/GachaItemData")]
public class GachaItemData : ItemData
{
    public Rarity Rarity;
}
