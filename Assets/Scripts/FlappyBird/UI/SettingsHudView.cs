using System;
using System.Collections.Generic;
using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using Project;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class SettingsHudModel : Observable
{
    public sealed class Localization
    {
        public string Title;
        public string Sensitivity;
        public string Sfx;
        public string Music;
        public string Languages;
    }

    public float Sensitivity01;
    public float SfxVolume01;
    public float MusicVolume01;
    public bool IsSfxEnabled;
    public bool IsMusicEnabled;
    public LanguageCollectionModel LanguageCollectionModel;
    public Localization I18N;
}

public sealed class SettingsHudView : BaseHudWithModel<SettingsHudModel>
{
    public event Action OnCloseButtonClicked;
    public event Action<float> OnSensitivitySliderChanged;
    public event Action<float> OnSfxVolumeSliderChanged;
    public event Action<float> OnMusicVolumeSliderChanged;
    public event Action OnSfxButtonClicked;
    public event Action OnMusicButtonClicked;
    public event Action<string> OnLanguageButtonClicked;

    [SerializeField]
    private Button _btnClose;

    [SerializeField]
    private Slider _sliderSensitivity;

    [SerializeField]
    private Slider _sliderSfxVolume;

    [SerializeField]
    private Slider _sliderMusicVolume;

    [SerializeField]
    private SoundButtonsView _soundsButtons;

    [SerializeField]
    private LanguageCollectionView _languageCollection;

    [SerializeField]
    private PopupHudViewAnimated _popupAnimated;

    [Header("Localization")]
    [SerializeField]
    private Text _txtTitle;

    [SerializeField]
    private Text _txtSensitivity;

    [SerializeField]
    private Text _txtSfx;

    [SerializeField]
    private Text _txtMusic;

    [SerializeField]
    private Text _txtLanguages;

    protected override void OnEnable()
    {
        _btnClose.onClick.AddListener(ButtonCloseClickHandler);
        _sliderSensitivity.onValueChanged.AddListener(SliderSensitivityOnChanged);
        _sliderSfxVolume.onValueChanged.AddListener(SliderSfxVolumeOnChanged);
        _sliderMusicVolume.onValueChanged.AddListener(SliderMusicVolumeOnChanged);

        _soundsButtons.OnSfxButtonClicked += SoundsButtons_OnSfxButtonClicked;
        _soundsButtons.OnMusicButtonClicked += SoundsButtons_OnMusicButtonClicked;

        _languageCollection.OnItemClicked += LanguageCollection_OnItemClicked;

        if (_popupAnimated != null)
        {
            _popupAnimated.DoAnimation();
        }
    }

    protected override void OnDisable()
    {
        _btnClose.onClick.RemoveListener(ButtonCloseClickHandler);
        _sliderSensitivity.onValueChanged.RemoveListener(SliderSensitivityOnChanged);
        _sliderSfxVolume.onValueChanged.RemoveListener(SliderSfxVolumeOnChanged);
        _sliderMusicVolume.onValueChanged.RemoveListener(SliderMusicVolumeOnChanged);

        _soundsButtons.OnSfxButtonClicked -= SoundsButtons_OnSfxButtonClicked;
        _soundsButtons.OnMusicButtonClicked -= SoundsButtons_OnMusicButtonClicked;

        _languageCollection.OnItemClicked -= LanguageCollection_OnItemClicked;
    }

    protected override void OnApplyModel(SettingsHudModel model)
    {
        _sliderSensitivity.minValue = 0;
        _sliderSensitivity.maxValue = 1;
        _sliderSensitivity.SetValueWithoutNotify(model.Sensitivity01);

        _sliderSfxVolume.minValue = 0;
        _sliderSfxVolume.maxValue = 1;
        _sliderSfxVolume.SetValueWithoutNotify(model.SfxVolume01);

        _sliderMusicVolume.minValue = 0;
        _sliderMusicVolume.maxValue = 1;
        _sliderMusicVolume.SetValueWithoutNotify(model.MusicVolume01);

        _languageCollection.Model = model.LanguageCollectionModel;
    }

