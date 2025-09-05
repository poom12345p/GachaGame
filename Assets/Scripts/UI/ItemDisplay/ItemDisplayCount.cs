using TMPro;
using UnityEngine;

public class ItemDisplayCount : ItemDisplayExtension
{
    [SerializeField]TMP_Text counttext;

    public override void SetItemDisplay(string itemid)
    {
        if(!DatabaseManager.Instance.ItemDatabase.items.TryGetValue(itemid, out var item))return;

        int count = GameManager.Instance.UserData.GetItemQuantity(itemid);
        counttext.SetText(count.ToString());
    }
}
