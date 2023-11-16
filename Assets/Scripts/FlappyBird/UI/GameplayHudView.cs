using System;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Text = TMPro.TextMeshProUGUI;

public sealed class GameplayHudModel : Observable
{
    public int Score;
    public int Coins;
}

public sealed class GameplayHudView : BaseHudWithModel<GameplayHudModel>
{
    public event Action OnPauseButtonClicked;

    [SerializeField]
    private Text _txtScore;

    [SerializeField]
    private Text _txtCoins;

    [SerializeField]
    private Button _btnPause;

    [Header("White flash animation")]
    [SerializeField]
    private Image _imgWhite;

    [SerializeField]
    private AnimationCurve _curveAlpha;

    [SerializeField]
    private float _tweenDuration;

    private float _tweenProgress01;
    private Tween _tween;

    protected override void OnEnable()
    {
        _btnPause.onClick.AddListener(ButtonPauseClickHandler);
    }

    protected override void OnDisable()
    {
        _btnPause.onClick.RemoveListener(ButtonPauseClickHandler);

        KillTween();
    }

    protected override void OnModelChanged(GameplayHudModel model)
    {
        _txtScore.text = $"{model.Score}";
        _txtCoins.text = $"{model.Coins}";
    }

    private void ButtonPauseClickHandler()
    {
        OnPauseButtonClicked.SafeInvoke();
    }

    public void DoWhtieAnimation()
    {
        KillTween();

        if (_imgWhite == null)
        {
            return;
        }

        _tweenProgress01 = 0;
        SetImageAlpha(0);

        var tween1 = DOTween.To(
            () => _tweenProgress01,
            (value) =>
            {
                _tweenProgress01 = value;
                var alpha = _curveAlpha.Evaluate(_tweenProgress01);
                SetImageAlpha(alpha);
            },
            1,
            _tweenDuration
        );
    }

    private void SetImageAlpha(float alpha)
    {
        var color = Color.white;
        color.a = alpha;
        _imgWhite.color = color;
    }

    private void KillTween()
    {
        if (_tween != null)
        {
            _tween.Kill();
            _tween = null;
        }
    }
}

public sealed class GameplayHudMediator : Mediator<GameplayHudView>
{
    public event Action OnPauseClicked;

    [Inject]
    private ScoreManager _scoreManager;

    [Inject]
    private CurrencyManager _currencyManager;

    private GameplayHudModel _viewModel;

    protected override void Show()
    {
        _view.OnPauseButtonClicked += View_OnPauseButtonClicked;
        _scoreManager.OnScoreChanged += ScoreManager_OnScoreChanged;
        _currencyManager.GetCollectedCurrency(CurrencyType.Coins).OnAmountChanged +=
            CurrencyManager_OnCollectedCoinsChanged;

        _viewModel = new GameplayHudModel
        {
            Score = _scoreManager.Score,
            Coins = _currencyManager.GetCollectedCurrency(CurrencyType.Coins).Amount,
        };

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnPauseButtonClicked -= View_OnPauseButtonClicked;
        _scoreManager.OnScoreChanged -= ScoreManager_OnScoreChanged;
        _currencyManager.GetCollectedCurrency(CurrencyType.Coins).OnAmountChanged -=
            CurrencyManager_OnCollectedCoinsChanged;
    }

    public void DoWhiteAnimation()
    {
        _view.DoWhtieAnimation();
    }

    private void ScoreManager_OnScoreChanged()
    {
        _viewModel.Score = _scoreManager.Score;
        _viewModel.SetChanged();
    }

    private void CurrencyManager_OnCollectedCoinsChanged(CurrencyItem item)
    {
        _viewModel.Coins = item.Amount;
        _viewModel.SetChanged();
    }

    private void View_OnPauseButtonClicked()
    {
        OnPauseClicked.SafeInvoke();
    }
}