    protected override void OnModelChanged(SettingsHudModel model)
    {
        _sliderSensitivity.SetValueWithoutNotify(model.Sensitivity01);
        _sliderSfxVolume.SetValueWithoutNotify(model.SfxVolume01);
        _sliderMusicVolume.SetValueWithoutNotify(model.MusicVolume01);
        _soundsButtons.UpdateVisual(model.IsSfxEnabled, model.IsMusicEnabled);

        UpdateLocalizedText();
    }

    private void ButtonCloseClickHandler()
    {
        if (_popupAnimated != null)
        {
            _popupAnimated.DoHideAnimation(OnCloseButtonClicked);
        }
        else
        {
            OnCloseButtonClicked.SafeInvoke();
        }
    }

    private void SliderSensitivityOnChanged(float value)
    {
        OnSensitivitySliderChanged.SafeInvoke(value);
    }

    private void SliderSfxVolumeOnChanged(float value)
    {
        OnSfxVolumeSliderChanged.SafeInvoke(value);
    }

    private void SliderMusicVolumeOnChanged(float value)
    {
        OnMusicVolumeSliderChanged.SafeInvoke(value);
    }

    private void SoundsButtons_OnSfxButtonClicked()
    {
        OnSfxButtonClicked.SafeInvoke();
    }

    private void SoundsButtons_OnMusicButtonClicked()
    {
        OnMusicButtonClicked.SafeInvoke();
    }

    private void LanguageCollection_OnItemClicked(string language)
    {
        OnLanguageButtonClicked.SafeInvoke(language);
    }

    private void UpdateLocalizedText()
    {
        _txtTitle.text = Model.I18N.Title;
        _txtSensitivity.text = Model.I18N.Sensitivity;
        _txtSfx.text = Model.I18N.Sfx;
        _txtMusic.text = Model.I18N.Music;
        _txtLanguages.text = Model.I18N.Languages;
    }
}

public sealed class SettingsHudMediator : Mediator<SettingsHudView>
{
    private const float kAudioMinThreshold = 0.05f;

    public event Action OnClose;

    [Inject]
    private ProjectGameModel _gameModel;

    [Inject]
    private SettingsManager _settingsManager;

    [Inject]
    private SpriteStorage _spriteStorage;

    [Inject]
    private LocalizationManager _localizationManager;

    private SettingsHudModel _viewModel;

    protected override void Show()
    {
        _view.OnCloseButtonClicked += View_OnCloseButtonClicked;
        _view.OnSensitivitySliderChanged += View_OnSensitivitySliderChanged;
        _view.OnSfxVolumeSliderChanged += View_OnSfxVolumeSliderChanged;
        _view.OnMusicVolumeSliderChanged += View_OnMusicVolumeSliderChanged;
        _view.OnSfxButtonClicked += View_OnSfxButtonClicked;
        _view.OnMusicButtonClicked += View_OnMusicButtonClicked;
        _view.OnLanguageButtonClicked += View_OnLanguageButtonClicked;

        _localizationManager.OnLanguageChanged += LocalizationManager_OnLanguageChanged;

        _viewModel = new SettingsHudModel()
        {
            Sensitivity01 = Mathf.Clamp01(_gameModel.Sensitivity01),
            SfxVolume01 = _settingsManager.IsSfxEnabled ? _settingsManager.SfxVolume01 : 0,
            MusicVolume01 = _settingsManager.IsMusicEnabled ? _settingsManager.MusicVolume01 : 0,
            IsSfxEnabled = _settingsManager.IsSfxEnabled,
            IsMusicEnabled = _settingsManager.IsMusicEnabled,
            LanguageCollectionModel = new LanguageCollectionModel()
            {
                ItemModels = new List<LanguageCollectionItemModel>(),
            },
            I18N = new SettingsHudModel.Localization(),
        };

        PopulateLanguageCollectionModel();

        PopulateLocalizedText();

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnCloseButtonClicked -= View_OnCloseButtonClicked;
        _view.OnSensitivitySliderChanged -= View_OnSensitivitySliderChanged;
        _view.OnSfxVolumeSliderChanged -= View_OnSfxVolumeSliderChanged;
        _view.OnMusicVolumeSliderChanged -= View_OnMusicVolumeSliderChanged;
        _view.OnSfxButtonClicked -= View_OnSfxButtonClicked;
        _view.OnMusicButtonClicked -= View_OnMusicButtonClicked;
        _view.OnLanguageButtonClicked -= View_OnLanguageButtonClicked;

        _localizationManager.OnLanguageChanged -= LocalizationManager_OnLanguageChanged;
    }

