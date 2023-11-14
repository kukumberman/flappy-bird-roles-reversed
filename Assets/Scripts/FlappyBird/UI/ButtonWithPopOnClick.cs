using Injection;
using UnityEngine;
using UnityEngine.UI;

public sealed class ButtonWithPopOnClick : MonoBehaviour
{
    [SerializeField]
    private Button _button;

    private void Awake()
    {
        if (_button == null)
        {
            _button = GetComponent<Button>();
        }
    }

    private void OnEnable()
    {
        if (_button != null)
        {
            _button.onClick.AddListener(ClickHandler);
        }
    }

    private void OnDisable()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(ClickHandler);
        }
    }

    public void ClickHandler()
    {
        var audio = Context.Current.Get<LevelView>().AudioPopOnClick;
        audio.PlayRandomSound();
    }
}
