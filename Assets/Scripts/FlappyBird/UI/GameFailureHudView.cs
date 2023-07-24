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
    public bool ShowMobileAdvContent;
    public bool HasAdblocker;
    public int Score;
    public int PreviousMaxScore;
    public int Total;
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
            _mobileView.Show(model.ShowMobileAdvContent);

            if (model.HasAdblocker)
            {
                _mobileView.ShowAsFree();
            }
            else
            {
                _mobileView.ShowAsAdvertisement();
            }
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

    [Inject]
    private GameStateManager _gameStateManager;

    [Inject]
    private HudManager _hudManager;

    [Inject]
    private IAdvertisementManager _advertisementManager;

    [Inject]
    private ProjectGameModel _gameModel;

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
            ShowMobileAdvContent = _allowContinue && _advertisementManager.CanShowRewardedAdv(),
            HasAdblocker = _gameModel.HasAdblocker,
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
        _gameStateManager.SwitchToState(new GameplayState());
    }

    private void View_OnMenuButtonClicked()
    {
        _gameStateManager.SwitchToState(new MainMenuState());
    }

    private void View_OnAdvButtonClicked()
    {
        if (_gameModel.HasAdblocker)
        {
            ContinuePlaying();
        }
        else
        {
            _advertisementManager.ShowRewardedAd(REWARDED_ADV_CUSTOM_ID);
        }
    }

    private void AdvertisementManager_OnRewardedShown(string customId)
    {
        if (customId != REWARDED_ADV_CUSTOM_ID)
        {
            return;
        }

        ContinuePlaying();
    }

    private void ContinuePlaying()
    {
        _hudManager.HideAdditional<GameFailureHudMediator>();

        if (_gameStateManager.Current is GameplayState gameplayState)
        {
            gameplayState.ContinuePlaying();
        }
    }
}
