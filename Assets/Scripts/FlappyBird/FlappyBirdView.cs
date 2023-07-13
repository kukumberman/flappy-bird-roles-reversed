using System;
using UnityEngine;

public sealed class FlappyBirdView : MonoBehaviour
{
    public event Action<CollisionType> OnCollision;

    [SerializeField]
    private Transform _rotationContent;

    [SerializeField]
    private Rigidbody2D _rigidbody;

    [SerializeField]
    private Animator _animator;

    [SerializeField]
    private ParticleSystem _jumpParticle;

    [SerializeField]
    private ParticleSystem _stunParticle;

    [SerializeField]
    private GameObject[] _indicators;

    [SerializeField]
    private GameObject _eyeDefault,
        _eyesDead;

    private void Awake()
    {
        HideIndicators();
        ShowEyes(true);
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

    public void ResetRotation()
    {
        _rotationContent.rotation = Quaternion.AngleAxis(0, Vector3.forward);
    }

    public void ShowIndicator(int index)
    {
        for (int i = 0; i < _indicators.Length; i++)
        {
            var active = i == index;
            _indicators[i].SetActive(active);
        }
    }

    public void HideIndicators()
    {
        ShowIndicator(-1);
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

        OnCollision.SafeInvoke(obstacle.CollisionType);

        if (obstacle.CollisionType == CollisionType.Checkpoint)
        {
            other.SetActive(false);
        }
    }
}
