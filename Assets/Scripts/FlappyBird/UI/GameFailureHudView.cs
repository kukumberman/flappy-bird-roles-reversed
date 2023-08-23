using Core;
using Game.Core.UI;
using Game.Managers;
using Game.States;
using Game.UI.Hud;
using Injection;
using Project;
using Project.States;
using System;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class GameFailureHudModel : Observable
{
    public bool ShowContinueButton;
    public bool HasAdblocker;
    public int Score;
    public int PreviousMaxScore;
    public int Total;
    public int Coins;
}

public sealed class GameFailureHudView : BaseHudWithModel<GameFailureHudModel>
{
    public event Action OnRetryButtonClicked;
    public event Action OnMenuButtonClicked;
    public event Action OnAdvButtonClicked;

    [SerializeField]
    private Text _txtScore;

    [SerializeField]
    private Text _txtMaxScore;

    [SerializeField]
    private Text _txtTotal;

    [SerializeField]
    private Text _txtCoins;

    [SerializeField]
    private GameObject _newScore;

    [SerializeField]
    private Button _btnRetry;

    [SerializeField]
    private Button _btnMenu;

    [SerializeField]
    private GameFailureHudViewAnimated _viewAnimated;

    [SerializeField]
    private bool _animateScore;

    [SerializeField]
    private ScoreViewAnimated _scoreAnimated;

    [SerializeField]
    private GameFailureMobileView _mobileView;

    protected override void OnEnable()
    {
        _btnRetry.onClick.AddListener(ButtonRetryClickHandler);
        _btnMenu.onClick.AddListener(ButtonMenuClickHandler);

        if (_viewAnimated != null)
        {
            _viewAnimated.DoAnimation();
        }

        if (_mobileView != null)
        {
            _mobileView.OnAdvButtonClicked += MobileView_OnAdvButtonClicked;
        }
    }

    protected override void OnDisable()
    {
        _btnRetry.onClick.RemoveListener(ButtonRetryClickHandler);
        _btnMenu.onClick.RemoveListener(ButtonMenuClickHandler);

        if (_mobileView != null)
        {
            _mobileView.OnAdvButtonClicked -= MobileView_OnAdvButtonClicked;
        }
    }

    protected override void OnApplyModel(GameFailureHudModel model)
    {
        if (_mobileView != null)
        {
            if (model.HasAdblocker)
            {
                _mobileView.ShowAsFree();
            }
            else
            {
                _mobileView.ShowAsAdvertisement();
            }

            _mobileView.Show(model.ShowContinueButton);
        }
    }

    protected override void OnModelChanged(GameFailureHudModel model)
    {
        if (_animateScore && _scoreAnimated != null)
        {
            _scoreAnimated.DoAnimation(model.Score, model.PreviousMaxScore);
        }
        else
        {
            var newMaxScore = model.Score > model.PreviousMaxScore;
            var maxScore = newMaxScore ? model.Score : model.PreviousMaxScore;
            _txtScore.text = $"{model.Score}";
            _txtMaxScore.text = $"{maxScore}";
            _newScore.SetActive(newMaxScore);
        }

        _txtCoins.text = $"{model.Coins}";
        _txtTotal.text = $"{model.Total}";
    }

    private void ButtonRetryClickHandler()
    {
        OnRetryButtonClicked.SafeInvoke();
    }

    private void ButtonMenuClickHandler()
    {
        OnMenuButtonClicked.SafeInvoke();
    }

    private void MobileView_OnAdvButtonClicked()
    {
        OnAdvButtonClicked.SafeInvoke();
    }
}

public sealed class GameFailureHudMediator : Mediator<GameFailureHudView>
{
    private const string REWARDED_ADV_CUSTOM_ID = "continueGameplay";

    public event Action OnContinuePlaying;
    public event Action OnRetryClicked;
    public event Action OnMenuClicked;

    [Inject]
    private IAdvertisementManager _advertisementManager;

    [Inject]
    private ProjectGameModel _gameModel;

    [Inject]
    private CurrencyManager _currencyManager;

    private GameFailureHudModel _viewModel;

    private int _total;
    private int _score;
    private int _previousMaxScore;
    private bool _allowContinue;

    public GameFailureHudMediator(int score, int previousMaxScore, int total, bool allowContinue)
    {
        _total = total;
        _score = score;
        _previousMaxScore = previousMaxScore;
        _allowContinue = allowContinue;
    }

    protected override void Show()
    {
        _view.OnRetryButtonClicked += View_OnRetryButtonClicked;
        _view.OnMenuButtonClicked += View_OnMenuButtonClicked;
        _view.OnAdvButtonClicked += View_OnAdvButtonClicked;
        _advertisementManager.OnRewardedShown += AdvertisementManager_OnRewardedShown;

        _viewModel = new GameFailureHudModel
        {
            Total = _total,
            Score = _score,
            PreviousMaxScore = _previousMaxScore,
            ShowContinueButton =
                _allowContinue
                && (_gameModel.HasAdblocker || _advertisementManager.CanShowRewardedAdv()),
            HasAdblocker = _gameModel.HasAdblocker,
            Coins = _currencyManager.CollectedCoins,
        };

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnRetryButtonClicked -= View_OnRetryButtonClicked;
        _view.OnMenuButtonClicked -= View_OnMenuButtonClicked;
        _view.OnAdvButtonClicked -= View_OnAdvButtonClicked;
        _advertisementManager.OnRewardedShown -= AdvertisementManager_OnRewardedShown;
    }

    private void View_OnRetryButtonClicked()
    {
        OnRetryClicked.SafeInvoke();
    }

    private void View_OnMenuButtonClicked()
    {
        OnMenuClicked.SafeInvoke();
    }

    private void View_OnAdvButtonClicked()
    {
        if (_gameModel.HasAdblocker)
        {
            OnContinuePlaying.SafeInvoke();
        }
        else
        {
            if (_advertisementManager.CanShowRewardedAdv())
            {
                _advertisementManager.ShowRewardedAd(REWARDED_ADV_CUSTOM_ID);
            }
            else
            {
                // Dima: video is not loaded, continue playing by default
                // Dima: this code is executed when user closes rewarded-interstitial video and clicks "continue" button again
                OnContinuePlaying.SafeInvoke();
            }
        }
    }

    private void AdvertisementManager_OnRewardedShown(string customId)
    {
        if (customId != REWARDED_ADV_CUSTOM_ID)
        {
            return;
        }

        OnContinuePlaying.SafeInvoke();
    }
}
