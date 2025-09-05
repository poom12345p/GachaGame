using System;
using System.Collections;
using System.Collections.Generic;
using SimpleJSON;
using UnityEngine;

public class GachaPanel : BaseUI
{
   [SerializeField]ItemsDisplayUI itemsDisplayUI;
   [SerializeField] private AudioClip successPull;
   [SerializeField] private AudioClip notEnoughPull;
   public Action OnPull;
   
   
   public void Pull(int amount)
   {
      if (amount <= 0 || GameManager.Instance.UserData.GetItemQuantity("Gacha_Coupon") < amount)
      {
         SoundManager.Instance.PlaySound(notEnoughPull);
         return;
      }
      JSONNode req = GameManager.Instance.UsernameNode;
      req.Add("amount", amount);
      StartCoroutine(GameNetworkManager.Instance.PostWebData("/gacha/pull", req, ShowResult));
      SoundManager.Instance.PlaySound(successPull);
   }


   private void ShowResult(JSONNode result)
   {
      if(result["result"].AsArray.Count <= 0) return;
      
      IEnumerable<string> GetItem(JSONNode result)
      {
         foreach (var pair in result.AsArray)
            yield return pair.Value;
      }
      
      OnPull?.Invoke();
      
      itemsDisplayUI.Show();
      itemsDisplayUI.ShowItem( GetItem(result["result"]));
   }
}
