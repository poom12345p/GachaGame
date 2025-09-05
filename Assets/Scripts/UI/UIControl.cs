using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

public class UIControl : MonoBehaviour
{
    public Canvas Canvas=>_canvas;
    [SerializeField] protected Canvas _canvas;
    [SerializeField] protected GraphicRaycaster _raycaster;
    [SerializeField]protected CanvasGroup _canvasGroup;
    private Tween _tween;

    public void Show()
    {
        _tween.Complete();
        if(gameObject.activeInHierarchy)return;
        gameObject.SetActive(true);
        if(_raycaster)_raycaster.enabled = true;
         _canvasGroup.alpha = 0f;
         _tween = Tween.Alpha(_canvasGroup, 1f,0.3f);
       
    }

    public void Hide()
    {
        _tween.Complete();
        if(!gameObject.activeInHierarchy)return;
        if(_raycaster)_raycaster.enabled = false;
        _canvasGroup.alpha = 1f;
        _tween = Tween.Alpha(_canvasGroup, 0f,0.3f);
        _tween.OnComplete(()=>gameObject.SetActive(false));
    }

    private void OnDestroy()
    {
        _tween.Stop();
    }
}
