using System;
using Game.Core.UI;
using Game.UI.Hud;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Text = TMPro.TextMeshProUGUI;

public sealed class TutorialHudView : BaseHud
{
    public event Action OnContinueClicked;

    [Header("Finger")]
    [SerializeField]
    private float _moveTweenDuration;

    [SerializeField]
    private int _pixelHeight;

    [Space]
    [SerializeField]
    private RectTransform _finger;

    [SerializeField]
    private Image _imgFinger;

    [SerializeField]
    private Sprite _spriteFingerUp;

    [SerializeField]
    private Sprite _spriteFingerDown;

    [Header("Popup")]
    [SerializeField]
    private RectTransform _popup;

    [SerializeField]
    private int _popupVerticalSpacing;

    [SerializeField]
    private GameObject[] _texts;

    [SerializeField]
    private GameObject _popupContainer;

    [SerializeField]
    private Button _btnContinue;

    [Header("Mask")]
    [SerializeField]
    private GameObject _maskContainer;

    [SerializeField]
    private RectTransform[] _mask;

    [SerializeField]
    private TutorialHudViewAnimated _viewAnimated;

    private Tween _fingerTween;

    private Vector2 _fingerCachedAnchoredPosition;

    private void Start()
    {
        _fingerCachedAnchoredPosition = _finger.anchoredPosition;
    }

    protected override void OnEnable()
    {
        _btnContinue.onClick.AddListener(ButtonContinueClickHandler);
    }

    protected override void OnDisable()
    {
        _btnContinue.onClick.RemoveListener(ButtonContinueClickHandler);

        KillFingerTween();
    }

    public void SetFingerActive(bool active)
    {
        _finger.gameObject.SetActive(active);

        KillFingerTween();
    }

    public void SetPopupActive(bool active)
    {
        _popupContainer.SetActive(active);
    }

    public void SetPopupText(string id)
    {
        if (_viewAnimated != null)
        {
            _viewAnimated.DoAnimation();
        }

        for (int i = 0; i < _texts.Length; i++)
        {
            var active = _texts[i].name.EndsWith(id);
            _texts[i].SetActive(active);

            if (active)
            {
                var text = _texts[i].GetComponent<Text>();
                text.ExpandHeight();
                var height = text.rectTransform.sizeDelta.y;
                var sizeDelta = _popup.sizeDelta;
                sizeDelta.y = height + _popupVerticalSpacing;
                _popup.sizeDelta = sizeDelta;
            }
        }
    }

    public void SetMaskActive(bool active)
    {
        _maskContainer.SetActive(active);
    }

    public void SetMaskPosition(Vector3 screenPosition)
    {
        foreach (var mask in _mask)
        {
            mask.position = screenPosition;
        }
    }

    public void SetMaskSize(int circleSize)
    {
        var sizeDelta = Vector2.one * circleSize;

        foreach (var mask in _mask)
        {
            mask.sizeDelta = sizeDelta;
        }
    }

    public void PlayUp()
    {
        KillFingerTween();

        PlayInDirection(1);
    }

    public void PlayDown()
    {
        KillFingerTween();

        PlayInDirection(-1);
    }

    private void KillFingerTween()
    {
        if (_fingerTween != null)
        {
            _fingerTween.Kill();
            _fingerTween = null;
        }
    }

    public void PlayInDirection(int direction)
    {
        KillFingerTween();

        direction = Mathf.Clamp(direction, -1, 1);

        var position = _fingerCachedAnchoredPosition;
        var endPosition = position + Vector2.up * direction * _pixelHeight;

        _finger.anchoredPosition = _fingerCachedAnchoredPosition;

        var moveTween = _finger
            .DOAnchorPos(endPosition, _moveTweenDuration)
            .SetEase(Ease.InOutQuad)
            .OnComplete(() =>
            {
                _imgFinger.sprite = _spriteFingerUp;
            });

        Sequence s = DOTween.Sequence();
        s.SetDelay(0.5f);
        s.InsertCallback(0, () => _imgFinger.sprite = _spriteFingerDown);
        s.Append(moveTween);
        s.AppendInterval(0.5f);
        s.SetLoops(-1, LoopType.Yoyo);

        _fingerTween = s;
    }

    private void ButtonContinueClickHandler()
    {
        OnContinueClicked.SafeInvoke();
    }
}

public sealed class TutorialHudMediator : Mediator<TutorialHudView>
{
    public TutorialHudView Hud => _view;

    protected override void Show() { }

    protected override void Hide() { }
}
