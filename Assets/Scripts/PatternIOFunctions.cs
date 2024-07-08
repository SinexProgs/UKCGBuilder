using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Text;
using System.Diagnostics;
using System.Runtime.InteropServices;
using UnityEngine.Events;
using UnityEngine.Networking;
using Debug = UnityEngine.Debug;

#if !UNITY_WEBGL || UNITY_EDITOR
public static class PatternIOFunctions
{
    public static void LoadPattern(CellData[,] buffer, string path)
    {
        Stopwatch sw = new Stopwatch();
        sw.Start();
        if (buffer.GetLength(0) != 16 || buffer.GetLength(1) != 16) { PatternIOHelpers.DisplayErrorMessage("Buffer has invalid size!"); sw.Stop(); return; }
        StreamReader reader = new StreamReader(path);
        string[] lines = new string[33];
        for (int i = 0; i < lines.Length; i++)
        {
            if (reader.EndOfStream) { PatternIOHelpers.DisplayErrorMessage("Invalid pattern file structure! (Not enough lines!)"); sw.Stop(); return; }
            lines[i] = reader.ReadLine();
        }
        if (!reader.EndOfStream) PatternIOHelpers.DisplayWarningMessage("Selected pattern file has more than 33 lines! It may be a sign of an invalid file structure!");
        reader.Close();
        if (!string.IsNullOrEmpty(lines[16])) PatternIOHelpers.DisplayWarningMessage("Line 17 of selected pattern file is not empty! It may be a sign of an invalid file structure!");
        //Heights
        for (int y = 0; y < 16; y++)
        {
            int realX = 0;
            string curLine = lines[y];
            for (int x = 0; x < curLine.Length; x++)
            {
                string curNum = "";
                if (curLine[x] == '(')
                {
                    while (curLine[x] != ')')
                    {
                        curNum += curLine[x];
                        x++;
                    }
                    curNum += curLine[x];
                }
                else
                {
                    curNum = curLine[x].ToString();
                }
                buffer[realX, y].SetHeightFromSave(curNum);
                realX++;
            }
        }
        //Prefabs
        for (int y = 0; y < 16; y++)
        {
            string curLine = lines[y+17];
            for (int x = 0; x < curLine.Length; x++)
            {
                buffer[x, y].SetPrefabFromSave(curLine[x]);
            }
        }

        sw.Stop();
        PatternIOHelpers.DisplayLoadedMessage(ref path);
        Debug.Log($"Succesfully loaded pattern from {path}. Elapsed time: {sw.ElapsedMilliseconds.ToString()} ms.");
    }

    public static void SavePattern(CellData[,] data, string path)
    {
        Stopwatch sw = new Stopwatch();
        sw.Start();
        if (data.GetLength(0) != 16 || data.GetLength(1) != 16) { PatternIOHelpers.DisplayErrorMessage("Data has invalid size!"); sw.Stop(); return; }
        // Heights
        StringBuilder heights = new StringBuilder();
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                heights.Append(data[x, y].GetHeightForSave());
            }
            heights.AppendLine();
        }
        // Prefabs
        StringBuilder prefabs = new StringBuilder();
        for (int y = 0; y < 16; y++)
        {
            heights.AppendLine();
            for (int x = 0; x < 16; x++)
            {
                heights.Append(data[x, y].GetPrefabForSave());
            }
        }

        StreamWriter writer = new StreamWriter(path);
        writer.Write(heights.ToString());
        writer.Write(prefabs.ToString());
        writer.Close();
        
        sw.Stop();
        PatternIOHelpers.DisplaySavedMessage(ref path);
        Debug.Log($"Succesfully saved pattern to {path}. Elapsed time: {sw.ElapsedMilliseconds.ToString()} ms.");
    }
}
#else
public static class PatternIOFunctionsWebGL
{
    [DllImport("__Internal")]
    private static extern void UploadFile(string gameObjectName, string methodName, string filter, bool multiple);
    [DllImport("__Internal")]
    private static extern void DownloadFile(string gameObjectName, string methodName, string filename, byte[] byteArray, int byteArraySize);

    public static void OpenPatternPanel(GameObject go, string onOpenMethod, string filter)
    {
        UploadFile(go.name, onOpenMethod, filter, false);
    }
    
