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
    public bool IsMusicEnabled;
    public bool IsSfxEnabled;
    public bool TutorialToggleVisible;
    public bool TutorialToggleChecked;
}

public sealed class MenuHudView : BaseHudWithModel<MenuHudModel>
{
    [Serializable]
    private struct SpritePair
    {
        public Sprite On;
        public Sprite Off;
    }

    public event Action OnPlayButtonClicked;
    public event Action OnSfxButtonClicked;
    public event Action OnMusicButtonClicked;
    public event Action<bool> OnToggleValueChanged;

    [SerializeField]
    private Text _txtMaxScore;

    [SerializeField]
    private Button _btnPlay;

    [SerializeField]
    private Button _btnSfx;

    [SerializeField]
    private Image _imgSfx;

    [SerializeField]
    private Button _btnMusic;

    [SerializeField]
    private Image _imgMusic;

    [SerializeField]
    private SpritePair _spritePairSfx;

    [SerializeField]
    private SpritePair _spritePairMusic;

    [SerializeField]
    private Toggle _tutorialToggle;

    protected override void OnEnable()
    {
        _btnPlay.onClick.AddListener(ButtonPlayClickHandler);
        _btnSfx.onClick.AddListener(ButtonSfxClickHandler);
        _btnMusic.onClick.AddListener(ButtonMusicClickHandler);
        _tutorialToggle.onValueChanged.AddListener(ToggleTutorialValueChanged);
    }

    protected override void OnDisable()
    {
        _btnPlay.onClick.RemoveListener(ButtonPlayClickHandler);
        _btnSfx.onClick.RemoveListener(ButtonSfxClickHandler);
        _btnMusic.onClick.RemoveListener(ButtonMusicClickHandler);
        _tutorialToggle.onValueChanged.RemoveListener(ToggleTutorialValueChanged);
    }

    protected override void OnModelChanged(MenuHudModel model)
    {
        _txtMaxScore.text = $"{model.MaxScore}";
        _imgSfx.sprite = model.IsSfxEnabled ? _spritePairSfx.On : _spritePairSfx.Off;
        _imgMusic.sprite = model.IsMusicEnabled ? _spritePairMusic.On : _spritePairMusic.Off;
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
            TutorialToggleVisible = _gameModel.MaxScore > 0,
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
        _gameStateManager.SwitchToState(new GameplayState());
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
