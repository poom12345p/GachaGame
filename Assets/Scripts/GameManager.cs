using System;
using Sigleton;
using SimpleJSON;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : PersistentMonoSingleton<GameManager>
{
   public UserData UserData;
   public Action OnLogout;
   
   [SerializeField]private BroadCastController _broadCastControllerPrefab;

   [SerializeField]private BroadCastController  _broadCastController;
   public JSONNode UsernameNode
   {
      get
      {
         JSONNode req = new JsonObject();
         req.Add("username", UserData?.Username);
         return req;
      }
   }

   protected override void OnInitialize()
   {
      base.OnInitialize();
      GameNetworkManager.Instance.OnServerConnected+= OnConnectedServer;
   }

   #region public
   
   public void LoginUser(JSONNode userData)
   {
      UserData = new UserData();
      UserData.Username = userData["username"];
      UserData.SyncInventory(userData["inventory"]);
      GameNetworkManager.Instance.OnServerConnected+= OnConnectedServer;
      GameNetworkManager.Instance.OnServerBroadcast += OnReceiveSeverBroadCast;
      GameNetworkManager.Instance.EstablishConnection(userData);
      
   }
   
   public void OnConnectedServer()
   {
      GameNetworkManager.Instance.OnServerConnected -= OnConnectedServer;
      SceneManager.LoadScene("GameplayScene");
      
   }

   public void Logout()
   {
      ClearUserData();
      if (_broadCastController != null)
      {
         _broadCastController.Dispose();
         Destroy(_broadCastController);
      }
      GameNetworkManager.Instance.Disconnect();
      GameNetworkManager.Instance.OnServerBroadcast -= OnReceiveSeverBroadCast;
      SceneManager.LoadScene("LoginScene");
      OnLogout?.Invoke();
      
   }

   private void OnReceiveSeverBroadCast(JSONNode data)
   {
      if (_broadCastController == null)
      {
         _broadCastController = Instantiate<BroadCastController>(_broadCastControllerPrefab) ;
         _broadCastController.Initialize();
      }
      _broadCastController. Broadcast(data);
   }
   #endregion
   
   #region private
   private void ClearUserData()
   {
      UserData = null;
   }
   
   
   #endregion
}
