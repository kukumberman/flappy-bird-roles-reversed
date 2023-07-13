using System;
using Core;
using Game.Core.UI;
using Game.States;
using Game.UI.Hud;
using Injection;
using Project;
using Project.States;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class MenuHudModel : Observable
{
    public int MaxScore;
    public bool IsAudioEnabled;
}

public sealed class MenuHudView : BaseHudWithModel<MenuHudModel>
{
    public event Action OnPlayButtonClicked;
    public event Action OnAudioButtonClicked;

    [SerializeField]
    private Text _txtMaxScore;

    [SerializeField]
    private Button _btnPlay;

    [SerializeField]
    private Button _btnAudio;

    [SerializeField]
    private Image _imgAudio;

    [Space]
    [SerializeField]
    private Sprite _spriteAudioEnabled;

    [SerializeField]
    private Sprite _spriteAudioDisabled;

    protected override void OnEnable()
    {
        _btnPlay.onClick.AddListener(ButtonPlayerClickHandler);
        _btnAudio.onClick.AddListener(ButtonAudioClickHandler);
    }

    protected override void OnDisable()
    {
        _btnPlay.onClick.RemoveListener(ButtonPlayerClickHandler);
        _btnAudio.onClick.RemoveListener(ButtonAudioClickHandler);
    }

    protected override void OnModelChanged(MenuHudModel model)
    {
        _txtMaxScore.text = $"{model.MaxScore}";
        _imgAudio.sprite = model.IsAudioEnabled ? _spriteAudioEnabled : _spriteAudioDisabled;
    }

    private void ButtonPlayerClickHandler()
    {
        OnPlayButtonClicked.SafeInvoke();
    }

    private void ButtonAudioClickHandler()
    {
        OnAudioButtonClicked.SafeInvoke();
    }
}

public sealed class MenuHudMediator : Mediator<MenuHudView>
{
    [Inject]
    private ScoreManager _scoreManager;

    [Inject]
    private GameStateManager _gameStateManager;

    [Inject]
    private ProjectGameModel _gameModel;

    [Inject]
    private AudioManager _audioManager;

    private MenuHudModel _viewModel;

    protected override void Show()
    {
        _view.OnPlayButtonClicked += View_OnPlayButtonClicked;
        _view.OnAudioButtonClicked += View_OnAudioButtonClicked;

        _viewModel = new MenuHudModel
        {
            MaxScore = _scoreManager.MaxScore,
            IsAudioEnabled = _gameModel.IsAudioEnabled,
        };

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnPlayButtonClicked -= View_OnPlayButtonClicked;
        _view.OnAudioButtonClicked -= View_OnAudioButtonClicked;
    }

    private void View_OnPlayButtonClicked()
    {
        _gameStateManager.SwitchToState(new GameplayState());
    }

    private void View_OnAudioButtonClicked()
    {
        _gameModel.IsAudioEnabled = !_gameModel.IsAudioEnabled;
        _gameModel.Save();
        _viewModel.IsAudioEnabled = _gameModel.IsAudioEnabled;
        _viewModel.SetChanged();
        _audioManager.ChangeVolume(_gameModel.IsAudioEnabled);
    }
}
