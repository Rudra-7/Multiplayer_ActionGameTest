
using UnityEngine;
using System.Runtime.CompilerServices;

public class Logger : MonoBehaviour
{
    [SerializeField] private bool _showLogs = true;


    public void Log(string message,
        [CallerMemberName] string memberName = "",
        [CallerFilePath] string sourceFilePath = "",
        [CallerLineNumber] int sourceLineNumber = 0)
    {
        if (!_showLogs) return;
        Debug.Log($"[{System.IO.Path.GetFileName(sourceFilePath)}:{sourceLineNumber} - {memberName}] {message}");
    }

    public void LogWarning(string message,
        [CallerMemberName] string memberName = "",
        [CallerFilePath] string sourceFilePath = "",
        [CallerLineNumber] int sourceLineNumber = 0)
    {
        if (!_showLogs) return;
        Debug.Log($"[{System.IO.Path.GetFileName(sourceFilePath)}:{sourceLineNumber} - {memberName}] {message}");
    }

    public void LogError(string message,
        [CallerMemberName] string memberName = "",
        [CallerFilePath] string sourceFilePath = "",
        [CallerLineNumber] int sourceLineNumber = 0)
    {
        if (!_showLogs) return;
        Debug.Log($"[{System.IO.Path.GetFileName(sourceFilePath)}:{sourceLineNumber} - {memberName}] {message}");
    }

}