    private void PopulateLanguageCollectionModel()
    {
        var supportedLanguages = _localizationManager.SupportedLanguages;

        for (int i = 0; i < supportedLanguages.Count; i++)
        {
            var model = new LanguageCollectionItemModel()
            {
                IsSelected = _localizationManager.CurrentLanguage == supportedLanguages[i],
                Language = supportedLanguages[i],
                FlagSprite = _spriteStorage.Get($"flag_{supportedLanguages[i]}"),
            };

            _viewModel.LanguageCollectionModel.ItemModels.Add(model);
        }
    }

    private void LocalizationManager_OnLanguageChanged()
    {
        PopulateLocalizedText();
    }

    private void PopulateLocalizedText()
    {
        _viewModel.I18N.Title = _localizationManager.GetValue("settings_title");
        _viewModel.I18N.Sensitivity = _localizationManager.GetValue("settings_sensitivity");
        _viewModel.I18N.Sfx = _localizationManager.GetValue("settings_sfx");
        _viewModel.I18N.Music = _localizationManager.GetValue("settings_music");
        _viewModel.I18N.Languages = _localizationManager.GetValue("settings_languages");

        _viewModel.SetChanged();
    }

    private void View_OnCloseButtonClicked()
    {
        OnClose.SafeInvoke();
    }

    private void View_OnSensitivitySliderChanged(float value)
    {
        _gameModel.Sensitivity01 = Mathf.Clamp01(value);
        _gameModel.Save();

        _viewModel.Sensitivity01 = _gameModel.Sensitivity01;
        _viewModel.SetChanged();
    }

    private void View_OnSfxVolumeSliderChanged(float value)
    {
        _settingsManager.SfxVolume01 = value;
        _settingsManager.IsSfxEnabled = _settingsManager.SfxVolume01 > kAudioMinThreshold;
        _settingsManager.Save();

        _viewModel.IsSfxEnabled = _settingsManager.IsSfxEnabled;
        _viewModel.SfxVolume01 = _settingsManager.SfxVolume01;
        _viewModel.SetChanged();
    }

    private void View_OnMusicVolumeSliderChanged(float value)
    {
        _settingsManager.MusicVolume01 = value;
        _settingsManager.IsMusicEnabled = _settingsManager.MusicVolume01 > kAudioMinThreshold;
        _settingsManager.Save();

        _viewModel.IsMusicEnabled = _settingsManager.IsMusicEnabled;
        _viewModel.MusicVolume01 = _settingsManager.MusicVolume01;
        _viewModel.SetChanged();
    }

    private void View_OnSfxButtonClicked()
    {
        _settingsManager.IsSfxEnabled = !_settingsManager.IsSfxEnabled;
        _settingsManager.Save();

        _viewModel.IsSfxEnabled = _settingsManager.IsSfxEnabled;
        _viewModel.SfxVolume01 = _viewModel.IsSfxEnabled ? _settingsManager.SfxVolume01 : 0;
        _viewModel.SetChanged();
    }

    private void View_OnMusicButtonClicked()
    {
        _settingsManager.IsMusicEnabled = !_settingsManager.IsMusicEnabled;
        _settingsManager.Save();

        _viewModel.IsMusicEnabled = _settingsManager.IsMusicEnabled;
        _viewModel.MusicVolume01 = _viewModel.IsMusicEnabled ? _settingsManager.MusicVolume01 : 0;
        _viewModel.SetChanged();
    }

    private void View_OnLanguageButtonClicked(string language)
    {
        if (!_localizationManager.TrySetLanguage(language))
        {
            return;
        }

        for (int i = 0; i < _viewModel.LanguageCollectionModel.ItemModels.Count; i++)
        {
            var itemModel = _viewModel.LanguageCollectionModel.ItemModels[i];
            itemModel.IsSelected = itemModel.Language == _localizationManager.CurrentLanguage;
            itemModel.SetChanged();
        }
    }
}
