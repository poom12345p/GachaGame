using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using SimpleJSON;
using UnityEngine;

public class BroadCastController :MonoBehaviour
{
   
  [SerializeField] private BroadCastUI _broadCastUI;
  private readonly Queue<string> _queue = new();
  private Coroutine _coroutine;
  private bool IsAllowBroadcast = true;
   public void Initialize()
   {
      _broadCastUI.Hide();
   }
   private IEnumerator Queueing()
   {
      IsAllowBroadcast = false; 
      var duration =_broadCastUI.BroadCastText(_queue.Dequeue()); 
      yield return new WaitForSeconds( duration);
      IsAllowBroadcast = true;
      if (_queue.Count > 0)
      {
         _coroutine = GameManager.Instance.StartCoroutine(Queueing());
      }
      else
      {
         _coroutine = null;
         _broadCastUI.Hide();
         IsAllowBroadcast = true;
      }
   }

   public void Broadcast(JSONNode  json)
   {
      _broadCastUI.Show();
      _queue.Enqueue(json["msg"]);
      _coroutine ??= GameManager.Instance.StartCoroutine(Queueing());
   }
   
   
   public void Dispose()
   {
      _broadCastUI.Hide();
   }
   
}
