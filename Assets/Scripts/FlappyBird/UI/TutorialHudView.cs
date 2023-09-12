using System;
using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Text = TMPro.TextMeshProUGUI;

public sealed class TutorialHudModel : Observable
{
    public sealed class Localization
    {
        public string Ok;
        public string Text;
    }

    public Localization I18N;
}

public sealed class TutorialHudView : BaseHudWithModel<TutorialHudModel>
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
    private Text _txtOk;

    [SerializeField]
    private GameObject _text;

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

    private void SetPopupText(string str)
    {
        if (_viewAnimated != null)
        {
            _viewAnimated.DoAnimation();
        }

        var text = _text.GetComponent<Text>();
        text.text = str;
        text.ExpandHeight();
        var height = text.rectTransform.sizeDelta.y;
        var sizeDelta = _popup.sizeDelta;
        sizeDelta.y = height + _popupVerticalSpacing;
        _popup.sizeDelta = sizeDelta;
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

    protected override void OnApplyModel(TutorialHudModel model)
    {
        _txtOk.text = model.I18N.Ok;
    }

    protected override void OnModelChanged(TutorialHudModel model)
    {
        SetPopupText(model.I18N.Text);
    }
}

public sealed class TutorialHudMediator : Mediator<TutorialHudView>
{
    [Inject]
    private LocalizationManager _localizationManager;

    private TutorialHudModel _viewModel;

    public TutorialHudView Hud => _view;

    protected override void Show()
    {
        _viewModel = new TutorialHudModel
        {
            I18N = new TutorialHudModel.Localization()
            {
                Ok = _localizationManager.GetValue("tutorial_ok"),
                Text = "",
            }
        };

        _view.Model = _viewModel;
    }

    protected override void Hide() { }

    public void SetPopupText(string id)
    {
        _viewModel.I18N.Text = GetPopupText(id);
        _viewModel.SetChanged();
    }

    private string GetPopupText(string id)
    {
        var key = string.Format("tutorial_text_{0}", id);
        var value = _localizationManager.GetValue(key);
        return value;
    }
}
