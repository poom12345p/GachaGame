using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Sigleton;
using UnityEngine;
using UnityEngine.Networking;
using SimpleJSON;
using SocketIOClient;
public class GameNetworkManager : PersistentMonoSingleton<GameNetworkManager>
{
    public string serverIP = "localhost";
    public ushort serverPort = 3000;
    private SocketIOUnity socket;
    private string url =>$"http://{serverIP}:{serverPort}";
    public Action<JSONNode> OnServerBroadcast;
    public Action OnServerConnected;
    private Queue<Action> mainThreadActions = new Queue<Action>();
    public void EstablishConnection(JSONNode json)
    {
        socket =  new SocketIOUnity(url, new SocketIOOptions());
           
        socket.OnConnected += (sender, e) =>
        {
            socket.Emit("messageFromUnity", $"useer {GameManager.Instance.UserData.Username} Login from Unity!");
        };

        socket.On("welcome", (response) =>
        {
            lock (mainThreadActions)
            {
                mainThreadActions.Enqueue(() =>
                {
                    OnServerConnected?.Invoke();
                });
            }
        });
            
        socket.On("broadcast", (response) =>
        {
            lock (mainThreadActions)
            {
                mainThreadActions.Enqueue(() =>
                {
                    OnServerBroadcast?.Invoke(JSON.Parse(response.GetValue().ToString()));
                });
            }
        });
        
        socket.Connect();
    }

    private void Update()
    {
        lock (mainThreadActions)
        {
            while (mainThreadActions.Count > 0)
            {
                var action = mainThreadActions.Dequeue();
                action.Invoke();
            }
        }
    }

    public IEnumerator GetWebData(string param,Action<JSONNode> callback,Action<string> errorCallback = null)
    {
        UnityWebRequest www = UnityWebRequest.Get(url+param);
        yield return DoSendWebRequest(www, callback,errorCallback);
    }
    
    public IEnumerator PostWebData(string param,JSONNode req,Action<JSONNode> callback,Action<string> errorCallback = null)
    {
        UnityWebRequest www = UnityWebRequest.Post(url+param, req.ToString(), "application/json");
        yield return DoSendWebRequest(www, callback,errorCallback);
    }

    private IEnumerator DoSendWebRequest(UnityWebRequest www, Action<JSONNode> callback,Action<string> errorCallback)
    {
        yield return www.SendWebRequest();
        if (www.result != UnityWebRequest.Result.Success)
        {
             Debug.LogError("something went wrong: "+www.error);
             errorCallback?.Invoke(www.error);
        }
        else
        {
            callback?.Invoke( JSON.Parse(www.downloadHandler.text));
        }
    }

    public void Disconnect()
    {
        socket?.Disconnect();
        socket = null;
    }
    
    private void OnApplicationQuit()
    {
        Disconnect();
    }
}
