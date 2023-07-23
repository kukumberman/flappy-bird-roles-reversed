using System;
using Core;
using Game.Core.UI;
using Game.Enums;
using Game.Managers;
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
    public bool IsMusicEnabled;
    public bool IsSfxEnabled;
    public bool TutorialToggleVisible;
    public bool TutorialToggleChecked;
}

public sealed class MenuHudView : BaseHudWithModel<MenuHudModel>
{
    public event Action OnPlayButtonClicked;
    public event Action OnSfxButtonClicked;
    public event Action OnMusicButtonClicked;
    public event Action<bool> OnToggleValueChanged;

    [SerializeField]
    private Text _txtMaxScore;

    [SerializeField]
    private Button _btnPlay;

    [SerializeField]
    private Toggle _tutorialToggle;

    [SerializeField]
    private SoundButtonsView _soundButtonsView;

    protected override void OnEnable()
    {
        _btnPlay.onClick.AddListener(ButtonPlayClickHandler);
        _tutorialToggle.onValueChanged.AddListener(ToggleTutorialValueChanged);
        _soundButtonsView.OnSfxButtonClicked += ButtonSfxClickHandler;
        _soundButtonsView.OnMusicButtonClicked += ButtonMusicClickHandler;
    }

    protected override void OnDisable()
    {
        _btnPlay.onClick.RemoveListener(ButtonPlayClickHandler);
        _tutorialToggle.onValueChanged.RemoveListener(ToggleTutorialValueChanged);
        _soundButtonsView.OnSfxButtonClicked -= ButtonSfxClickHandler;
        _soundButtonsView.OnMusicButtonClicked -= ButtonMusicClickHandler;
    }

    protected override void OnModelChanged(MenuHudModel model)
    {
        _txtMaxScore.text = $"{model.MaxScore}";
        _soundButtonsView.UpdateVisual(model.IsSfxEnabled, model.IsMusicEnabled);
        _tutorialToggle.gameObject.SetActive(model.TutorialToggleVisible);
        _tutorialToggle.SetIsOnWithoutNotify(model.TutorialToggleChecked);
    }

    private void ButtonPlayClickHandler()
    {
        OnPlayButtonClicked.SafeInvoke();
    }

    private void ButtonSfxClickHandler()
    {
        OnSfxButtonClicked.SafeInvoke();
    }

    private void ButtonMusicClickHandler()
    {
        OnMusicButtonClicked.SafeInvoke();
    }

    private void ToggleTutorialValueChanged(bool isOn)
    {
        OnToggleValueChanged.SafeInvoke(isOn);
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

    [Inject]
    private HudManager _hudManager;

    private MenuHudModel _viewModel;

    protected override void Show()
    {
        _view.OnPlayButtonClicked += View_OnPlayButtonClicked;
        _view.OnSfxButtonClicked += View_OnSfxButtonClicked;
        _view.OnMusicButtonClicked += View_OnMusicButtonClicked;
        _view.OnToggleValueChanged += View_OnToggleValueChanged;

        _viewModel = new MenuHudModel
        {
            MaxScore = _scoreManager.MaxScore,
            IsSfxEnabled = _gameModel.IsSfxEnabled,
            IsMusicEnabled = _gameModel.IsMusicEnabled,
            TutorialToggleVisible =
                _gameModel.MaxScore > 0 && _hudManager.Orientation == HudOrientation.Vertical,
            TutorialToggleChecked = _gameModel.SkipTutorial,
        };

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnPlayButtonClicked -= View_OnPlayButtonClicked;
        _view.OnSfxButtonClicked -= View_OnSfxButtonClicked;
        _view.OnMusicButtonClicked -= View_OnMusicButtonClicked;
        _view.OnToggleValueChanged -= View_OnToggleValueChanged;
    }

    private void View_OnPlayButtonClicked()
    {
        if (_gameModel.SkipTutorial || _hudManager.Orientation != HudOrientation.Vertical)
        {
            _gameStateManager.SwitchToState(new GameplayState());
        }
        else
        {
            _gameStateManager.SwitchToState(new TutorialState());
        }
    }

    private void View_OnSfxButtonClicked()
    {
        _gameModel.IsSfxEnabled = !_gameModel.IsSfxEnabled;
        _gameModel.Save();
        _viewModel.IsSfxEnabled = _gameModel.IsSfxEnabled;
        _viewModel.SetChanged();
        _audioManager.SetSfxState(_gameModel.IsSfxEnabled);
    }

    private void View_OnMusicButtonClicked()
    {
        _gameModel.IsMusicEnabled = !_gameModel.IsMusicEnabled;
        _gameModel.Save();
        _viewModel.IsMusicEnabled = _gameModel.IsMusicEnabled;
        _viewModel.SetChanged();
        _audioManager.SetMusicState(_gameModel.IsMusicEnabled);
    }

    private void View_OnToggleValueChanged(bool isOn)
    {
        _viewModel.TutorialToggleChecked = isOn;
        _viewModel.SetChanged();

        _gameModel.SkipTutorial = isOn;
        _gameModel.Save();
    }
}
