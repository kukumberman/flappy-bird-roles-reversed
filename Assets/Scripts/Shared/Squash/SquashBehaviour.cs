using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public sealed class SquashBehaviour : MonoBehaviour
{
    [SerializeField]
    private Transform _target;

    [SerializeField]
    private bool _ignoreChildren;

    [SerializeField]
    private SquashPropertiesScriptableObject _config;

    [Header("Debug")]
    [SerializeField]
    private bool _isDebug;

    [Range(0, 1)]
    [SerializeField]
    private float _debugTime01;

    private Vector3 _scale;

    private List<Transform> _childs;

    private Tween _tween;

    private void Awake()
    {
        if (_target == null)
        {
            _target = transform;
        }

        _childs = GetChildrenDeeply(_target, -1);
    }

    private void OnDisable()
    {
        KillTween();
    }

    private void Update()
    {
        if (_isDebug)
        {
            HandleAnimation(_debugTime01);
        }
    }

    public void PlayAnimation()
    {
        KillTween();

        _tween = DOTween.To(
            () => 0,
            (value01) =>
            {
                HandleAnimation(value01);
            },
            1f,
            _config.Props.TweenDuration
        );
    }

    private void KillTween()
    {
        if (_tween != null)
        {
            _tween.Kill();
            _tween = null;
        }
    }

    private void HandleAnimation(float time01)
    {
        var falloff = CalculateFalloff(time01, 0.1f);

        var time = time01 * 2 * Mathf.PI;

        var sin = Mathf.Sin(time);
        var cos = Mathf.Sin(time + Mathf.PI * 0.5f * 1);

        _scale.x = 1 + sin * _config.Props.Magnitude * falloff;
        _scale.y = 1 + cos * _config.Props.Magnitude * falloff;
        _scale.z = 1;

        _target.localScale = _scale;

        if (_ignoreChildren)
        {
            var inverseScale = new Vector3(1 / _scale.x, 1 / _scale.y, 1);

            for (int i = 0; i < _childs.Count; i++)
            {
                _childs[i].localScale = inverseScale;
            }
        }
    }

    private static float CalculateFalloff(float time01, float normalizedFalloffDuration)
    {
        if (time01 <= normalizedFalloffDuration)
        {
            return Mathf.SmoothStep(0f, 1f, time01 / normalizedFalloffDuration);
        }

        var rightBound = 1.0f - normalizedFalloffDuration;
        if (time01 >= rightBound)
        {
            var t = Mathf.InverseLerp(rightBound, 1, time01);
            return Mathf.SmoothStep(1f, 0f, t);
        }

        return 1f;
    }

    private static List<Transform> GetChildrenDeeply(Transform parent, int depth)
    {
        List<Transform> result = new List<Transform>();

        Queue<Transform> queue = new Queue<Transform>();
        queue.Enqueue(parent);

        int currentDepth = 0;

        while (queue.Count > 0)
        {
            if (depth != -1 && currentDepth > depth)
            {
                break;
            }

            int levelSize = queue.Count;

            for (int i = 0; i < levelSize; i++)
            {
                Transform current = queue.Dequeue();
                result.Add(current);

                for (int j = 0; j < current.childCount; j++)
                {
                    queue.Enqueue(current.GetChild(j));
                }
            }

            currentDepth++;
        }

        result.RemoveAt(0);

        return result;
    }
}
