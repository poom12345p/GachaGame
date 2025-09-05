using PrimeTween;
using TMPro;
using UnityEngine;

public class BroadcastText : MonoBehaviour,IPoolable
{
    public RectTransform RectTransform => _rectTransform;
    [SerializeField]TMP_Text text;
    [SerializeField]RectTransform _rectTransform;
    private Tween tween;
    
    #region IPoolable
    public GameObject OriginPref { get; set; }
    public void OnGet()
    {
        gameObject.SetActive(true);
    }

    public void OnRelease()
    {
        gameObject.SetActive(false);
    }

    public void OnDestroy()
    {
        tween.Stop();
    }
    #endregion
    
    public void SetText(string text)
    {
        this.text.SetText(text);
    }

    
    public Tween Move(float PosX, float duration)
    {
        tween.Complete();
        var tweenSettingsFloat = new TweenSettings<float>(endValue: PosX, duration, updateType: UpdateType.FixedUpdate,ease: Ease.Linear);
        var newTween = Tween.PositionX(transform,tweenSettingsFloat);
        tween = newTween;
        return newTween;
    }
    
    
}
