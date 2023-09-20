using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public sealed class CreditsHudViewAnimated : MonoBehaviour
{
    [SerializeField]
    private float _sequencePreDelay;

    [SerializeField]
    private float _perItemDuration;

    private List<CreditsEntryView> _items;

    private Sequence _sequence;

    private void OnDisable()
    {
        KillTween();
    }

    public void InitializeElements(CreditsEntryView[] items)
    {
        _items = new List<CreditsEntryView>(items);
    }

    public void DoAnimation()
    {
        for (int i = 0; i < _items.Count; i++)
        {
            _items[i].SetAlpha(0);
        }

        _sequence = DOTween.Sequence();
        _sequence.SetDelay(_sequencePreDelay);

        for (int i = 0; i < _items.Count; i++)
        {
            var tween = TweenPerItem(_items[i]);
            _sequence.Append(tween);
        }
    }

    private Tween TweenPerItem(CreditsEntryView item)
    {
        return DOTween.To(
            () => 0f,
            (value) =>
            {
                item.SetAlpha(value);
            },
            1f,
            _perItemDuration
        );
    }

    private void KillTween()
    {
        if (_sequence != null)
        {
            _sequence.Kill();
            _sequence = null;
        }
    }
}
