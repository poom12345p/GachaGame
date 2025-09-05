using System.Collections.Generic;
using ObjectPooling;
using SimpleJSON;
using UnityEngine;

public class InventoryUI : ItemsDisplayUI
{
   public override void Show()
   {
      base.Show();
      var req = GameManager.Instance.UsernameNode;
      StartCoroutine(GameNetworkManager.Instance.PostWebData("/user/items", req, OnGetInventory));
   }

   public void SetItemDisplay()
   {
      ShowItem(GameManager.Instance.UserData.GetItemKeysInInventory());
      
   }
   
   private void OnGetInventory(JSONNode json)
   {
      GameManager.Instance.UserData.SyncInventory(json);
      SetItemDisplay();
   }
}
