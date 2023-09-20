using UnityEngine;

public sealed class TMPro_Text_Autosize : MonoBehaviour
{
#if UNITY_EDITOR
    [EasyButtons.Button(nameof(Resize))]
#endif
    private void Resize()
    {
        var text = GetComponent<TMPro.TMP_Text>();
        text.ExpandHeight();
        text.ExpandWidth();
    }

#if UNITY_EDITOR
    [EasyButtons.Button(nameof(RecalculateHeight))]
#endif
    private void RecalculateHeight()
    {
        var text = GetComponent<TMPro.TMP_Text>();
        text.ExpandHeight();
    }
}
