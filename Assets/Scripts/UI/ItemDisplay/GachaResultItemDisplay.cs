using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;

public class GachaResultItemDisplay : ItemDisplayExtension
{
    [SerializeField]SerializedDictionary<Rarity,Color> textColorsDict;
    [SerializeField]TMP_Text raretext;

    public override void SetItemDisplay(string itemid)
    {
        if(!DatabaseManager.Instance.ItemDatabase.items.TryGetValue(itemid, out var item))return;
        
        if (item is not GachaItemData gachaItemData)return;
        raretext.color = textColorsDict[gachaItemData.Rarity];
        raretext.text = gachaItemData.Rarity.ToString();
    }
}
