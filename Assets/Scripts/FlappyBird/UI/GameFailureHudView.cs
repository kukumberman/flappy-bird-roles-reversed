using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using Project;
using Project.Enums;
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
    public InputType InputType;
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

    private InputType _previousInputType;

    private void Awake()
    {
        if (_viewAnimated != null)
        {
            _viewAnimated.OnCompleted.AddListener(UpdateInput);
        }
    }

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

        _previousInputType = model.InputType;

        if (_mobileView != null)
        {
            _mobileView.Show(model.ShowContinueButton);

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
        if (model.InputType != _previousInputType)
        {
            _previousInputType = model.InputType;

            UpdateInput();
        }
    }

    private void UpdateInput()
    {
        HudWithSelection.UpdateHudView(gameObject, Model.InputType);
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
    private InputManager _inputManager;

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

        _inputManager.OnInputTypeChanged += InputManager_OnInputTypeChanged;

        _viewModel = new GameFailureHudModel
        {
            Total = _total,
            Score = _score,
            PreviousMaxScore = _previousMaxScore,
            ShowContinueButton =
                _allowContinue
                && (_gameModel.HasAdblocker || _advertisementManager.CanShowRewardedAdv()),
            HasAdblocker = _gameModel.HasAdblocker,
            InputType = _inputManager.InputType,
        };

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnRetryButtonClicked -= View_OnRetryButtonClicked;
        _view.OnMenuButtonClicked -= View_OnMenuButtonClicked;
        _view.OnAdvButtonClicked -= View_OnAdvButtonClicked;
        _advertisementManager.OnRewardedShown -= AdvertisementManager_OnRewardedShown;

        _inputManager.OnInputTypeChanged -= InputManager_OnInputTypeChanged;
    }

    private void InputManager_OnInputTypeChanged()
    {
        _viewModel.InputType = _inputManager.InputType;
        _viewModel.SetChanged();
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
