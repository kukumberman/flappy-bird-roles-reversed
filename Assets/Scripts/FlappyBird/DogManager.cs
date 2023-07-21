using UnityEngine;

public sealed class DogManager : MonoBehaviour
{
    [SerializeField]
    private Transform _container;

    [SerializeField]
    private Vector3 _offset;

    [SerializeField]
    private DogSoundTest _dog;

    public void Hide()
    {
        _container.gameObject.SetActive(false);
    }

    public void ShowAt(Vector3 pos)
    {
        _container.gameObject.SetActive(true);
        _container.position = pos + _offset;
        _dog.Play();
    }
}
