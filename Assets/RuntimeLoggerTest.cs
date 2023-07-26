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

    private List<Log> _logs = new();

    private Vector2 _scrollPosition;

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
        GUILayout.BeginArea(new Rect(0, 0, Screen.width, 1000), GUI.skin.box);

        var labelStyle = GUI.skin.label;
        labelStyle.fontSize = 40;

        GUILayout.BeginVertical();
        _scrollPosition = GUILayout.BeginScrollView(_scrollPosition);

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
}
