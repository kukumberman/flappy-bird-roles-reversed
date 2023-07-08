using UnityEngine;

public sealed class PipeView : MonoBehaviour
{
    public void SetHeight(float y)
    {
        var pos = transform.position;
        pos.y = y;
        transform.position = pos;
    }
}
