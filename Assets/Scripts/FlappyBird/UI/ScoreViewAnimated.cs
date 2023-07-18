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

    [SerializeField]
    private GameObject _newScore;

    private List<Tween> _tweens = new();

    private CanvasGroup _newScoreCanvasGroup;

    private void OnEnable()
    {
        _newScoreCanvasGroup = _newScore.GetComponent<CanvasGroup>();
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

        if (_newScoreCanvasGroup != null)
        {
            _newScoreCanvasGroup.alpha = 0;
        }
        else
        {
            _newScore.SetActive(false);
        }

        UpdateScoreText(0);
        UpdateMaxScoreText(previousMaxScore);

        _tweens.Add(DOTween.To(() => 0, UpdateScoreText, score, _duration).SetDelay(_preDelay));

        if (newMaxScore)
        {
            var tween = DOTween
                .To(() => previousMaxScore, UpdateMaxScoreText, maxScore, _duration)
                .SetDelay(_preDelay)
                .OnComplete(() =>
                {
                    ShowNewScoreContainer();
                });
            _tweens.Add(tween);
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

    private void ShowNewScoreContainer()
    {
        if (_newScoreCanvasGroup != null)
        {
            var tween = _newScoreCanvasGroup.DOFade(1, _fadeDuration);
            _tweens.Add(tween);
        }
        else
        {
            _newScore.SetActive(true);
        }
    }
}
