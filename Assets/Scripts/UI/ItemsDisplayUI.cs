using System.Collections;
using System.Collections.Generic;
using ObjectPooling;
using SimpleJSON;
using TMPro;
using UnityEngine;

public class ItemsDisplayUI : BaseUI
{
    [SerializeField]ItemDisplay _itemDisplayPrefab;
    [SerializeField]Transform _content;
    private List<ItemDisplay>  _itemDisplays =new();

    public void ShowItem(IEnumerable<string> items)
    {
        foreach (var item in items)
        {
          var display =  ObjectPoolManager.Instance.Get(_itemDisplayPrefab);
          display.transform.SetParent(_content,false);
          _itemDisplays.Add(display);
          display.SetDisplay(item);
        }
    }

    public override void Hide()
    {
        base.Hide();
        foreach (var display in _itemDisplays)
        {
            ObjectPoolManager.Instance.Release(display);
        }
        _itemDisplays.Clear();
    }
}
