using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class RuntimeLoggerTest : MonoBehaviour
{
    private class Log
    {
        public string Condition;
        public string StackTrace;
        public LogType Type;
    }

    [SerializeField]
    private bool _visible;

    private int _verticalThumbWidth = 50;

    private List<Log> _logs = new();

    private Vector2 _scrollPosition;
    private GUIStyle _verticalScrollbarStyle;

    public bool Visible
    {
        get => _visible;
        set => _visible = value;
    }

    private void OnEnable()
    {
        Application.logMessageReceived += Application_logMessageReceived;
    }

    private void OnDisable()
    {
        Application.logMessageReceived -= Application_logMessageReceived;
    }

    private void OnGUI()
    {
        if (!_visible)
        {
            return;
        }

        _verticalScrollbarStyle = GUI.skin.verticalScrollbar;
        _verticalScrollbarStyle.fixedWidth = _verticalThumbWidth;

        GUI.skin.verticalScrollbarThumb.fixedWidth = _verticalThumbWidth;

        GUILayout.BeginArea(new Rect(0, 0, Screen.width, 1000), GUI.skin.box);

        var labelStyle = GUI.skin.label;
        labelStyle.fontSize = 40;

        GUILayout.BeginVertical();
        _scrollPosition = GUILayout.BeginScrollView(
            _scrollPosition,
            false,
            true,
            GUI.skin.horizontalScrollbar,
            _verticalScrollbarStyle
        );

        for (int i = 0; i < _logs.Count; i++)
        {
            GUILayout.Label($"{_logs[i].Type}: {_logs[i].Condition}", labelStyle);
        }

        GUILayout.EndScrollView();
        GUILayout.EndVertical();

        GUILayout.EndArea();
    }

    private void Application_logMessageReceived(string condition, string stackTrace, LogType type)
    {
        _logs.Add(
            new Log
            {
                Condition = condition,
                StackTrace = stackTrace,
                Type = type
            }
        );
    }

#if !UNITY_EDITOR
    private static DateTime Started;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    private static void BeforeSplashScreen()
    {
        Started = DateTime.Now;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void BeforeSceneLoad()
    {
        var ts = DateTime.Now - Started;
        var ms = ts.TotalMilliseconds;
        // this log is executed before this script runs, so thats why it is not present is list
        Debug.Log($"BeforeSceneLoad: {ms} ms");
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AfterSceneLoad()
    {
        var ts = DateTime.Now - Started;
        var ms = ts.TotalMilliseconds;
        Debug.Log($"AfterSceneLoad: {ms} ms");
    }
#endif
}
