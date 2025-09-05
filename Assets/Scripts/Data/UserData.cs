using System.Collections.Generic;
using SimpleJSON;
using UnityEngine;

public class UserData 
{
    public string Username;
    public Dictionary<string, int> Items = new();

    public int GetItemQuantity(string key)
    {
        return Items.GetValueOrDefault(key);
    }
    
    public void SyncInventory(JSONNode userData)
    {
         Items.Clear();
         var itemsData = userData.AsArray;
         foreach (var item in  itemsData)
         {
            Items.Add(item.Value["ItemID"],item.Value["Quantity"].AsInt);
         }
    }
    
    public void UpdateItemInInventory(string itemID, int quantity)
    {
        if(!Items.TryGetValue(itemID, out var qtt))return;
        Items[itemID] = quantity;
    }
    
    public IEnumerable<string> GetItemKeysInInventory()
    {
        foreach (var item in Items)
        {
            if(item.Value ==0)continue;
            yield return item.Key;
        }
    }
    
}
