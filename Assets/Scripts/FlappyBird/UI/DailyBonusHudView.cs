using System;
using System.Collections.Generic;
using Core;
using Game.Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class DailyBonusHudModel : Observable
{
    public sealed class Localization
    {
        public string Title;
    }

    public string CountdownTimer;

    public Localization I18N;
    public List<DailyBonusItemModel> ItemModels;
}

public sealed class DailyBonusHudView : BaseHudWithModel<DailyBonusHudModel>
{
    public event Action OnCloseButtonClicked;
    public event Action<int> OnItemClicked;

    [SerializeField]
    private Text _txtTitle;

    [SerializeField]
    private Text _txtCountdownTimer;

    [SerializeField]
    private Button _btnClose;

    [SerializeField]
    private DailyBonusItemView[] _items;

    protected override void OnEnable()
    {
        _btnClose.onClick.AddListener(ButtonCloseClickHandler);
    }

    protected override void OnDisable()
    {
        _btnClose.onClick.RemoveListener(ButtonCloseClickHandler);
    }

    protected override void OnApplyModel(DailyBonusHudModel model)
    {
        _txtTitle.text = model.I18N.Title;

        if (_items.Length != model.ItemModels.Count)
        {
            Debug.LogWarning("DailyBonusHudView collection size mismatch");

            for (int i = 0; i < _items.Length; i++)
            {
                var active = i < model.ItemModels.Count;
                _items[i].gameObject.SetActive(active);
            }
        }

        var length = Mathf.Min(_items.Length, model.ItemModels.Count);

        for (int i = 0; i < length; i++)
        {
            _items[i].Model = model.ItemModels[i];
            _items[i].OnButtonClicked += Item_OnButtonClicked;
        }
    }

    protected override void OnModelChanged(DailyBonusHudModel model)
    {
        _txtCountdownTimer.text = model.CountdownTimer;
    }

    private void ButtonCloseClickHandler()
    {
        OnCloseButtonClicked.SafeInvoke();
    }

    private void Item_OnButtonClicked(int index)
    {
        OnItemClicked.SafeInvoke(index);
    }
}

public sealed class DailyBonusHudMediator : Mediator<DailyBonusHudView>
{
    public event Action OnClose;

    [Inject]
    private GameConfigScriptableObject _config;

    [Inject]
    private DailyBonusManager _dailyBonusManager;

    [Inject]
    private LocalizationManager _localizationManager;

    [Inject]
    private Timer _timer;

    private DailyBonusHudModel _viewModel;

    protected override void Show()
    {
        _dailyBonusManager.OnIntervalTick += DailyBonusManager_OnIntervalTick;
        _timer.ONE_SECOND_TICK += Timer_ONE_SECOND_TICK;

        _view.OnCloseButtonClicked += View_OnCloseButtonClicked;
        _view.OnItemClicked += View_OnItemClicked;

        _viewModel = new DailyBonusHudModel
        {
            I18N = new DailyBonusHudModel.Localization
            {
                Title = _localizationManager.GetValue("todo_Daily Bonus"),
            },
            CountdownTimer = PrettyTime(),
            ItemModels = new List<DailyBonusItemModel>(),
        };

        PopulateRewardModels();

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _dailyBonusManager.OnIntervalTick -= DailyBonusManager_OnIntervalTick;
        _timer.ONE_SECOND_TICK -= Timer_ONE_SECOND_TICK;

        _view.OnCloseButtonClicked -= View_OnCloseButtonClicked;
        _view.OnItemClicked -= View_OnItemClicked;
    }

    private string PrettyTime()
    {
        var seconds = _dailyBonusManager.GetSecondsToNextReward();
        var ts = TimeSpan.FromSeconds(seconds);
        var prettyTime = ts.ToString("c");

        return _dailyBonusManager.IsTodayRewardClaimed()
            ? $"new in {prettyTime}"
            : $"available {prettyTime}";
    }

    private void PopulateRewardModels()
    {
        var topTextTemplate = "todo_Day {0}";

        for (int i = 0; i < _config.DailyBonusRewards.Length; i++)
        {
            var reward = _config.DailyBonusRewards[i];

            var model = new DailyBonusItemModel()
            {
                Index = i,
                Sprite = reward.Sprite,
                IsCollected = true, // dynamic
                IsPopupActive = true, // dynamic
                I18N = new DailyBonusItemModel.Localization
                {
                    Top = string.Format(topTextTemplate, i + 1),
                    Bottom = reward.Text,
                    Popup = "", // dynamic
                },
            };

            UpdateItemModelCollectState(model);
            UpdateItemModelPopupState(model);
            UpdateItemModelPopupText(model);

            _viewModel.ItemModels.Add(model);
        }
    }

    private void UpdateItemModelCollectState(DailyBonusItemModel model)
    {
        model.IsCollected = _dailyBonusManager.NextRewardIndex > model.Index;
    }

    private void UpdateItemModelPopupState(DailyBonusItemModel model)
    {
        model.IsPopupActive = _dailyBonusManager.NextRewardIndex == model.Index;
    }

    private void UpdateItemModelPopupText(DailyBonusItemModel model)
    {
        var keyToday = "todo_today";
        var keyTomorrow = "todo_tomorrow";
        var key = _dailyBonusManager.IsTodayRewardClaimed() ? keyTomorrow : keyToday;
        model.I18N.Popup = _localizationManager.GetValue(key);
    }

    private void UpdateAllItemModels()
    {
        for (int i = 0; i < _viewModel.ItemModels.Count; i++)
        {
            var itemModel = _viewModel.ItemModels[i];
            UpdateItemModelCollectState(itemModel);
            UpdateItemModelPopupState(itemModel);
            UpdateItemModelPopupText(itemModel);
            itemModel.SetChanged();
        }
    }

    private void View_OnCloseButtonClicked()
    {
        OnClose.SafeInvoke();
    }

    private void View_OnItemClicked(int index)
    {
        if (_dailyBonusManager.TryClaimReward(index))
        {
            UpdateAllItemModels();
        }
    }

    private void DailyBonusManager_OnIntervalTick()
    {
        UpdateAllItemModels();
    }

    private void Timer_ONE_SECOND_TICK()
    {
        _viewModel.CountdownTimer = PrettyTime();
        _viewModel.SetChanged();
    }
}
