using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using Project;
using System;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class GameFailureHudModel : Observable
{
    public sealed class Localization
    {
        public string Score;
        public string Best;
        public string Total;

        public string AdvPopup;
        public string Continue;
        public string Retry;
        public string Menu;
    }

    public CurrencyWallet MainWallet;
    public CurrencyWallet GameplayWallet;
    public bool ExtraLifeAvailable;
    public bool HasAdblocker;
    public int Score;
    public int PreviousMaxScore;
    public int Total;
    public Localization I18N;
}

public sealed class GameFailureHudView : BaseHudWithModel<GameFailureHudModel>
{
    public event Action OnRetryButtonClicked;
    public event Action OnMenuButtonClicked;
    public event Action OnAdvButtonClicked;

    [SerializeField]
    private CurrencyCollectionView _currencyCollectionView;

    [SerializeField]
    private Text _txtScore;

    [SerializeField]
    private Text _txtMaxScore;

    [SerializeField]
    private Text _txtTotal;

    [SerializeField]
    private GameObject _scoreNotification;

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

    [Header("Localization")]
    [SerializeField]
    private Text _textScore;

    [SerializeField]
    private Text _textBest;

    [SerializeField]
    private Text _textTotal;

    [SerializeField]
    private Text _textAdvPopup;

    [SerializeField]
    private Text[] _textContinue;

    [SerializeField]
    private Text _textRetry;

    [SerializeField]
    private Text _textMenu;

    protected override void OnEnable()
    {
        _btnRetry.onClick.AddListener(ButtonRetryClickHandler);
        _btnMenu.onClick.AddListener(ButtonMenuClickHandler);

        if (_viewAnimated != null && _viewAnimated.enabled)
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

            _mobileView.Show(model.ExtraLifeAvailable, !model.HasAdblocker);
        }

        _currencyCollectionView.Lerp(model.MainWallet, model.GameplayWallet);

        UpdateLocalizedText();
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
            _scoreNotification.SetActive(newMaxScore);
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

    private void UpdateLocalizedText()
    {
        _textScore.text = Model.I18N.Score;
        _textBest.text = Model.I18N.Best;
        _textTotal.text = Model.I18N.Total;

        _textAdvPopup.text = Model.I18N.AdvPopup;
        foreach (var item in _textContinue)
        {
            item.text = Model.I18N.Continue;
        }
        _textRetry.text = Model.I18N.Retry;
        _textMenu.text = Model.I18N.Menu;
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

    [Inject]
    private LocalizationManager _localizationManager;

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
            MainWallet = _currencyManager.MainWallet,
            GameplayWallet = _currencyManager.GameplayWallet,
            Total = _total,
            Score = _score,
            PreviousMaxScore = _previousMaxScore,
            ExtraLifeAvailable =
                _allowContinue
                && (_gameModel.HasAdblocker || _advertisementManager.CanShowRewardedAdv()),
            HasAdblocker = _gameModel.HasAdblocker,
            I18N = new GameFailureHudModel.Localization(),
        };

        PopulateLocalizedText();

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnRetryButtonClicked -= View_OnRetryButtonClicked;
        _view.OnMenuButtonClicked -= View_OnMenuButtonClicked;
        _view.OnAdvButtonClicked -= View_OnAdvButtonClicked;
        _advertisementManager.OnRewardedShown -= AdvertisementManager_OnRewardedShown;
    }

    private void PopulateLocalizedText()
    {
        _viewModel.I18N.Score = _localizationManager.GetValue("failure_score");
        _viewModel.I18N.Best = _localizationManager.GetValue("failure_best");
        _viewModel.I18N.Total = _localizationManager.GetValue("failure_total");

        _viewModel.I18N.AdvPopup = _localizationManager.GetValue("failure_adv_popup");
        _viewModel.I18N.Continue = _localizationManager.GetValue("failure_continue");
        _viewModel.I18N.Retry = _localizationManager.GetValue("failure_retry");
        _viewModel.I18N.Menu = _localizationManager.GetValue("failure_menu");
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
