using UnityEngine;

public class CornerView : MonoBehaviour
{
    [SerializeField]
    private int _padding;

    [SerializeField]
    private int _boxSize;

    [SerializeField]
    private int _thickness;

    [SerializeField]
    private CornerItemView[] _corners;

    private void Start()
    {
        SetSize();
    }

#if UNITY_EDITOR
    [EasyButtons.Button]
#endif
    private void SetSize()
    {
        for (int i = 0; i < _corners.Length; i++)
        {
            _corners[i].SetSize(_padding, _boxSize, _thickness);
        }
    }
}
