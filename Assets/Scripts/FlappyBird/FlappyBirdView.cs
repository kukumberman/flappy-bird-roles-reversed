using System;
using UnityEngine;
using DG.Tweening;

public sealed class FlappyBirdView : MonoBehaviour
{
    public event Action<CollisionObstacleView, CollisionType> OnCollision;

    [SerializeField]
    private Transform _rotationContent;

    [SerializeField]
    private Rigidbody2D _rigidbody;

    [SerializeField]
    private Collider2D _collider;

    [SerializeField]
    private Animator _animator;

    [SerializeField]
    private ParticleSystem _jumpParticle;

    [SerializeField]
    private ParticleSystem _stunParticle;

    [SerializeField]
    private ParticleSystem _featherParticle;

    [SerializeField]
    private ExclamationMarkView[] _indicators;

    [SerializeField]
    private GameObject _eyeDefault,
        _eyesDead;

    private Tweener _tween;

    private void Awake()
    {
        HideIndicatorsImmediately();
        ShowEyes(true);
    }

    public void OnPauseChanged(bool isPaused)
    {
        if (isPaused)
        {
            _animator.speed = 0;
            _rigidbody.bodyType = RigidbodyType2D.Static;
        }
        else
        {
            _animator.speed = 1;
            _rigidbody.bodyType = RigidbodyType2D.Dynamic;
        }
    }

    public void SetGravity(float amount)
    {
        _rigidbody.gravityScale = amount;
    }

    public void HandleRotation(float rotationAmount)
    {
        var angle = _rigidbody.velocity.y * rotationAmount;
        angle = Math.Clamp(angle, -90, 90);
        _rotationContent.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    public void RotateSmoothlyToZero(float duration)
    {
        if (_tween != null)
        {
            _tween.Kill();
        }
        _tween = _rotationContent.DORotate(Vector3.zero, duration);
    }

    public void ResetRotation()
    {
        _rotationContent.rotation = Quaternion.AngleAxis(0, Vector3.forward);

        if (_tween != null)
        {
            _tween.Kill();
        }
    }

    public void SetColliderActive(bool active)
    {
        _collider.enabled = active;
    }

    public void DoKnockback(Vector2 force)
    {
        _rigidbody.velocity = force;
    }

#if UNITY_EDITOR
    [EasyButtons.Button]
#endif
    public void ShowIndicator(int index)
    {
        for (int i = 0; i < _indicators.Length; i++)
        {
            var active = i == index;
            _indicators[i].SetActive(active);
        }
    }

#if UNITY_EDITOR
    [EasyButtons.Button]
#endif
    public void HideIndicators()
    {
        ShowIndicator(-1);
    }

    public void HideIndicatorsImmediately()
    {
        for (int i = 0; i < _indicators.Length; i++)
        {
            _indicators[i].SetActiveImmediately(false);
        }
    }

    public void Jump(float height)
    {
        if (_jumpParticle != null)
        {
            _jumpParticle.Clear();
            _jumpParticle.Play();
        }
        if (_animator != null)
        {
            _animator.SetTrigger("doHop");
        }
        _rigidbody.velocity = Vector2.up * height;
    }

    //driko: I added the animation trigger for hitting the pipe because I noticed it should be triggered when you collide with the pipe.
    //If I hardcoded it, could you please relocate it?
    public void ShowEyes(bool active)
    {
        if (_animator != null)
        {
            if (!active)
            {
                _animator.SetTrigger("hitPipe");
            }
            else
            {
                _animator.SetTrigger("idle");
            }
        }
        if (_stunParticle != null)
        {
            if (!active)
            {
                _stunParticle.Play();
            }
            else
            {
                _stunParticle.Clear();
                _stunParticle.Stop();
            }
        }
        _eyeDefault.SetActive(active);
        _eyesDead.SetActive(!active);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleCollision(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        HandleCollision(collision.gameObject);
    }

    private void HandleCollision(GameObject other)
    {
        if (!other.TryGetComponent<CollisionObstacleView>(out var obstacle))
        {
            return;
        }

        OnCollision.SafeInvoke(obstacle, obstacle.CollisionType);

        if (obstacle.CollisionType == CollisionType.Checkpoint)
        {
            other.SetActive(false);
        }
        else if (
            obstacle.CollisionType == CollisionType.Pipe
            || obstacle.CollisionType == CollisionType.Ground
        )
        {
            _featherParticle.Clear();
            _featherParticle.Play();
        }
    }
}
