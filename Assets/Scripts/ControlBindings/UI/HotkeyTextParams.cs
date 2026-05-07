using System;
using HotkeyEnum;
using UnityEditor;
using UnityEngine;

[Serializable]
public struct HotkeyTextParams
{
    public Hotkey hotkey;
    public string color;
    public bool slash;

    public string GetCombinationString() => hotkey.GetBinding().GetCombinationString(this);
}

#if UNITY_EDITOR
[CustomPropertyDrawer(typeof(HotkeyTextParams))]
public class HotkeyTextParamsDrawer : PropertyDrawer
{
    private bool _foldedOut = true;
    private static GUIContent _tempContent = new();
    private static GUIStyle _previewStyle;
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        var hotkeyProperty = property.FindPropertyRelative("hotkey");
        var colorProperty = property.FindPropertyRelative("color");
        var slashProperty = property.FindPropertyRelative("slash");
        
        Binding binding = ((Hotkey)hotkeyProperty.enumValueIndex).GetBinding();
        if (property.propertyPath.Contains(".Array.data["))
        {
            var name = "None";
            if (binding != null) name = binding.name;

            _foldedOut = EditorGUI.Foldout(position, _foldedOut, name, true);
        }
        else
        {
            _foldedOut = EditorGUI.Foldout(position, _foldedOut, label, true);
        }

        if (!_foldedOut) return;
        
        EditorGUI.indentLevel++;
        
        EditorGUILayout.PropertyField(hotkeyProperty);
        if (ColorUtility.TryParseHtmlString(colorProperty.stringValue, out Color color))
            colorProperty.stringValue = "#" + ColorUtility.ToHtmlStringRGBA(EditorGUILayout.ColorField("\"Or\" Color", color));
        //EditorGUILayout.PropertyField(colorProperty);
        EditorGUILayout.PropertyField(slashProperty, TempContent("Use Slash As \"Or\""));

        _previewStyle ??= new GUIStyle(GUI.skin.textField)
        {
            richText = true
        };
        if (binding != null)
            EditorGUILayout.TextField("Preview", binding.GetCombinationString((HotkeyTextParams)property.boxedValue), _previewStyle);
        
        EditorGUI.indentLevel--;
        //property.displayName = ((Hotkey)hotkeyProperty.intValue).GetBinding().name;
    }

    private static GUIContent TempContent(string label)
    {
        _tempContent.text = label;
        return _tempContent;
    }
}
#endif