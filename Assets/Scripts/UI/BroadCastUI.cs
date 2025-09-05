
using System;
using System.Collections;
using System.Collections.Generic;
using ObjectPooling;
using PrimeTween;
using SimpleJSON;
using SocketIOClient;
using UnityEngine;

public class BroadCastUI : BaseUI
{
    [SerializeField]private float textSpeed = 1.0f;
    [SerializeField]private float offset = 200f;
    [SerializeField]private BroadcastText bctextPrefab;
    [SerializeField]private Transform _content;
    private readonly Queue<string> _queue = new();
    private Coroutine _coroutine;
    
    public float BroadCastText(string textmsg)
    {
        var bctext =  ObjectPoolManager.Instance.Get(bctextPrefab);
        bctext.transform.SetParent(_content);
        bctext.SetText(textmsg);
        bctext.RectTransform.localPosition = new Vector3(-bctext.RectTransform.sizeDelta.x, 30f, 0f);
        var duration = (Screen.width + bctext.RectTransform.sizeDelta.x) / textSpeed;
        var tween = bctext.Move(Screen.width, duration);
        tween.OnComplete(() =>
        {
            ObjectPoolManager.Instance.Release(bctext);
        });
        
        return duration;
    }

    public override void Hide()
    {
        base.Hide();
        if( _coroutine != null) GameManager.Instance.StopCoroutine( _coroutine);
    }
    
    private void OnDestroy()
    {
        if(_coroutine != null)GameManager.Instance.StopCoroutine(_coroutine);
        _queue.Clear();
    }
}
