using UnityEngine;
using DG.Tweening;

public sealed class CakeView : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem _particleSystem;

    [SerializeField]
    private GameObject _content;

    [SerializeField]
    private float _duration;

    [SerializeField]
    private float _maxSize;

    [SerializeField]
    private Ease _ease;

    private Tween _tween;

    private void OnDisable()
    {
        KillTween();
    }

    public void Show()
    {
        KillTween();
        _content.SetActive(true);
        _content.transform.localScale = Vector3.one;
        _content.transform.DOScale(Vector3.one * _maxSize, _duration).SetEase(_ease);
    }

    public void Hide()
    {
        KillTween();
        _content.SetActive(false);
    }

    public void PlayParticle()
    {
        _particleSystem.Clear();
        _particleSystem.Play();
    }

    private void KillTween()
    {
        if (_tween != null)
        {
            _tween.Kill();
        }
    }
}