    public static IEnumerator LoadPattern(CellData[,] buffer, string url, UnityAction<bool> onIsLoadingChanged, UnityAction onLoaded)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            onIsLoadingChanged?.Invoke(true);
            yield return request.SendWebRequest();
            onIsLoadingChanged?.Invoke(false);
            if (request.result == UnityWebRequest.Result.Success)
            {
                LoadPatternFromText(buffer, url, request.downloadHandler.text);
                onLoaded?.Invoke();
            }
            else if (request.result != UnityWebRequest.Result.InProgress)
            {
                PatternIOHelpers.DisplayErrorLoadMessage(request.error);
            }
        }
    }
    public static void LoadPatternFromText(CellData[,] buffer, string path, string text)
    {
        Stopwatch sw = new Stopwatch();
        sw.Start();
        if (buffer.GetLength(0) != 16 || buffer.GetLength(1) != 16) { PatternIOHelpers.DisplayErrorMessage("Buffer has invalid size!"); sw.Stop(); return; }
        StringReader reader = new StringReader(text);
        string[] lines = new string[33];
        for (int i = 0; i < lines.Length; i++)
        {
            var curLine = reader.ReadLine();
            if (curLine == null) { PatternIOHelpers.DisplayErrorMessage("Invalid pattern file structure! (Not enough lines!)"); sw.Stop(); return; }
            lines[i] = curLine;
        }
        if (reader.ReadLine() != null) PatternIOHelpers.DisplayWarningMessage("Selected pattern file has more than 33 lines! It may be a sign of an invalid file structure!");
        reader.Close();
        if (!string.IsNullOrEmpty(lines[16])) PatternIOHelpers.DisplayWarningMessage("Line 17 of selected pattern file is not empty! It may be a sign of an invalid file structure!");
        //Heights
        for (int y = 0; y < 16; y++)
        {
            int realX = 0;
            string curLine = lines[y];
            for (int x = 0; x < curLine.Length; x++)
            {
                string curNum = "";
                if (curLine[x] == '(')
                {
                    while (curLine[x] != ')')
                    {
                        curNum += curLine[x];
                        x++;
                    }
                    curNum += curLine[x];
                }
                else
                {
                    curNum = curLine[x].ToString();
                }
                buffer[realX, y].SetHeightFromSave(curNum);
                realX++;
            }
        }
        //Prefabs
        for (int y = 0; y < 16; y++)
        {
            string curLine = lines[y+17];
            for (int x = 0; x < curLine.Length; x++)
            {
                buffer[x, y].SetPrefabFromSave(curLine[x]);
            }
        }

        sw.Stop();
        PatternIOHelpers.DisplayLoadedMessage();
        Debug.Log($"Succesfully loaded pattern from {path}. Elapsed time: {sw.ElapsedMilliseconds.ToString()} ms.");
    }

    public static void SavePattern(CellData[,] data, GameObject go, string onDownloadMethod, string fileName)
    {
        var bytes = Encoding.UTF8.GetBytes(GetSavePatternText(data));
        DownloadFile(go.name, onDownloadMethod, fileName, bytes, bytes.Length);
        //PatternIOHelpers.DisplaySavedMessage();
    }
    
    public static string GetSavePatternText(CellData[,] data)
    {
        Stopwatch sw = new Stopwatch();
        sw.Start();
        if (data.GetLength(0) != 16 || data.GetLength(1) != 16) { PatternIOHelpers.DisplayErrorMessage("Data has invalid size!"); sw.Stop(); return string.Empty; }
        // Heights
        StringBuilder heights = new StringBuilder();
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                heights.Append(data[x, y].GetHeightForSave());
            }
            heights.AppendLine();
        }
        // Prefabs
        StringBuilder prefabs = new StringBuilder();
        for (int y = 0; y < 16; y++)
        {
            heights.AppendLine();
            for (int x = 0; x < 16; x++)
            {
                heights.Append(data[x, y].GetPrefabForSave());
            }
        }

        /*StringWriter writer = new StringWriter();
        writer.Write(heights.ToString());
        writer.Write(prefabs.ToString());
        writer.Close();*/

        string result = heights.ToString() + prefabs.ToString();
        
        sw.Stop();
        Debug.Log($"Succesfully created pattern data for saving. Elapsed time: {sw.ElapsedMilliseconds.ToString()} ms.");

        return result;
    }
}
#endif

public static class PatternIOHelpers
{
    private const float messageDuration = 3f;
    private const float errorMessageDuration = 7f;
    private const float warningMessageDuration = 5f;

    private static string lastPath = Path.GetTempPath();
    
    public static void DisplaySavedMessage(ref string path)
    {
        lastPath = path;
        MessageText.DisplayMessage($"Pattern saved to {path}", OpenPatternFolder, messageDuration);
    }
    public static void DisplayLoadedMessage(ref string path)
    {
        lastPath = path;
        MessageText.DisplayMessage($"Pattern loaded from {path}", OpenPatternFolder, messageDuration);
    }
    public static void DisplaySavedMessage()
    {
        MessageText.DisplayMessage($"Pattern saved!", messageDuration);
    }
    public static void DisplayLoadedMessage()
    {
        MessageText.DisplayMessage($"Pattern loaded!", messageDuration);
    }

    public static void DisplayErrorLoadMessage(string errorText)
    {
        MessageText.DisplayMessage($"Pattern failed to load! Error: {errorText}", new Color(1f, 0.25f, 0.25f), errorMessageDuration);
    }

    public static void DisplayErrorMessage(string errorText)
    {
        MessageText.DisplayMessage(errorText, new Color(1f, 0.25f, 0.25f), errorMessageDuration);
        Debug.LogError(errorText);
    }
    public static void DisplayWarningMessage(string warningText)
    {
        MessageText.DisplayMessage(warningText, Color.yellow, warningMessageDuration);
        Debug.LogWarning(warningText);
    }
    
    private static void OpenPatternFolder()
    {
        string dirPath = Path.GetDirectoryName(lastPath)?.Replace('\\', '/');
        Application.OpenURL(@"file:///" + dirPath);
    }
}