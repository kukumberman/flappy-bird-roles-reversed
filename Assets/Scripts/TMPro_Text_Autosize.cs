using UnityEngine;

public sealed class TMPro_Text_Autosize : MonoBehaviour
{
#if UNITY_EDITOR
    [EasyButtons.Button(nameof(ExpandHeight))]
#endif
    private void ExpandHeight()
    {
        var text = GetComponent<TMPro.TMP_Text>();
        text.ExpandHeight();
    }
}
