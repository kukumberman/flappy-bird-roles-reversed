using System;
using UnityEngine;

public sealed class FlappyBirdView : MonoBehaviour
{
    public event Action<CollisionType> OnCollision;

    [SerializeField]
    private Rigidbody2D _rigidbody;

    public void SetGravity(float amount)
    {
        _rigidbody.gravityScale = amount;
    }

    public void HandleRotation(float rotationAmount)
    {
        var angle = _rigidbody.velocity.y * rotationAmount;
        angle = Math.Clamp(angle, -90, 90);
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    public void Jump(float height)
    {
        _rigidbody.velocity = Vector2.up * height;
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
