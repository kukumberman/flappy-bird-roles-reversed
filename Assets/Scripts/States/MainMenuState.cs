using System;
using System.Collections;
using Game.Core;
using Game.Managers;
using Game.States;
using Injection;
using UnityEngine;

namespace Project.States
{
    public sealed class MainMenuState : GameState
    {
        private readonly Type[] HudTypesArray = new Type[]
        {
            typeof(SettingsHudMediator),
            typeof(SupportUsHudMediator),
            typeof(DailyBonusHudMediator),
            // Dima: temporary broken
            // typeof(CreditsHudMediator),
            typeof(PremiumStoreHudMediator),
            typeof(SkinShopConfirmPopupHudMediator),
            typeof(SkinShopHudMediator),
        };

        [Inject]
        private HudManager _hudManager;

        [Inject]
        private Timer _timer;

        [Inject]
        private FlappyBirdController _birdController;

        [Inject]
        private ParallaxManager _parallaxManager;

        [Inject]
        private DailyBonusManager _dailyBonusManager;

        [Inject]
        private ProjectGameModel _gameModel;

        [Inject]
        private EmptyMonoBehaviourScript _monoBehaviour;

        [Inject]
        private IAdvertisementManager _advertisementManager;

        [Inject]
        private AdblockManager _adblockManager;

        [Inject]
        private InputManager _inputManager;

        private Coroutine _coroutine;

        private Coroutine _coroutinePreloadVideo;

        public override void Initialize()
        {
            _hudManager.ShowAdditional<MenuHudMediator>();

            _timer.TICK += Timer_TICK;

            if (ShouldShowDailyBonus())
            {
                _coroutine = _monoBehaviour.StartCoroutine(CoroutineShowDailyBonus());
            }

            _coroutinePreloadVideo = _monoBehaviour.StartCoroutine(
                CoroutinePreloadAdvertisementVideo()
            );
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<MenuHudMediator>();

            _timer.TICK -= Timer_TICK;

            if (_coroutine != null)
            {
                _monoBehaviour.StopCoroutine(_coroutine);
                _coroutine = null;
            }

            if (_coroutinePreloadVideo != null)
            {
                _monoBehaviour.StopCoroutine(_coroutinePreloadVideo);
                _coroutinePreloadVideo = null;
            }
        }

        private void Timer_TICK()
        {
            _birdController.HandleAutoJump();

            _parallaxManager.DoUpdate();

            _dailyBonusManager.ProcessTick();

            if (_inputManager.BackButtonPressedThisFrame())
            {
                PopHudIfNeeded();
            }
        }

        private bool ShouldShowDailyBonus()
        {
            if (!_gameModel.TutorialCompleted)
            {
                return false;
            }

            _dailyBonusManager.ProcessTick();

            return !_dailyBonusManager.IsTodayRewardClaimed();
        }

        private IEnumerator CoroutineShowDailyBonus()
        {
            yield return new WaitForSeconds(1);

            if (_hudManager.IsShowed<DailyBonusHudMediator>())
            {
                yield break;
            }

            var hud = _hudManager.ShowAdditional<DailyBonusHudMediator>();
            hud.OnClose += () =>
            {
                _hudManager.HideAdditional<DailyBonusHudMediator>();
            };
        }

        private IEnumerator CoroutinePreloadAdvertisementVideo()
        {
            while (true)
            {
                yield return new WaitForSeconds(1);

                if (!_adblockManager.HasAdblocker)
                {
                    _advertisementManager.LoadRewardedAd();
                }
            }
        }

        private void PopHudIfNeeded()
        {
            for (int i = 0; i < HudTypesArray.Length; i++)
            {
                var type = HudTypesArray[i];

                if (_hudManager.IsShowed(type))
                {
                    _hudManager.HideAdditional(type);
                    break;
                }
            }
        }
    }
}
