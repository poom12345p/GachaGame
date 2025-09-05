using SimpleJSON;
using TMPro;
using UnityEngine;

public class TestNetwork : MonoBehaviour
{
   [SerializeField]TMP_InputField  inputField;
   public int amount = 10;
   public void TestConection()
   {
      StartCoroutine(GameNetworkManager.Instance.GetWebData("/", (response) => Debug.Log(response)));
   }
   public void Gacha()
   {
      JSONNode req = new JsonObject();
      req.Add("amount", amount);
      StartCoroutine(GameNetworkManager.Instance.PostWebData("/gacha/doGacha", req, (response) => Debug.Log(response)));
   }

   public void Login()
   {
      JSONNode req = new JsonObject();
      req.Add("username", inputField.text);
      inputField.interactable = false;
      StartCoroutine(GameNetworkManager.Instance.PostWebData("/user/login", req, (response) => Debug.Log(response)));
   }
   
   public void Logout()
   {
      JSONNode req = new JsonObject();
      req.Add("username", inputField.text);
      inputField.interactable = true;
      StartCoroutine(GameNetworkManager.Instance.PostWebData("/user/logout", req, (response) => Debug.Log(response)));
   }
}
