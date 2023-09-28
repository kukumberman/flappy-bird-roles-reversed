using System.Collections.Generic;
using UnityEngine;
using Text = TMPro.TextMeshProUGUI;
using DG.Tweening;

public sealed class ScoreViewAnimated : MonoBehaviour
{
    [SerializeField]
    private float _duration;

    [SerializeField]
    private float _preDelay;

    [SerializeField]
    private float _fadeDuration;

    [SerializeField]
    private Text _txtScore;

    [SerializeField]
    private Text _txtMaxScore;

    [Header("Score Notification")]
    [SerializeField]
    private GameObject _scoreNotification;

    [SerializeField]
    private TMPro.TextMeshProUGUI _anchoredTextForScoreContainer;

    [SerializeField]
    private int _letterIndex;

    [SerializeField]
    private Vector2 _letterPivot;

    [SerializeField]
    private Vector2 _offsetScoreContainer;

    private List<Tween> _tweens = new();

    private CanvasGroup _scoreNotificationCanvasGroup;

    private void OnEnable()
    {
        _scoreNotificationCanvasGroup = _scoreNotification.GetComponent<CanvasGroup>();
    }

    private void OnDisable()
    {
        KillTweens();
    }

    public void DoAnimation(int score, int previousMaxScore)
    {
        KillTweens();

        var newMaxScore = score > previousMaxScore;
        var maxScore = newMaxScore ? score : previousMaxScore;

        if (_scoreNotificationCanvasGroup != null)
        {
            _scoreNotificationCanvasGroup.alpha = 0;
        }
        else
        {
            _scoreNotification.SetActive(false);
        }

        UpdateScoreText(0);
        UpdateMaxScoreText(previousMaxScore);

        _tweens.Add(DOTween.To(() => 0, UpdateScoreText, score, _duration).SetDelay(_preDelay));

        if (newMaxScore)
        {
            var tween = DOTween
                .To(() => previousMaxScore, UpdateMaxScoreText, maxScore, _duration)
                .SetDelay(_preDelay);

            _tweens.Add(tween);

            // Dima: dumb way but it works
            Invoke(nameof(ShowScoreNotificationContainer), 0.1f);
        }
        else
        {
            UpdateMaxScoreText(maxScore);
        }
    }

    private void KillTweens()
    {
        foreach (var tween in _tweens)
        {
            tween.Kill();
        }

        _tweens.Clear();
    }

    private void UpdateScoreText(int score)
    {
        _txtScore.text = $"{score}";
    }

    private void UpdateMaxScoreText(int maxScore)
    {
        _txtMaxScore.text = $"{maxScore}";
    }

    private void ShowScoreNotificationContainer()
    {
        UpdateScoreContainerPosition();

        if (_scoreNotificationCanvasGroup != null)
        {
            var tween = _scoreNotificationCanvasGroup.DOFade(1, _fadeDuration).SetDelay(_preDelay);
            _tweens.Add(tween);
        }
        else
        {
            _scoreNotification.SetActive(true);
        }
    }

#if UNITY_EDITOR
    [EasyButtons.Button(nameof(UpdateScoreContainerPosition))]
#endif
    private void UpdateScoreContainerPosition()
    {
        _anchoredTextForScoreContainer.ForceMeshUpdate();
        var textInfo = _anchoredTextForScoreContainer.textInfo;
        var letterIndex = _letterIndex < 0 ? textInfo.characterCount + _letterIndex : _letterIndex;
        var characterInfo = textInfo.characterInfo[letterIndex];

        var letterPivot = new Vector2(Mathf.Clamp01(_letterPivot.x), Mathf.Clamp01(_letterPivot.y));

        var letterPosition = Vector3.zero;
        letterPosition.x = Mathf.Lerp(
            characterInfo.topLeft.x,
            characterInfo.topRight.x,
            letterPivot.x
        );
        letterPosition.y = Mathf.Lerp(
            characterInfo.bottomRight.y,
            characterInfo.topRight.y,
            letterPivot.y
        );

        var r = (_scoreNotification.transform as RectTransform);
        var sizeDelta = r.sizeDelta;

        Vector3 basePosition = _anchoredTextForScoreContainer.rectTransform.anchoredPosition;
        var pivotOffset = new Vector2(
            Mathf.Lerp(-sizeDelta.x * 0.5f, sizeDelta.x * 0.5f, letterPivot.x),
            0
        );
        var position =
            basePosition
            + (Vector3)letterPosition
            + (Vector3)_offsetScoreContainer
            + (Vector3)pivotOffset;
        position.x = Mathf.FloorToInt(position.x);
        position.y = Mathf.FloorToInt(position.y);

        r.anchorMin = _anchoredTextForScoreContainer.rectTransform.anchorMin;
        r.anchorMax = _anchoredTextForScoreContainer.rectTransform.anchorMax;
        r.anchoredPosition = position;
    }
}
