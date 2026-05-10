using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ChangeHighlighter : MonoBehaviour
{
    public CanvasGroup group;
    public float speed = 5f;
    [Range(0, 1)] public float baseAlpha = 0.5f;
    public bool triggerOnEnable = false;
    public GameObject overrideKeyGameObject;
    public string stringKey;

    private GameObject _keyGameObject;
    private static Dictionary<GameObject, ChangeHighlighter> _highlighters = new();
    private static Dictionary<string, ChangeHighlighter> _highlightersByString = new();
    
    void OnValidate()
    {
        group ??= GetComponentInChildren<CanvasGroup>();
        if (!overrideKeyGameObject && !TryGetComponent(out Selectable _))
        {
            overrideKeyGameObject = GetComponentInParent<Selectable>().gameObject;
            group ??= gameObject.AddComponent<CanvasGroup>();
            gameObject.name = gameObject.name.Replace("BG", "Highlight");
            gameObject.name = gameObject.name.Replace("Panel", "Highlight");
            gameObject.name = gameObject.name.Replace(" (1)", "");
        }
        if (!Application.isPlaying)
            group.alpha = 0f;
    }
    void Awake()
    {
        group ??= GetComponentInChildren<CanvasGroup>();
        _keyGameObject = overrideKeyGameObject ? overrideKeyGameObject : gameObject;
        _highlighters.Add(_keyGameObject, this);
        if (!string.IsNullOrEmpty(stringKey))
            _highlightersByString.Add(stringKey, this);
    }
    void OnDestroy()
    {
        _highlighters.Remove(_keyGameObject);
    }

    void OnEnable()
    {
        if (triggerOnEnable)
            Trigger();
    }
    
    void Update()
    {
        group.alpha -= speed * baseAlpha * Time.deltaTime;
    }

    public static ChangeHighlighter GetHighlighter(GameObject go) => _highlighters.GetValueOrDefault(go, null);
    public static ChangeHighlighter GetHighlighter(string key) => _highlightersByString.GetValueOrDefault(key, null);

    public void Trigger() => group.alpha = baseAlpha;
    public static ChangeHighlighter Trigger(GameObject go)
    {
        ChangeHighlighter highlighter = GetHighlighter(go);
        highlighter?.Trigger();
        return highlighter;
    }
    public static ChangeHighlighter Trigger(string key)
    {
        ChangeHighlighter highlighter = GetHighlighter(key);
        highlighter?.Trigger();
        return highlighter;
    }
    public static ChangeHighlighter Trigger(UIBehaviour uiElement)
    {
        ChangeHighlighter highlighter = GetHighlighter(uiElement.gameObject);
        highlighter?.Trigger();
        return highlighter;
    }
    public static ChangeHighlighter Trigger(MonoBehaviour behaviour)
    {
        ChangeHighlighter highlighter = GetHighlighter(behaviour.gameObject);
        highlighter?.Trigger();
        return highlighter;
    }
}