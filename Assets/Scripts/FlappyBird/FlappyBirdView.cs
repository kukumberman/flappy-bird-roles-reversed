using System;
using UnityEngine;

public sealed class FlappyBirdView : MonoBehaviour
{
    public event Action<FlappyBirdView, CollisionType> OnCollision;

    [SerializeField]
    private Rigidbody2D _rigidbody;

    public void SetGravity(float amount)
    {
        _rigidbody.gravityScale = amount;
    }

    public void HandleRotation(float rotationAmount)
    {
        var angle = _rigidbody.velocity.y * rotationAmount;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    public void Jump(float height)
    {
        _rigidbody.velocity = Vector2.zero;
        _rigidbody.velocity = Vector2.up * height;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.TryGetComponent<CollisionObstacle>(out var obstacle))
        {
            return;
        }

        OnCollision.SafeInvoke(this, obstacle.CollisionType);
    }
}
