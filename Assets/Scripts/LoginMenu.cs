using System;
using System.Collections;
using SimpleJSON;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoginMenu : MonoBehaviour
{
    [SerializeField]TMP_InputField  inputField;
    [SerializeField]Button  _loginBtn;
    private void Start()
    {
        SoundManager.Instance.StopBGM();
    }

    public void Login()
    {
        if(string.IsNullOrEmpty(inputField.text))return;
        inputField.interactable = false;
        _loginBtn.interactable = false;
        StartCoroutine(TryLogin());
    }
    
    
    private IEnumerator TryLogin()
    {
        JSONNode req = new JsonObject();
        req.Add("username", inputField.text);
        bool pass = true;

        void ErrorHandle()
        {
            inputField.interactable = true;
            _loginBtn.interactable = true;
        }
        
        yield return GameNetworkManager.Instance.PostWebData("/user/login", req, OnLoginSuccess,(e)=>pass =false);
        if(!pass)
        {
            ErrorHandle();
            yield break;
        }
        /*yield return GameNetworkManager.Instance.PostWebData("user/items", req, OnGetInventory,(e)=>pass =false);
        if(!pass)
        {
            ErrorHandle();
            yield break;
        }*/

    }

    private void OnLoginSuccess(JSONNode json)
    {
        GameManager.Instance.LoginUser(json);
        
    }
    
}
