using DG.Tweening;
using Game.Core.UI;
using Game.UI.Hud;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class TutorialHudView : BaseHud
{
    [SerializeField]
    private float _moveTweenDuration;

    [SerializeField]
    private int _pixelHeight;

    [SerializeField]
    private float _fadeTweenDuration;

    [Space]
    [SerializeField]
    private RectTransform _finger;

    [SerializeField]
    private CanvasGroup _fingerCanvasGroup;

    [SerializeField]
    private CanvasGroup _containerCanvasGroup;

    [SerializeField]
    private Image _imgFinger;

    [SerializeField]
    private Sprite _spriteFingerUp;

    [SerializeField]
    private Sprite _spriteFingerDown;

    private Tween _moveTween;
    private Sequence _fadeTween;

    protected override void OnEnable()
    {
        _fingerCanvasGroup.alpha = 1;
        _containerCanvasGroup.alpha = 0;
    }

    protected override void OnDisable()
    {
        KillMoveTween();
        KillFadeTween();
    }

    public void PlayUp()
    {
        KillMoveTween();

        PlayInDirection(1);
    }

    public void PlayDown()
    {
        KillMoveTween();

        PlayInDirection(-1);
    }

    public void HideFinger()
    {
        _fadeTween = DOTween.Sequence();
        var t1 = _fingerCanvasGroup.DOFade(0, _fadeTweenDuration);
        var t2 = _containerCanvasGroup.DOFade(1, _fadeTweenDuration);
        _fadeTween.Append(t1);
        _fadeTween.Join(t2);
    }

    private void KillFadeTween()
    {
        if (_fadeTween != null)
        {
            _fadeTween.Kill();
            _fadeTween = null;
        }
    }

    private void KillMoveTween()
    {
        if (_moveTween != null)
        {
            _moveTween.Kill();
            _moveTween = null;
        }
    }

    private void PlayInDirection(int direction)
    {
        direction = Mathf.Clamp(direction, -1, 1);

        var position = _finger.anchoredPosition;
        var endPosition = position + Vector2.up * direction * _pixelHeight;

        _imgFinger.sprite = _spriteFingerDown;

        _finger
            .DOAnchorPos(endPosition, _moveTweenDuration)
            .OnComplete(() =>
            {
                _imgFinger.sprite = _spriteFingerUp;
            });
    }
}

public sealed class TutorialHudMediator : Mediator<TutorialHudView>
{
    protected override void Show() { }

    protected override void Hide() { }

    public void PlayUp()
    {
        _view.PlayUp();
    }

    public void PlayDown()
    {
        _view.PlayDown();
    }

    public void GotIt()
    {
        _view.HideFinger();
    }
}
