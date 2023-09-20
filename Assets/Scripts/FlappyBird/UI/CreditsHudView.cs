using System;
using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using Project.Config;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public sealed class CreditsHudModel : Observable
{
    public CreditsEntry[] Entries;
}

public sealed class CreditsHudView : BaseHudWithModel<CreditsHudModel>
{
    private const int kAnchoredOffset = 2;

    public event Action OnCloseButtonClicked;

    [SerializeField]
    private Button _btnClose;

    [SerializeField]
    private CreditsEntryView _itemPrefab;

    [SerializeField]
    private Transform _contentParent;

    [SerializeField]
    private ScrollRect _scrollRect;

    [SerializeField]
    private VerticalLayoutGroup _verticalGroup;

    [SerializeField]
    private Button _btnUp;

    [SerializeField]
    private Button _btnDown;

    [SerializeField]
    private CreditsHudViewAnimated _viewAnimated;

    [SerializeField]
    private bool _doScrollAnimation;

    [SerializeField]
    private float _tweenScrollDuration;

    private CreditsEntryView[] _items;

    private Tween _tweenScroll;

    protected override void OnEnable()
    {
        _btnClose.onClick.AddListener(ButtonCloseClickHandler);
        _btnUp.onClick.AddListener(ButtonUpClickHandler);
        _btnDown.onClick.AddListener(ButtonDownClickHandler);
        _scrollRect.onValueChanged.AddListener(ScrollRectOnValueChanged);
    }

    protected override void OnDisable()
    {
        _btnClose.onClick.RemoveListener(ButtonCloseClickHandler);
        _btnUp.onClick.RemoveListener(ButtonUpClickHandler);
        _btnDown.onClick.RemoveListener(ButtonDownClickHandler);
        _scrollRect.onValueChanged.RemoveListener(ScrollRectOnValueChanged);

        KillTween();
    }

    private void ButtonCloseClickHandler()
    {
        OnCloseButtonClicked.SafeInvoke();
    }

    protected override void OnApplyModel(CreditsHudModel model)
    {
        _contentParent.DestroyChildrens();

        _items = new CreditsEntryView[model.Entries.Length];

        for (int i = 0; i < model.Entries.Length; i++)
        {
            var item = Instantiate(_itemPrefab, _contentParent);
            item.Model = new CreditsEntryModel() { Entry = model.Entries[i], };
            _items[i] = item;
        }

        if (_viewAnimated != null && _viewAnimated.enabled)
        {
            _viewAnimated.InitializeElements(_items);
            _viewAnimated.DoAnimation();
        }

        CreateEmpty();

        // Dima: harcoded here, "anchoredPosition" for all items are equal to Vector2.zero in the current frame
        _btnUp.gameObject.SetActive(false);
        _btnDown.gameObject.SetActive(true);
    }

    protected override void OnModelChanged(CreditsHudModel model) { }

    private void ScrollRectOnValueChanged(Vector2 _)
    {
        UpdateArrowButtonsActiveState();
    }

    private void ButtonUpClickHandler()
    {
        if (GetAnchoredHeightForPreviousItem(out var y))
        {
            SetScrollAnchoredY(y);
        }
    }

    private void ButtonDownClickHandler()
    {
        if (GetAnchoredHeightForNextItem(out var y))
        {
            SetScrollAnchoredY(y);
        }
    }

    private void SetScrollAnchoredY(float value)
    {
        var content = _contentParent as RectTransform;
        var pos = content.anchoredPosition;
        pos.y = value;

        KillTween();

        if (_doScrollAnimation)
        {
            _tweenScroll = content
                .DOAnchorPos(pos, _tweenScrollDuration, true)
                .OnComplete(() =>
                {
                    content.anchoredPosition = pos;
                });
        }
        else
        {
            content.anchoredPosition = pos;
        }
    }

    private int GetItemAbsAnchoredY(CreditsEntryView item)
    {
        return Mathf.FloorToInt(Mathf.Abs(item.rectTransform.anchoredPosition.y));
    }

    private bool GetAnchoredHeightForPreviousItem(out int result)
    {
        result = 0;

        var spacing = Mathf.FloorToInt(_verticalGroup.spacing);

        var currentHeight = Mathf.FloorToInt(_scrollRect.content.anchoredPosition.y);

        for (int i = _items.Length - 1; i >= 0; i--)
        {
            var h = GetItemAbsAnchoredY(_items[i]) - spacing;

            if (h < currentHeight)
            {
                result = h;
                return true;
            }
        }

        return false;
    }

    private bool GetAnchoredHeightForNextItem(out int result)
    {
        result = 0;

        var spacing = Mathf.FloorToInt(_verticalGroup.spacing);
        var currentHeight = Mathf.FloorToInt(_scrollRect.content.anchoredPosition.y);

        var firstItem = GetItemAbsAnchoredY(_items[0]) - _verticalGroup.padding.top;
        if (currentHeight < firstItem)
        {
            if (_items.Length > 1)
            {
                var h = GetItemAbsAnchoredY(_items[1]) - spacing;
                result = h + kAnchoredOffset;
                return true;
            }

            result = firstItem;
            return true;
        }

        for (int i = 0; i < _items.Length - 1; i++)
        {
            var h1 = GetItemAbsAnchoredY(_items[i]) - spacing;
            var h2 = GetItemAbsAnchoredY(_items[i + 1]) - spacing;
            if (currentHeight >= h1 && currentHeight < h2)
            {
                result = h2 + kAnchoredOffset;
                break;
            }
        }

        var totalHeight = _scrollRect.content.sizeDelta.y;
        var visibleHeight = (_scrollRect.transform as RectTransform).sizeDelta.y;
        if (result >= totalHeight - visibleHeight)
        {
            return false;
        }

        return true;
    }

    private bool CanMoveUp()
    {
        return GetAnchoredHeightForPreviousItem(out var _);
    }

    private bool CanMoveDown()
    {
        return GetAnchoredHeightForNextItem(out var _);
    }

    private void UpdateArrowButtonsActiveState()
    {
        _btnUp.gameObject.SetActive(CanMoveUp());
        _btnDown.gameObject.SetActive(CanMoveDown());
    }

    private void KillTween()
    {
        if (_tweenScroll != null)
        {
            _tweenScroll.Kill();
            _tweenScroll = null;
        }
    }

    private void CreateEmpty()
    {
        var empty = new GameObject("EMPTY", typeof(RectTransform));
        empty.transform.SetParent(_contentParent);
        var vertical = empty.AddComponent<VerticalLayoutGroup>();
        vertical.childControlHeight = false;
        vertical.childControlWidth = false;

        var img = new GameObject("Image", typeof(Image)).GetComponent<Image>();
        img.transform.SetParent(empty.transform);
        img.rectTransform.sizeDelta = new Vector2(100, 500);
        img.enabled = false;
    }
}

public sealed class CreditsHudMediator : Mediator<CreditsHudView>
{
    public event Action OnClose;

    [Inject]
    private ProjectGameConfig _gameConfig;

    protected override void Show()
    {
        _view.OnCloseButtonClicked += View_OnCloseButtonClicked;

        _view.Model = new CreditsHudModel
        {
            Entries = _gameConfig.GameSettings.Credits.Entries.ToArray(),
        };
    }

    protected override void Hide()
    {
        _view.OnCloseButtonClicked -= View_OnCloseButtonClicked;
    }

    private void View_OnCloseButtonClicked()
    {
        OnClose.SafeInvoke();
    }
}
