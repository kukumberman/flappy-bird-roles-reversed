using UnityEngine;

public sealed class PipeView : MonoBehaviour
{
    [SerializeField]
    private PipeBodyView _pipeTop;

    [SerializeField]
    private PipeBodyView _pipeBottom;

    [SerializeField]
    private Animator _animator;

    [SerializeField]
    private BoxCollider2D _boxTriggerCollider;

    [SerializeField]
    private ParticleSystem _particleSystem;

    [Space]
    [SerializeField]
    private Material _solidMaterial;

    [SerializeField]
    private Material _ghostMaterial;

    [SerializeField]
    private int _rotationAngleStep;

    public bool IsSolid { get; private set; }

    public void SetVerticalGap(float size)
    {
        var halfSize = size * 0.5f;
        _pipeTop.transform.localPosition = Vector3.up * halfSize;
        _pipeBottom.transform.localPosition = Vector3.down * halfSize;

        var colliderSize = _boxTriggerCollider.size;
        colliderSize.y = size;
        _boxTriggerCollider.size = colliderSize;
    }

    public void RandomizeAngle()
    {
        var count = 360 / _rotationAngleStep;
        var randomizedStep = Random.Range(0, count);
        var angle = randomizedStep * _rotationAngleStep;

        _pipeTop.Rotate(angle);
        _pipeTop.Rotate(angle);
    }

    public void SetHeight(float y)
    {
        var pos = transform.position;
        pos.y = y;
        transform.position = pos;
    }

    public float GetTotalHeight()
    {
        return _pipeTop.GetBoundPoint().y - _pipeBottom.GetBoundPoint().y;
    }

    public void DisplayAsSolid()
    {
        if (_particleSystem != null)
        {
            _particleSystem.Play();
        }

        SetPipeMaterial(_solidMaterial);

        IsSolid = true;
    }

    public void DisplayAsGhost()
    {
        SetPipeMaterial(_ghostMaterial);

        IsSolid = false;
    }

    private void SetPipeMaterial(Material material)
    {
        _pipeTop.SetMaterial(material);
        _pipeBottom.SetMaterial(material);
    }

    public void PlayHitAnimation(float birdY)
    {
        var dstTop = Mathf.Abs(birdY - _pipeTop.transform.position.y);
        var dstBottom = Mathf.Abs(birdY - _pipeBottom.transform.position.y);

        if (dstTop < dstBottom)
        {
            _animator.SetTrigger("hitTop");
        }
        else
        {
            _animator.SetTrigger("hitBottom");
        }
    }
}
