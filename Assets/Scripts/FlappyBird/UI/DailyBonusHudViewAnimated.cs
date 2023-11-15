using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public sealed class DailyBonusHudViewAnimated : MonoBehaviour
{
    [SerializeField]
    private float _sequencePreDelay;

    [SerializeField]
    private float _perItemDuration;

    [SerializeField]
    private AnimationCurve _curveScale;

    private List<DailyBonusItemView> _items;

    private Sequence _sequence;

    private void OnDisable()
    {
        KillTween();
    }

    public void InitializeElements(DailyBonusItemView[] items)
    {
        _items = new List<DailyBonusItemView>(items);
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

    private Tween TweenPerItem(DailyBonusItemView item)
    {
        item.transform.localScale = Vector3.zero;

        return DOTween.To(
            () => 0f,
            (value01) =>
            {
                item.SetAlpha(value01);
                item.transform.localScale = Vector3.one * _curveScale.Evaluate(value01);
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
