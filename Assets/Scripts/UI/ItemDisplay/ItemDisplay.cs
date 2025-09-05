using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class ItemDisplay : MonoBehaviour,IPoolable
{
    [SerializeField]SerializedDictionary<Rarity,Color> bgColorsDict;
    [SerializeField] private Color defaultColor;
    [SerializeField] private Image display;
    [SerializeField] private Image bg;
    [SerializeField] private TMP_Text nameText;
    [SerializeField]List<ItemDisplayExtension> extensions =new();
    public virtual void SetDisplay(string itemid)
    {
        if(!DatabaseManager.Instance.ItemDatabase.items.TryGetValue(itemid, out var item))return;
        display.sprite = item.sprite;
        nameText.SetText(item.Name);
        if (item is GachaItemData gachaItemData)
        {
            bg.color = bgColorsDict[gachaItemData.Rarity];
        }
        else
        {
            bg.color = defaultColor;
        }

        foreach (var extension in extensions)
        {
            extension.SetItemDisplay( itemid);
        }
        
        
    }

    public GameObject OriginPref { get; set; }
    public void OnGet()
    {
        gameObject.SetActive(true);
    }

    public void OnRelease()
    {
        gameObject.SetActive(false);
    }

    public void OnDestroy()
    {

    }
}
