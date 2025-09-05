using System;
using System.Collections;
using System.Collections.Generic;
using SimpleJSON;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainGameplayUI : BaseUI
{
    [SerializeField]TMP_Text userNameText;
    [SerializeField]TMP_Text couponText;
    [SerializeField]GachaPanel  _gachaPanel;
    [SerializeField] private AudioClip MainGameplayBGM;
    
    [SerializeField] private List<BaseUI> _panels;
    private void Start()
    {
        _gachaPanel.OnPull += UpdateCoupon;
        userNameText.SetText(GameManager.Instance.UserData.Username);
        couponText.SetText(GameManager.Instance.UserData.GetItemQuantity("Gacha_Coupon").ToString());
        SoundManager.Instance.PlayBGM(MainGameplayBGM);
        OpenPanel(0);
    }

    public void UpdateCoupon()
    {
        StartCoroutine(IEUpdateCoupon());
    }
    
    public IEnumerator IEUpdateCoupon()
    {
        JSONNode req = GameManager.Instance.UsernameNode;

        void UpdateUIAndData(JSONNode node)
        {
            GameManager.Instance.UserData.UpdateItemInInventory("Gacha_Coupon",node["count"]);
            couponText.SetText(GameManager.Instance.UserData.GetItemQuantity("Gacha_Coupon").ToString());
        }
        yield return GameNetworkManager.Instance.PostWebData("/user/couponCount", req,UpdateUIAndData);
    }

    public void OpenPanel(int panelID)
    {
        foreach (var _ui in _panels)
        {
            _ui.Hide();
        }
        _panels[panelID].Show();
    }
    
    public void Logout()
    {
        GameManager.Instance.Logout();
    }
}
